using UnityEngine;

// Level 01 only. The parent owns interaction and the timing of light transfers.
[RequireComponent(typeof(SpriteRenderer))]
public sealed class LivingVineBridge : MonoBehaviour
{
    public Material deckMaterial;
    public Sprite shoot, sprig;
    [Min(.1f)] public float growSeconds = .88f, returnSeconds = .68f;

    const int Columns = 128, Rows = 8;
    const float LeftOverlap = 1.45f, RightOverlap = 1.95f;
    readonly Vector3[] points = new Vector3[(Columns + 1) * (Rows + 1)];
    VineBridge bridge;
    BoxCollider2D solid;
    Vector2 fullSize, fullOffset;
    SpriteRenderer bud, tip;
    readonly SpriteRenderer[] leaves = new SpriteRenderer[3];
    Mesh mesh;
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
        float pulse = Mathf.Sin(Mathf.PI * open);
        bud.transform.localPosition = basePosition + new Vector3(.26f * open, -.14f * open, 0);
        bud.transform.localRotation = Quaternion.Euler(0, 0, -42 * open);
        bud.transform.localScale = Vector3.one * (1 + .12f * pulse - .56f * open);
        bud.color = Color.Lerp(new Color(.78f,.86f,.71f), Color.white, Ease(0,.09f,p));

        // Keep the trigger at full range. Never let the player stand on empty air ahead of the shoot.
        float cover = p == 0 ? 1 : Mathf.Clamp(front / span, .001f, 1);
        solid.size = new Vector2(fullSize.x * cover, fullSize.y);
        solid.offset = fullOffset + Vector2.left * (fullSize.x * (1 - cover) / 2);
        deck.enabled = p > 0;
        if (deck.enabled) Bend(front);

        float tipSize = Ease(0, .09f, p) * (1 - Ease(.79f, .95f, p));
        Place(tip, front - 1.12f, -.40f, 12 * Mathf.Sin(9 * p), tipSize);
        for (int i = 0; i < leaves.Length; i++)
        {
            float t = i == 0 ? .18f : i == 1 ? .58f : .86f;
            float unfurl = Ease(t, t + .13f, p);
            Place(leaves[i], span * t, -.27f, (i == 1 ? 120 : -65) + unfurl * 36,
                unfurl * (i == 0 ? .71f : .48f));
        }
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
    }
}
