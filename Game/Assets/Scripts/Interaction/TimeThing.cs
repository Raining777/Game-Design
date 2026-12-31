using System.Collections.Generic;
using UnityEngine;

// Something that belongs to the past or to the present (Level 4).
// Past: only the part inside the light circle exists. Present: only the part outside it exists.
// Solid things can be stood on and block the way; thorns send the player back to the checkpoint.
[DefaultExecutionOrder(50)] // After WaterLight has moved the circle
public class TimeThing : MonoBehaviour
{
    public enum Era { Past, Present }

    [SerializeField] private Era belongsTo = Era.Past;
    [SerializeField] private Vector2 size = new Vector2(3f, 0.4f);
    [Tooltip("Hurts the player instead of being solid. The object also needs the Hazard tag.")]
    [SerializeField] private bool thorns = false;
    [SerializeField] private PhysicsMaterial2D surface;

    [Header("Look")]
    [SerializeField] private Sprite sprite;
    [SerializeField] private Color color = Color.white;
    [Range(0f, 1f)] [SerializeField] private float reflectionAlpha = 0.4f;

    private const float RowHeight = 0.25f;  // Present things are cut in rows
    private const int CirclePoints = 64;
    private const float MinOverlap = 0.12f; // Less than this is just touching

    private PolygonCollider2D pastShape;
    private readonly List<BoxCollider2D> boxes = new List<BoxCollider2D>();
    private readonly List<Rect> pieces = new List<Rect>(); // World space, what is solid right now
    private Vector2 lastCentre;
    private float lastRadius = -1f;

    private SpriteRenderer look;
    private Rigidbody2D player;
    private Collider2D playerCollider;

    private Rect Area => new Rect((Vector2)transform.position - size / 2f, size);

    private void Awake()
    {
        look = AddLook(transform, "Look", sprite, size, color, 1);
        if (thorns) gameObject.AddComponent<BloomingThorns>().Setup(look, size);

        if (belongsTo == Era.Past)
        {
            pastShape = gameObject.AddComponent<PolygonCollider2D>();
            pastShape.isTrigger = thorns;
            pastShape.sharedMaterial = surface;
            pastShape.enabled = false;
        }
    }

    private void Start()
    {
        GameObject p = GameObject.FindWithTag("Player");
        if (p != null)
        {
            player = p.GetComponent<Rigidbody2D>();
            playerCollider = p.GetComponent<Collider2D>();
        }
        if (belongsTo == Era.Past) AddReflection();
        Rebuild();
    }

    private void Update()
    {
        if (LightCircle.Radius == lastRadius && LightCircle.Centre == lastCentre) return;
        if (Touches(LightCircle.Centre, LightCircle.Radius) || Touches(lastCentre, lastRadius)) Rebuild();
        lastCentre = LightCircle.Centre;
        lastRadius = LightCircle.Radius;
    }

    private bool Touches(Vector2 centre, float radius)
    {
        if (radius <= 0f) return false;
        Rect a = Area;
        Vector2 nearest = new Vector2(Mathf.Clamp(centre.x, a.xMin, a.xMax), Mathf.Clamp(centre.y, a.yMin, a.yMax));
        return Vector2.Distance(nearest, centre) < radius;
    }

    private void Rebuild()
    {
        // End of the level: thorns bloom, stay in sight and no longer hurt
        bool healed = thorns && LightCircle.Restored && Touches(LightCircle.Centre, LightCircle.Radius);
        look.maskInteraction = healed ? SpriteMaskInteraction.None
            : belongsTo == Era.Past ? SpriteMaskInteraction.VisibleInsideMask
            : SpriteMaskInteraction.VisibleOutsideMask;

        pieces.Clear();
        if (healed)
        {
            if (pastShape != null) pastShape.enabled = false;
            foreach (BoxCollider2D box in boxes) box.enabled = false;
            return;
        }
        if (belongsTo == Era.Past) BuildPast();
        else BuildPresent();
        if (!thorns) PushPlayerOut();
    }

    // ---------- Past: the overlap of the circle and the box ----------

    private void BuildPast()
    {
        List<Vector2> shape = new List<Vector2>();
        if (LightCircle.Radius > 0f)
        {
            for (int i = 0; i < CirclePoints; i++)
            {
                float a = i * Mathf.PI * 2f / CirclePoints;
                shape.Add(LightCircle.Centre + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * LightCircle.Radius);
            }
            Rect r = Area;
            shape = Cut(shape, 0, r.xMin, true);
            shape = Cut(shape, 0, r.xMax, false);
            shape = Cut(shape, 1, r.yMin, true);
            shape = Cut(shape, 1, r.yMax, false);
            shape = RemoveDoubles(shape);
        }

        Vector2 min = Vector2.zero, max = Vector2.zero;
        for (int i = 0; i < shape.Count; i++)
        {
            min = i == 0 ? shape[i] : Vector2.Min(min, shape[i]);
            max = i == 0 ? shape[i] : Vector2.Max(max, shape[i]);
        }

        bool exists = shape.Count >= 3 && max.x - min.x > 0.05f && max.y - min.y > 0.05f;
        pastShape.enabled = exists;
        if (!exists) return;

        Vector2 origin = transform.position;
        Vector2[] local = new Vector2[shape.Count];
        for (int i = 0; i < local.Length; i++) local[i] = shape[i] - origin;
        pastShape.SetPath(0, local);
        pieces.Add(new Rect(min, max - min));
    }

    // Keeps the part of the shape on one side of a line (axis 0 = x, 1 = y)
    private static List<Vector2> Cut(List<Vector2> shape, int axis, float line, bool keepAbove)
    {
        List<Vector2> kept = new List<Vector2>();
        for (int i = 0; i < shape.Count; i++)
        {
            Vector2 a = shape[i];
            Vector2 b = shape[(i + 1) % shape.Count];
            float da = keepAbove ? a[axis] - line : line - a[axis];
            float db = keepAbove ? b[axis] - line : line - b[axis];
            if (da >= 0f) kept.Add(a);
            if ((da >= 0f) != (db >= 0f)) kept.Add(Vector2.Lerp(a, b, da / (da - db)));
        }
        return kept;
    }

    private static List<Vector2> RemoveDoubles(List<Vector2> shape)
    {
        List<Vector2> clean = new List<Vector2>();
        foreach (Vector2 p in shape)
            if (clean.Count == 0 || Vector2.Distance(clean[clean.Count - 1], p) > 0.02f) clean.Add(p);
        if (clean.Count > 1 && Vector2.Distance(clean[0], clean[clean.Count - 1]) <= 0.02f) clean.RemoveAt(clean.Count - 1);
        return clean;
    }

    // ---------- Present: the box with the circle cut out ----------

    private void BuildPresent()
    {
        Rect r = Area;
        int rows = Mathf.Max(1, Mathf.CeilToInt(r.height / RowHeight));
        float height = r.height / rows;
        float wholeFrom = -1f; // Bottom of a run of uncut rows, joined into one box

        for (int i = 0; i <= rows; i++)
        {
            float bottom = r.yMin + i * height;
            float half = 0f;
            if (i < rows && LightCircle.Radius > 0f)
            {
                float dy = bottom + height / 2f - LightCircle.Centre.y;
                float square = LightCircle.Radius * LightCircle.Radius - dy * dy;
                half = square > 0f ? Mathf.Sqrt(square) : 0f;
            }
            float from = LightCircle.Centre.x - half;
            float to = LightCircle.Centre.x + half;
            bool whole = i < rows && (half <= 0f || to <= r.xMin || from >= r.xMax);

            if (whole)
            {
                if (wholeFrom < 0f) wholeFrom = i;
                continue;
            }
            if (wholeFrom >= 0f)
            {
                float start = r.yMin + wholeFrom * height;
                AddPiece(r.xMin, start, r.width, bottom - start);
                wholeFrom = -1f;
            }
            if (i == rows) break;
            AddPiece(r.xMin, bottom, from - r.xMin, height); // Left of the circle
            AddPiece(to, bottom, r.xMax - to, height);       // Right of the circle
        }

        while (boxes.Count < pieces.Count)
        {
            BoxCollider2D box = gameObject.AddComponent<BoxCollider2D>();
            box.isTrigger = thorns;
            box.sharedMaterial = surface;
            boxes.Add(box);
        }
        for (int i = 0; i < boxes.Count; i++)
        {
            boxes[i].enabled = i < pieces.Count;
            if (i >= pieces.Count) continue;
            boxes[i].offset = pieces[i].center - (Vector2)transform.position;
            boxes[i].size = pieces[i].size;
        }
    }

    private void AddPiece(float x, float y, float width, float height)
    {
        if (width > 0.05f && height > 0.01f) pieces.Add(new Rect(x, y, width, height));
    }

    // Something solid has come back on top of the player: move her to the nearer side
    private void PushPlayerOut()
    {
        if (player == null || pieces.Count == 0) return;
        Bounds b = playerCollider.bounds;
        foreach (Rect piece in pieces)
        {
            float tall = Mathf.Min(b.max.y, piece.yMax) - Mathf.Max(b.min.y, piece.yMin);
            float toLeft = b.max.x - piece.xMin;
            float toRight = piece.xMax - b.min.x;
            if (tall < MinOverlap || toLeft < MinOverlap || toRight < MinOverlap) continue;
            float move = toLeft < toRight ? -toLeft - 0.02f : toRight + 0.02f;
            player.position += new Vector2(move, 0f);
            return;
        }
    }

    // ---------- Look ----------

    // Stretches any sprite to the given size, whatever its own size and pivot are
    internal static SpriteRenderer AddLook(Transform parent, string name, Sprite sprite, Vector2 size, Color tint, int order)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.color = tint;
        sr.sortingOrder = order;
        if (sprite == null) return sr;

        Bounds b = sprite.bounds;
        float x = size.x / Mathf.Max(0.01f, b.size.x);
        float y = size.y / Mathf.Max(0.01f, b.size.y);
        go.transform.localScale = new Vector3(x, y, 1f);
        go.transform.localPosition = new Vector3(-b.center.x * x, -b.center.y * y, 0f);
        return sr;
    }

    // The water always shows the past
    private void AddReflection()
    {
        Vector2 bottom = new Vector2(transform.position.x, Area.yMin);
        WaterSurface pool = WaterSurface.Under(bottom, 100f);
        if (pool == null) return;
        Color tint = color;
        tint.a = reflectionAlpha;
        SpriteRenderer sr = AddLook(transform, "Reflection", sprite, size, tint, -1);
        sr.flipY = true;
        Vector3 p = sr.transform.position;
        sr.transform.position = new Vector3(p.x, 2f * pool.Height - look.transform.position.y, 0f);
    }

    private void OnDrawGizmos()
    {
        Color c = thorns ? Color.red : belongsTo == Era.Past ? Color.cyan : new Color(0.6f, 0.4f, 0.2f);
        Gizmos.color = c;
        Gizmos.DrawWireCube(transform.position, size);
        if (Application.isPlaying) return;
        c.a = 0.4f; // Filled in the Scene view, so it is easy to place
        Gizmos.color = c;
        Gizmos.DrawCube(transform.position, size);
    }
}
