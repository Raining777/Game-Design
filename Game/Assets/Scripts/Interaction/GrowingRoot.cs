using UnityEngine;

// Growing root (D request 4): a knot on the tree trunk. Given the light, a root grows out of the knot
// into a walkable path (a bridge when horizontal, a step / pillar when vertical).
// Taking the light back shrinks it into the knot, so anyone standing on it falls. A checkpoint resets it at once.
//
// Prefab layout:
//   GrowingRoot (this script, at the knot; keep Scale 1)
//     Knot      (SpriteRenderer: the knot on the trunk; drag into Visual so it lights up)
//     Platform  (Square sprite + BoxCollider2D, Layer Ground; the script sizes and places it)
public class GrowingRoot : LightReceiver
{
    [Header("Root")]
    [SerializeField] private Transform platform;
    [Tooltip("Which way the root grows. (1, 0) = right as a bridge, (0, 1) = up as a pillar.")]
    [SerializeField] private Vector2 growDirection = Vector2.right;
    [SerializeField] private float fullLength = 9f;     // Tiles when fully grown
    [SerializeField] private float thickness = 0.5f;    // Tiles
    [SerializeField] private float growSpeed = 4f;      // Tiles per second, growing and shrinking
    [Tooltip("Small stub left in the knot while asleep (not solid).")]
    [SerializeField] private float minLength = 0.4f;

    private Collider2D platformCollider;
    private float length;
    private Rigidbody2D player;
    private Collider2D playerCollider;

    public bool IsFullyGrown => Mathf.Approximately(length, fullLength);

    protected override void Awake()
    {
        if (platform != null) platformCollider = platform.GetComponent<Collider2D>();
        length = minLength;
        ApplyLength();
        base.Awake();
    }

    private void Start()
    {
        GameObject p = GameObject.FindWithTag("Player");
        if (p != null)
        {
            player = p.GetComponent<Rigidbody2D>();
            playerCollider = p.GetComponent<Collider2D>();
        }
    }

    // Grows in FixedUpdate so it moves together with the physics (and can carry the player)
    private void FixedUpdate()
    {
        float target = IsAwake ? fullLength : minLength;
        if (Mathf.Approximately(length, target)) return;

        bool growing = target > length;
        length = Mathf.MoveTowards(length, target, growSpeed * Time.fixedDeltaTime);
        ApplyLength();
        if (growing) PushPlayerAhead();
    }

    // If the player is in the way while the root grows, the tip carries them along:
    // a pillar lifts the player up, a bridge pushes them sideways. Nobody ends up stuck inside it.
    private void PushPlayerAhead()
    {
        if (player == null || playerCollider == null || player.bodyType != RigidbodyType2D.Dynamic) return;

        Vector2 dir = Direction();
        Vector2 side = new Vector2(-dir.y, dir.x);
        Bounds b = playerCollider.bounds;
        Vector2 rel = (Vector2)b.center - (Vector2)transform.position;

        float halfAlong = Mathf.Abs(b.extents.x * dir.x) + Mathf.Abs(b.extents.y * dir.y);
        float halfSide = Mathf.Abs(b.extents.x * side.x) + Mathf.Abs(b.extents.y * side.y);
        float along = Vector2.Dot(rel, dir);
        float across = Vector2.Dot(rel, side);

        bool inLine = Mathf.Abs(across) < thickness * 0.5f + halfSide - 0.02f; // In the root's path
        float backEdge = along - halfAlong;
        bool overlapping = backEdge < length && along + halfAlong > 0f;
        if (!inLine || !overlapping) return;

        player.position += dir * (length - backEdge + 0.01f);

        // Stop any speed going back into the root (e.g. falling onto a rising pillar)
        float into = Vector2.Dot(player.velocity, dir);
        if (into < 0f) player.velocity -= dir * into;
    }

    private Vector2 Direction() => growDirection.sqrMagnitude > 0.0001f ? growDirection.normalized : Vector2.right;

    // Checkpoint: back into the knot straight away
    protected override void OnReset()
    {
        length = minLength;
        ApplyLength();
    }

    // Places the platform from the knot outwards, along the grow direction
    private void ApplyLength()
    {
        if (platform == null) return;

        Vector2 dir = Direction();
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

        platform.localPosition = dir * (length * 0.5f);
        platform.localRotation = Quaternion.Euler(0f, 0f, angle);
        platform.localScale = new Vector3(Mathf.Max(0.01f, length), thickness, 1f);

        // The stub in the knot is only for looks; the player can stand on it once it has started growing
        if (platformCollider != null) platformCollider.enabled = length > minLength + 0.05f;
    }

    private void OnValidate()
    {
        fullLength = Mathf.Max(minLength, fullLength);
        if (platform == null || Application.isPlaying) return;
        length = fullLength; // Show the full root in the editor so D can see where it will reach
        ApplyLength();
    }

    // Outline of the fully grown root
    private void OnDrawGizmosSelected()
    {
        Vector2 dir = growDirection.sqrMagnitude > 0.0001f ? growDirection.normalized : Vector2.right;
        Vector2 side = new Vector2(-dir.y, dir.x) * (thickness * 0.5f);
        Vector2 a = transform.position;
        Vector2 b = a + dir * fullLength;
        Gizmos.color = new Color(0.6f, 1f, 0.4f, 0.8f);
        Gizmos.DrawLine(a + side, b + side);
        Gizmos.DrawLine(a - side, b - side);
        Gizmos.DrawLine(b + side, b - side);
    }
}
