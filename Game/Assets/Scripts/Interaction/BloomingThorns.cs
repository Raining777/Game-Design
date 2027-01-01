using UnityEngine;

// Turns thorns into flowers when the healing light of the broken root reaches them (end of Level 4),
// or when the flower they belong to wakes (Level 5).
// TimeThing adds it to its own thorns. On its own it is decoration that never hurts, e.g. around the root.
public class BloomingThorns : MonoBehaviour
{
    [SerializeField] private Vector2 size = new Vector2(3f, 0.35f);
    [SerializeField] private Sprite sprite;
    [SerializeField] private Color color = new Color(0.45f, 0.36f, 0.27f); // Dry brown: red means it hurts
    [SerializeField] private Color bloomColor = new Color(0.4f, 0.62f, 0.4f); // Thorns turn into green vines
    [SerializeField] private float bloomTime = 1.4f;

    public Vector2 Size => size;
    public bool IsBlooming { get; private set; }

    private SpriteRenderer look;
    private Transform[] flowers;
    private float[] flowerSize;
    private float bloom;

    private static Sprite flowerSprite;

    // Called by a flower that wakes (Level 5)
    public void Bloom() { IsBlooming = true; }

    // Called by TimeThing, which draws the thorns itself
    public void Setup(SpriteRenderer thornLook, Vector2 thornSize)
    {
        look = thornLook;
        size = thornSize;
        color = thornLook.color;
    }

    private void Start()
    {
        if (look == null) look = TimeThing.AddLook(transform, "Look", sprite, size, color, -1);

        int count = Mathf.Clamp(Mathf.RoundToInt(size.x * size.y * 0.8f) + 2, 3, 14);
        flowers = new Transform[count];
        flowerSize = new float[count];
        for (int i = 0; i < count; i++)
        {
            GameObject go = new GameObject("Flower");
            go.transform.SetParent(transform, false);
            // Spread along the longer side, a little uneven
            float along = (i + 0.5f) / count - 0.5f;
            float across = Random.Range(-0.4f, 0.4f);
            go.transform.localPosition = size.x > size.y
                ? new Vector3(along * size.x, across * size.y, 0f)
                : new Vector3(across * size.x, along * size.y, 0f);
            go.transform.localRotation = Quaternion.Euler(0f, 0f, Random.Range(0f, 72f));
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = FlowerSprite();
            sr.sortingOrder = 3;
            flowers[i] = go.transform;
            flowerSize[i] = Random.Range(0.55f, 0.95f);
        }
        Show();
    }

    private void Update()
    {
        if (IsBlooming)
        {
            if (bloom >= 1f) return;
            bloom = Mathf.MoveTowards(bloom, 1f, Time.deltaTime / Mathf.Max(0.01f, bloomTime));
        }
        else if (!LightCircle.Restored)
        {
            if (bloom <= 0f) return;
            bloom = 0f; // Back to a checkpoint: thorns again
        }
        else if (bloom < 1f && Vector2.Distance(transform.position, LightCircle.Centre) < LightCircle.Radius)
            bloom = Mathf.MoveTowards(bloom, 1f, Time.deltaTime / Mathf.Max(0.01f, bloomTime));
        else return;
        Show();
    }

    private void Show()
    {
        look.color = Color.Lerp(color, bloomColor, bloom);
        for (int i = 0; i < flowers.Length; i++)
        {
            // One after another, each opening a little too far and settling
            float start = 0.6f * i / flowers.Length;
            float t = Mathf.Clamp01((bloom - start) / 0.4f);
            float open = t + Mathf.Sin(t * Mathf.PI) * 0.25f;
            flowers[i].localScale = Vector3.one * (flowerSize[i] * open);
        }
    }

    // Five pink petals and a yellow middle, until the final art is in
    internal static Sprite FlowerSprite()
    {
        if (flowerSprite != null) return flowerSprite;
        const int width = 64;
        Texture2D texture = new Texture2D(width, width, TextureFormat.RGBA32, false);
        texture.wrapMode = TextureWrapMode.Clamp;
        Color32[] pixels = new Color32[width * width];
        float half = (width - 1) / 2f;
        for (int y = 0; y < width; y++)
            for (int x = 0; x < width; x++)
            {
                float dx = x - half, dy = y - half;
                float r = Mathf.Sqrt(dx * dx + dy * dy) / half;
                float edge = 0.5f + 0.45f * Mathf.Abs(Mathf.Cos(2.5f * Mathf.Atan2(dy, dx)));
                Color c = r < 0.24f ? new Color(1f, 0.85f, 0.35f) : Color.Lerp(new Color(0.95f, 0.5f, 0.68f), new Color(1f, 0.8f, 0.88f), r);
                c.a = Mathf.Clamp01((edge - r) * half * 0.5f);
                pixels[y * width + x] = c;
            }
        texture.SetPixels32(pixels);
        texture.Apply(false);
        flowerSprite = Sprite.Create(texture, new Rect(0, 0, width, width), new Vector2(0.5f, 0.5f), width);
        return flowerSprite;
    }

    private void OnDrawGizmos()
    {
        if (Application.isPlaying || sprite == null) return;
        Gizmos.matrix = transform.localToWorldMatrix; // This one may be rotated
        Color c = color;
        c.a = 0.5f;
        Gizmos.color = c;
        Gizmos.DrawCube(Vector3.zero, size);
    }
}
