using UnityEngine;

// Dark cave (D request 3). While the player is inside this area the screen goes dark,
// with only a soft circle of view around the player.
// The circle is bigger while the player holds the light, and shrinks after the light is given away.
// Everything is built at runtime: just set the area with the BoxCollider2D (Is Trigger).
[RequireComponent(typeof(BoxCollider2D))]
public class DarkCave : MonoBehaviour
{
    [SerializeField] private float radiusWithLight = 3f;     // Tiles of view while holding the light
    [SerializeField] private float radiusWithoutLight = 1.1f; // Tiles of view after giving the light away
    [SerializeField] private float lerpSpeed = 6f;            // How fast the view circle grows or shrinks
    [SerializeField] private float fadeSpeed = 3f;            // How fast it gets dark when entering / light when leaving
    [SerializeField] private Color darkness = new Color(0.02f, 0.02f, 0.05f, 1f);
    [Tooltip("Inner part of the circle that stays fully clear (0..1). The rest fades softly into the dark.")]
    [SerializeField] private float clearPart = 0.55f;
    [SerializeField] private int sortingOrder = 500;          // Drawn above the level (UI is separate and stays visible)

    private BoxCollider2D zone;
    private Transform player;
    private Collider2D playerCollider;
    private PlayerLight playerLight;

    private GameObject root;
    private SpriteRenderer cover;
    private SpriteRenderer edge;
    private Transform mask;
    private float radius;
    private float amount; // 0 = no darkness, 1 = fully dark

    private void Awake()
    {
        zone = GetComponent<BoxCollider2D>();
        zone.isTrigger = true;
        radius = radiusWithLight;
    }

    private void Start()
    {
        GameObject p = GameObject.FindWithTag("Player");
        if (p != null)
        {
            player = p.transform;
            playerCollider = p.GetComponent<Collider2D>();
            playerLight = p.GetComponent<PlayerLight>();
        }
        BuildDarkness();
        SetVisible(false);
    }

    private void LateUpdate()
    {
        if (player == null) return;

        bool inside = PlayerInside();
        amount = Mathf.MoveTowards(amount, inside ? 1f : 0f, fadeSpeed * Time.deltaTime);
        SetVisible(amount > 0f);
        if (amount <= 0f) return;

        bool hasLight = playerLight == null || playerLight.LightCount > 0;
        float target = hasLight ? radiusWithLight : radiusWithoutLight;
        radius = Mathf.Lerp(radius, target, 1f - Mathf.Exp(-lerpSpeed * Time.deltaTime));

        Vector3 centre = playerCollider != null ? playerCollider.bounds.center : player.position;
        root.transform.position = new Vector3(centre.x, centre.y, 0f);
        mask.localScale = Vector3.one * (radius * 2f);
        edge.transform.localScale = Vector3.one * (radius * 2f);

        Color c = darkness;
        c.a = darkness.a * amount;
        cover.color = c;
        edge.color = c;
    }

    private bool PlayerInside()
    {
        Bounds b = zone.bounds;
        Vector3 p = playerCollider != null ? playerCollider.bounds.center : player.position;
        p.z = b.center.z;
        return b.Contains(p);
    }

    // Big dark cover with a circular hole (Sprite Mask), plus a soft ring so the hole has no hard edge
    private void BuildDarkness()
    {
        root = new GameObject("DarkCave View");
        root.transform.SetParent(transform, false);

        GameObject coverObject = new GameObject("Cover");
        coverObject.transform.SetParent(root.transform, false);
        coverObject.transform.localScale = Vector3.one * 400f;
        cover = coverObject.AddComponent<SpriteRenderer>();
        cover.sprite = MakeSprite(4, (x, y) => 1f);
        cover.sortingOrder = sortingOrder;
        cover.maskInteraction = SpriteMaskInteraction.VisibleOutsideMask;

        GameObject maskObject = new GameObject("Hole");
        maskObject.transform.SetParent(root.transform, false);
        SpriteMask spriteMask = maskObject.AddComponent<SpriteMask>();
        spriteMask.sprite = MakeSprite(128, (x, y) => Mathf.Sqrt(x * x + y * y) <= 1f ? 1f : 0f);
        spriteMask.alphaCutoff = 0.5f;
        mask = maskObject.transform;

        GameObject edgeObject = new GameObject("SoftEdge");
        edgeObject.transform.SetParent(root.transform, false);
        edge = edgeObject.AddComponent<SpriteRenderer>();
        float inner = Mathf.Clamp01(clearPart);
        edge.sprite = MakeSprite(128, (x, y) =>
        {
            float d = Mathf.Sqrt(x * x + y * y);
            return d > 1f ? 0f : Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(inner, 1f, d));
        });
        edge.sortingOrder = sortingOrder;
    }

    private void SetVisible(bool visible)
    {
        if (root != null && root.activeSelf != visible) root.SetActive(visible);
    }

    // White sprite, 1 unit wide, with alpha from a function of (-1..1, -1..1)
    private static Sprite MakeSprite(int size, System.Func<float, float, float> alpha)
    {
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        Color[] pixels = new Color[size * size];
        float half = (size - 1) / 2f;
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
                pixels[y * size + x] = new Color(1f, 1f, 1f, alpha((x - half) / half, (y - half) / half));
        tex.SetPixels(pixels);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }

    private void OnDrawGizmos()
    {
        BoxCollider2D box = zone != null ? zone : GetComponent<BoxCollider2D>();
        if (box == null) return;
        Gizmos.color = new Color(0.3f, 0.2f, 0.5f, 0.6f);
        Gizmos.DrawWireCube(box.bounds.center, box.bounds.size);
    }
}
