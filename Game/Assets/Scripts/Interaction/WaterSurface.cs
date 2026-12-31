using System.Collections.Generic;
using UnityEngine;

// A pool the light can be put on (Level 4). Set Size; the surface is the top of the box.
// Falling in sends the player back to the checkpoint.
[RequireComponent(typeof(BoxCollider2D))]
public class WaterSurface : MonoBehaviour
{
    [SerializeField] private Vector2 size = new Vector2(20f, 6f);
    [Tooltip("Seconds for the circle to shrink to its smallest size on this pool. 0 = it never shrinks.")]
    [SerializeField] private float shrinkTime = 0f;
    [Tooltip("How far under the surface the player falls before she is sent back.")]
    [SerializeField] private float safeDepth = 0.8f;

    [Header("Look (leave the sprite empty to use your own art)")]
    [SerializeField] private Sprite sprite;
    [SerializeField] private Color color = new Color(0.55f, 0.75f, 0.82f, 1f);

    private static readonly List<WaterSurface> all = new List<WaterSurface>();
    private BoxCollider2D box;

    public float ShrinkTime => shrinkTime;
    public float Height => box.bounds.max.y;

    private void Awake()
    {
        box = GetComponent<BoxCollider2D>();
        box.isTrigger = true;
        box.size = size;
        box.offset = Vector2.zero;
        if (sprite != null) TimeThing.AddLook(transform, "Look", sprite, size, color, -5);

        // Narrower than the pool, so it never reaches through a wall beside it
        GameObject deep = new GameObject("Deep Water");
        deep.tag = "Hazard";
        deep.transform.SetParent(transform, false);
        deep.transform.localPosition = new Vector3(0f, size.y / 2f - safeDepth - 0.6f, 0f);
        BoxCollider2D hazard = deep.AddComponent<BoxCollider2D>();
        hazard.isTrigger = true;
        hazard.size = new Vector2(Mathf.Max(0.1f, size.x - 1f), 1.2f);
    }

    private void OnEnable() { all.Add(this); }
    private void OnDisable() { all.Remove(this); }

    // The nearest surface under this point, or null
    public static WaterSurface Under(Vector2 point, float maxDrop)
    {
        WaterSurface best = null;
        foreach (WaterSurface pool in all)
        {
            Bounds b = pool.box.bounds;
            if (point.x < b.min.x || point.x > b.max.x) continue;
            float drop = point.y - b.max.y;
            if (drop < -0.1f || drop > maxDrop) continue;
            if (best == null || b.max.y > best.Height) best = pool;
        }
        return best;
    }

    private void OnDrawGizmos()
    {
        if (Application.isPlaying) return;
        Gizmos.color = new Color(0.4f, 0.7f, 0.9f, 0.45f);
        Gizmos.DrawCube(transform.position, size);
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireCube(transform.position, size);
    }
}
