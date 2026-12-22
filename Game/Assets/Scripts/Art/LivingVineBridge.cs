using UnityEngine;

// Level 01 only. The parent owns interaction and the timing of light transfers.
[RequireComponent(typeof(SpriteRenderer))]
public sealed class LivingVineBridge : MonoBehaviour
{
    public Material deckMaterial;
    public Sprite shoot, sprig;
    [Min(.1f)] public float growSeconds = .88f, returnSeconds = .68f;

    const int Columns = 128, Rows = 8;
    const float LeftOverlap = .62f, RightOverlap = 1.22f;
    readonly Vector3[] points = new Vector3[(Columns + 1) * (Rows + 1)];
    VineBridge bridge;
    BoxCollider2D solid;
    Vector2 fullSize, fullOffset;
    SpriteRenderer bud, tip;
    readonly SpriteRenderer[] leaves = new SpriteRenderer[3];
    Mesh mesh;
    // Asleep the bridge is a mossy knot rooted in the bank. The vine grows out of it and returns to it.
    // Painted root, knot and sprout: pixels 24-560 by 436-590 of the wood sheet, knot centred at 349, moss line at row 512.
    const int Along = 48;
    static readonly float[] Lines = { 436, 462, 494, 512, 530, 550, 570, 590 };
    const float KnotAt = -.86f, Pixel = 1 / 112f;
    readonly Vector3[] knotPoints = new Vector3[(Along + 1) * 8];
    readonly Color[] knotTint = new Color[(Along + 1) * 8];
    readonly SpriteRenderer[] crown = new SpriteRenderer[2];
    Mesh knotMesh;
    Material knotPaint;
    MeshRenderer deck;
    float span, progress;
    Vector3 basePosition;

    void Start()
    {
        bridge = GetComponentInParent<VineBridge>();
        if (!bridge) { enabled = false; return; }
        solid = bridge.transform.Find("Platform").GetComponent<BoxCollider2D>();
        fullSize = solid.size;
        fullOffset = solid.offset;
        span = fullSize.x * solid.transform.localScale.x;
        bud = GetComponent<SpriteRenderer>();
        basePosition = transform.localPosition;
        CreateDeck();
        bud.enabled = false;
        CreateKnot();
        tip = CreatePart(shoot);
        for (int i = 0; i < leaves.Length; i++) leaves[i] = CreatePart(sprig);
        progress = bridge.IsAwake ? 1f : 0f;
        Pose();
    }

    SpriteRenderer CreatePart(Sprite sprite)
    {
        var part = new GameObject(sprite.name).AddComponent<SpriteRenderer>();
        part.transform.SetParent(transform.parent, false);
        part.sprite = sprite;
        part.sortingOrder = bud.sortingOrder;
        return part;
    }

    void CreateDeck()
    {
        deck = new GameObject("Living canopy").AddComponent<MeshRenderer>();
        deck.transform.SetParent(transform.parent, false);
        deck.transform.localPosition = new Vector3(-span / 2, basePosition.y, -.02f);
        deck.sharedMaterial = deckMaterial;
        deck.sortingOrder = bud.sortingOrder - 1;
        mesh = new Mesh { name = "Vine growth surface" };
        mesh.MarkDynamic();
        deck.gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
        var uv = new Vector2[points.Length];
        var indices = new int[Columns * Rows * 6];
        int k = 0;
        for (int x = 0; x <= Columns; x++)
        for (int y = 0; y <= Rows; y++)
        {
            int i = x * (Rows + 1) + y;
            // Top 512 pixels of the 1536 x 1024 painted parts sheet.
            uv[i] = new Vector2(x / (float)Columns, 1 - y / (2f * Rows));
            if (x == Columns || y == Rows) continue;
            int j = i + Rows + 1;
            indices[k++] = i; indices[k++] = j; indices[k++] = i + 1;
            indices[k++] = i + 1; indices[k++] = j; indices[k++] = j + 1;
        }
        mesh.vertices = points;
        mesh.uv = uv;
        mesh.triangles = indices;
    }

    void LateUpdate()
    {
        float goal = bridge.IsAwake ? 1 : 0;
        if (progress == goal) return;
        progress = Mathf.MoveTowards(progress, goal, Time.deltaTime / (goal > 0 ? growSeconds : returnSeconds));
        Pose();
    }

    static float Ease(float start, float end, float x) =>
        Mathf.SmoothStep(0, 1, Mathf.InverseLerp(start, end, x));

    void Pose()
    {
        float p = progress;
        float open = Ease(0, .23f, p);
        float front = p * (span + RightOverlap);
        Knot(p, open);
        float tipSize = Ease(0, .09f, p) * (1 - Ease(.79f, .95f, p));
        Place(tip, front - 1.12f, -.40f, 12 * Mathf.Sin(9 * p), tipSize);

        // Keep the trigger at full range. Never let the player stand on empty air ahead of the shoot.
        float cover = p == 0 ? 1 : Mathf.Clamp(front / span, .001f, 1);
        solid.size = new Vector2(fullSize.x * cover, fullSize.y);
        solid.offset = fullOffset + Vector2.left * (fullSize.x * (1 - cover) / 2);
        deck.enabled = p > 0;
        if (deck.enabled) Bend(front);

        for (int i = 0; i < leaves.Length; i++)
        {
            float t = i == 0 ? .18f : i == 1 ? .58f : .86f;
            float unfurl = Ease(t, t + .13f, p);
            Place(leaves[i], span * t, -.27f, (i == 1 ? 120 : -65) + unfurl * 36,
                unfurl * (i == 0 ? .71f : .48f));
        }
    }

    void CreateKnot()
    {
        var wood = Resources.Load<Texture2D>("Grove/GrowingWood");
        knotPaint = new Material(Resources.Load<Shader>("Level01Trial/Level01Paint")) { mainTexture = wood };
        knotPaint.SetColor("_Shade", new Color(.10f, .15f, .08f));
        knotPaint.SetColor("_Paper", new Color(.70f, .80f, .42f));
        knotPaint.SetFloat("_Keep", .48f);
        var knot = new GameObject("Vine knot").AddComponent<MeshRenderer>();
        knot.transform.SetParent(transform.parent, false);
        knot.transform.localPosition = new Vector3(KnotAt - span / 2, basePosition.y, -.05f);
        knot.sharedMaterial = knotPaint;
        knot.sortingOrder = bud.sortingOrder;
        knotMesh = new Mesh { name = "Vine knot" };
        knotMesh.MarkDynamic();
        knot.gameObject.AddComponent<MeshFilter>().sharedMesh = knotMesh;

        var uv = new Vector2[knotPoints.Length];
        var tris = new int[Along * 7 * 6];
        int k = 0;
        for (int i = 0; i <= Along; i++)
        for (int r = 0; r < 8; r++)
        {
            int v = i * 8 + r;
            uv[v] = new Vector2(Mathf.Lerp(24, 560, i / (float)Along) / wood.width, 1 - Lines[r] / wood.height);
            if (i == Along || r == 7) continue;
            tris[k++] = v; tris[k++] = v + 8; tris[k++] = v + 1;
            tris[k++] = v + 1; tris[k++] = v + 8; tris[k++] = v + 9;
        }
        knotMesh.vertices = knotPoints;
        knotMesh.uv = uv;
        knotMesh.triangles = tris;
        for (int i = 0; i < crown.Length; i++) crown[i] = CreatePart(sprig);
        crown[1].flipX = true;
    }

    void Knot(float p, float open)
    {
        // The knot swells as the vine is let out, and its folded sprout stands up.
        float swell = 1 + .12f * Mathf.Sin(Mathf.PI * Mathf.Clamp01(p * 3));
        float sprout = Mathf.Lerp(.72f, 1.25f, open);
        for (int i = 0; i <= Along; i++)
        {
            float px = Mathf.Lerp(24, 560, i / (float)Along), x = (px - 349) * Pixel;
            float near = Mathf.Exp(-x * x * 3);                         // 1 at the knot, 0 along the roots.
            float reach = x < 0 ? -x / (325 * Pixel) : x / (211 * Pixel);
            float lie = .09f + .06f * near - (x < 0 ? .19f : .27f) * reach * reach + .025f * Mathf.Sin(x * 4.3f);
            float thick = Mathf.Lerp(1.25f, 1.35f, near) * Mathf.Lerp(1, swell, near);
            float fade = 1 - (x < 0 ? Ease(.62f, 1, reach) : Ease(.34f, .66f, reach));
            for (int r = 0; r < 8; r++)
            {
                float up = (512 - Lines[r]) * Pixel * thick;
                if (r < 2) up = (512 - 494) * Pixel * thick + (494 - Lines[r]) * Pixel * thick * sprout;
                float y = lie + up;
                knotPoints[i * 8 + r] = new Vector3(x * 1.05f, y, 0);
                // Sinks softly into the turf.
                float light = Mathf.Lerp(.80f, 1.06f, Mathf.InverseLerp(-.25f, .12f, y));
                knotTint[i * 8 + r] = new Color(light, light, light, fade * Ease(-.27f, -.05f, y));
            }
        }
        knotMesh.vertices = knotPoints;
        knotMesh.colors = knotTint;
        knotMesh.RecalculateBounds();
        Place(crown[0], KnotAt + .80f, .08f, -34, .38f);
        Place(crown[1], KnotAt - .95f, .08f, 30, .42f);
    }

    void Place(SpriteRenderer part, float x, float y, float angle, float scale)
    {
        part.enabled = scale > .001f;
        if (!part.enabled) return;
        part.transform.localPosition = new Vector3(x - span / 2, basePosition.y + y, -.04f);
        part.transform.localRotation = Quaternion.Euler(0, 0, angle);
        part.transform.localScale = Vector3.one * scale;
    }

    void Bend(float front)
    {
        float width = span + LeftOverlap + RightOverlap;
        for (int x = 0; x <= Columns; x++)
        {
            float rest = width * x / Columns - LeftOverlap;
            float behind = front - rest;
            // Collapse only the part ahead of the shoot. The rooted portion retains its painted scale.
            float thick = Ease(0, 1.65f, behind + 1.65f * Ease(.88f, 1, progress)) * Ease(0, .12f, progress);
            float lift = behind > 0 ? .19f * Mathf.Sin(3 * behind) * (1 - thick) : 0;
            for (int y = 0; y <= Rows; y++)
            {
                float height = (144 - 512f * y / Rows) * width / 1536;
                float growth = height > 0 ? thick * thick : thick;
                points[x * (Rows + 1) + y] = new Vector3(Mathf.Min(front, rest),
                    Mathf.Lerp(-.37f, height, growth) + lift, 0);
            }
        }
        mesh.vertices = points;
        mesh.RecalculateBounds();
    }

    void OnDestroy()
    {
        if (mesh) Destroy(mesh);
        if (knotMesh) Destroy(knotMesh);
        if (knotPaint) Destroy(knotPaint);
    }
}
