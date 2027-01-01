using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// The tail of fireflies (Level 5). Goes on the player. It follows her exact path;
// flowers ask it whether it goes around them.
public class FireflyTail : MonoBehaviour
{
    [SerializeField] private float startLength = 8f;  // Tiles; thorns never make it shorter than this
    [SerializeField] private float spacing = 0.5f;    // Between two fireflies
    [Tooltip("Circles may use a path this many times longer than the tail you see. Higher = easier.")]
    [SerializeField] private float forgiveness = 1.3f;
    [SerializeField] private float growSpeed = 6f;    // Tiles per second, so new fireflies join smoothly
    [SerializeField] private Color color = new Color(1f, 0.86f, 0.35f, 0.95f);

    public float Length { get; private set; }
    public float Reach => Length * forgiveness; // Longest path a circle may use

    private const float Step = 0.15f;    // Distance between saved points
    private const float Teleport = 3f;   // A jump this big is a checkpoint, not flying

    private readonly List<Vector2> path = new List<Vector2>(); // Oldest first
    private readonly List<SpriteRenderer> dots = new List<SpriteRenderer>();
    private Transform dotRoot;
    private float shownLength;
    private bool leaving;

    private void Awake()
    {
        Length = shownLength = startLength;
        dotRoot = new GameObject("Firefly Tail").transform;
    }

    private void OnDestroy()
    {
        if (dotRoot != null) Destroy(dotRoot.gameObject);
    }

    public void Grow(float tiles) { Length += tiles; }

    // Thorns: some fireflies stay behind, to be picked up again. Returns false if none can be lost.
    public bool Scatter(float tiles)
    {
        float lost = Mathf.Min(tiles, Length - startLength);
        if (lost <= 0.01f) return false;
        Length -= lost;
        shownLength = Mathf.Min(shownLength, Length);
        LooseFireflies.Drop(transform.position, lost, color);
        return true;
    }

    public void ResetTail()
    {
        StopAllCoroutines();
        leaving = false;
        Length = shownLength = startLength;
        path.Clear();
    }

    private void LateUpdate()
    {
        if (leaving) return;
        Vector2 head = transform.position;
        if (path.Count > 0 && Vector2.Distance(path[path.Count - 1], head) > Teleport) path.Clear();
        if (path.Count == 0 || Vector2.Distance(path[path.Count - 1], head) >= Step) path.Add(head);

        shownLength = Mathf.MoveTowards(shownLength, Length, growSpeed * Time.deltaTime);
        Prune();
        PlaceDots(head);
    }

    private void Prune()
    {
        float along = 0f;
        for (int i = path.Count - 1; i > 0; i--)
        {
            along += Vector2.Distance(path[i], path[i - 1]);
            if (along <= shownLength * forgiveness) continue;
            path.RemoveRange(0, i - 1);
            return;
        }
    }

    private void PlaceDots(Vector2 head)
    {
        int used = 0;
        float next = spacing * 1.6f; // A little gap behind the player
        float along = 0f;
        Vector2 from = head;
        for (int i = path.Count - 1; i >= 0; i--)
        {
            Vector2 to = path[i];
            float part = Vector2.Distance(from, to);
            while (part > 0f && next <= along + part && next <= shownLength)
            {
                Vector2 point = Vector2.Lerp(from, to, (next - along) / part);
                SpriteRenderer dot = Dot(used);
                dot.enabled = true;
                float wobble = Mathf.Sin(Time.time * 5f + used * 1.3f);
                dot.transform.position = point + new Vector2(0f, wobble * 0.06f);
                float size = Mathf.Lerp(0.55f, 0.28f, next / Mathf.Max(0.01f, shownLength)); // Smaller at the end
                dot.transform.localScale = Vector3.one * (size * (1f + 0.15f * wobble));
                used++;
                next += spacing;
            }
            along += part;
            from = to;
        }
        for (int i = used; i < dots.Count; i++) dots[i].enabled = false;
    }

    private SpriteRenderer Dot(int index)
    {
        while (dots.Count <= index) dots.Add(SoftGlow.Add(dotRoot, 0.4f, color, 10));
        return dots[index];
    }

    // How far the tail goes around a point: 1 = a full circle. Parts closer than minRadius break it.
    // startAngle is where that part begins (degrees), signed is the direction (+ = anticlockwise).
    public float AroundPoint(Vector2 centre, float minRadius, out float startAngle, out float direction)
    {
        startAngle = 0f;
        direction = 1f;
        if (path.Count < 2) return 0f;

        float turned = 0f, best = 0f;
        Vector2 newer = (Vector2)transform.position - centre;
        if (newer.magnitude < minRadius) return 0f;
        for (int i = path.Count - 1; i >= 0; i--)
        {
            Vector2 older = path[i] - centre;
            if (older.magnitude < minRadius) break;
            turned += Vector2.SignedAngle(older, newer);
            if (Mathf.Abs(turned) > Mathf.Abs(best))
            {
                best = turned;
                startAngle = Mathf.Atan2(older.y, older.x) * Mathf.Rad2Deg;
            }
            newer = older;
        }
        direction = best >= 0f ? 1f : -1f;
        return Mathf.Abs(best) / 360f;
    }

    // Ending: every firefly flies to the bud, one after another
    public void SendTo(Vector2 target, float seconds)
    {
        leaving = true;
        StartCoroutine(Leave(target, seconds));
    }

    private IEnumerator Leave(Vector2 target, float seconds)
    {
        int count = 0;
        foreach (SpriteRenderer dot in dots) if (dot.enabled) count++;
        Vector2[] from = new Vector2[count];
        for (int i = 0; i < count; i++) from[i] = dots[i].transform.position;

        for (float time = 0f; time < seconds; time += Time.deltaTime)
        {
            for (int i = 0; i < count; i++)
            {
                float start = 0.6f * i / count;
                float t = Mathf.SmoothStep(0f, 1f, (time / seconds - start) / 0.4f);
                Vector2 offset = (from[i] - target) * (1f - t);
                float a = t * 200f * Mathf.Deg2Rad; // Curls in
                offset = new Vector2(offset.x * Mathf.Cos(a) - offset.y * Mathf.Sin(a), offset.x * Mathf.Sin(a) + offset.y * Mathf.Cos(a));
                dots[i].transform.position = target + offset;
                dots[i].enabled = t < 1f;
            }
            yield return null;
        }
        foreach (SpriteRenderer dot in dots) dot.enabled = false;
    }
}
