using System.Collections.Generic;
using UnityEngine;

// D sandbox PROTOTYPE, temporary: the official version from B / C will replace it. Level 4: one thing that exists only in the past or only in the present.
// The light circle swaps the two. Pictures are cut by the sprite mask, colliders are cut here to match.
public class ProtoPastPresent : MonoBehaviour
{
    public enum Era { Past, Present }
    public enum Shape { Floor, Wall, Cell }
    public Era era;
    public Shape shape;

    public static readonly List<ProtoPastPresent> All = new List<ProtoPastPresent>();
    public BoxCollider2D Box { get; private set; }

    void Awake() { Box = GetComponent<BoxCollider2D>(); Apply(false, Vector2.zero, 0f); }
    void OnEnable() { All.Add(this); }
    void OnDisable() { All.Remove(this); }

    public void Apply(bool lit, Vector2 c, float r)
    {
        Vector2 p = transform.position, half = (Vector2)transform.lossyScale * 0.5f;
        float x0 = p.x - half.x, x1 = p.x + half.x, y0 = p.y - half.y, y1 = p.y + half.y;

        if (!lit) { Set(era == Era.Present, x0, x1, y0, y1); return; }

        if (shape == Shape.Cell)
        {
            bool inside = Vector2.Distance(p, c) < r;
            Set(inside == (era == Era.Past), x0, x1, y0, y1);
        }
        else if (shape == Shape.Floor)
        {
            float dy = Mathf.Abs(y1 - c.y);
            if (dy >= r) { Set(era == Era.Present, x0, x1, y0, y1); return; }
            float dx = Mathf.Sqrt(r * r - dy * dy);
            float a = Mathf.Max(x0, c.x - dx), b = Mathf.Min(x1, c.x + dx);
            Set(b - a > 0.3f, a, b, y0, y1);
        }
        else if (era == Era.Past)
        {
            float dx = Mathf.Abs(Mathf.Clamp(c.x, x0, x1) - c.x);
            if (dx >= r) { Set(false, x0, x1, y0, y1); return; }
            float h = Mathf.Sqrt(r * r - dx * dx);
            float a = Mathf.Max(y0, c.y - h), b = Mathf.Min(y1, c.y + h);
            Set(b - a > 0.1f, x0, x1, a, b);
        }
        else
        {
            // Present wall: only the part above the circle is left hanging
            float dx = Mathf.Max(Mathf.Abs(x0 - c.x), Mathf.Abs(x1 - c.x));
            if (dx >= r) { Set(true, x0, x1, y0, y1); return; }
            float a = Mathf.Max(y0, c.y + Mathf.Sqrt(r * r - dx * dx));
            Set(y1 - a > 0.1f, x0, x1, a, y1);
        }
    }

    void Set(bool on, float x0, float x1, float y0, float y1)
    {
        if (Box == null) return;
        Vector2 p = transform.position, s = transform.lossyScale;
        Box.enabled = on;
        if (!on || x1 <= x0 || y1 <= y0 || shape == Shape.Cell) return;
        Box.offset = new Vector2(((x0 + x1) * 0.5f - p.x) / s.x, ((y0 + y1) * 0.5f - p.y) / s.y);
        Box.size = new Vector2((x1 - x0) / s.x, (y1 - y0) / s.y);
    }
}
