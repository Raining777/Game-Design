using UnityEngine;

// Growing root (D request 4): a knot on the tree trunk.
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

    internal Transform MovingPlatform => platform;
    internal Collider2D Solid => platformCollider;
    internal bool GrowsRight => Direction().x > .999f;
    internal float Reach => fullLength;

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

    // Grows in FixedUpdate so it moves together with the physics
    private void FixedUpdate()
    {
        float target = IsAwake ? fullLength : minLength;
        if (Mathf.Approximately(length, target)) return;

        bool growing = target > length;
        float before = length;
        length = Mathf.MoveTowards(length, target, growSpeed * Time.fixedDeltaTime);
        ApplyLength();
        if (growing && !PushPlayerAhead())
        {
            length = before; // No room for the player: wait until they move
            ApplyLength();
        }
    }

    // If the player is in the way while the root grows, the tip carries them along.
    // When a wall or ceiling is in the way, they slide off to the side instead of being pushed into it.
    // Returns false if there is no free place for them at all.
    private bool PushPlayerAhead()
    {
        if (player == null || playerCollider == null || player.bodyType != RigidbodyType2D.Dynamic) return true;

        Vector2 dir = Direction();
        Vector2 side = new Vector2(-dir.y, dir.x);
        Bounds b = playerCollider.bounds;
        Vector2 rel = (Vector2)b.center - (Vector2)transform.position;

        float halfAlong = Mathf.Abs(b.extents.x * dir.x) + Mathf.Abs(b.extents.y * dir.y);
        float halfSide = Mathf.Abs(b.extents.x * side.x) + Mathf.Abs(b.extents.y * side.y);
        float clearAcross = thickness * 0.5f + halfSide - 0.02f; // Further to the side than this = not in the way
        float across = Vector2.Dot(rel, side);
        float backEdge = Vector2.Dot(rel, dir) - halfAlong;
        float push = length - backEdge + 0.01f;

        bool inLine = Mathf.Abs(across) < clearAcross;
        bool atTip = push > 0.01f && push < minLength + 0.3f; // Deeper than this = beside the root, not in front of it
        if (!inLine || !atTip) return true;

        // First look for room that keeps them on the tip, then for room beside the root
        return MovePlayer(b, dir, side, across, clearAcross, push, true)
            || MovePlayer(b, dir, side, across, clearAcross, push, false);
    }

    // Tries straight ahead first, then a little further to each side
    private bool MovePlayer(Bounds b, Vector2 dir, Vector2 side, float across, float clearAcross, float push, bool stayOnTip)
    {
        for (int i = 0; i <= SideSteps; i++)
        {
            for (int sign = 1; sign >= -1; sign -= 2)
            {
                float slide = i * SideStep * sign;
                bool onTip = Mathf.Abs(across + slide) < clearAcross;
                if (onTip != stayOnTip) continue;
                Vector2 move = side * slide + (onTip ? dir * push : Vector2.zero);
                if (!HasRoom((Vector2)b.center + move, b.size)) continue;

                player.position += move;
                // Stop any speed going back into the root (e.g. falling onto a rising pillar)
                float into = Vector2.Dot(player.velocity, dir);
                if (onTip && into < 0f) player.velocity -= dir * into;
                return true;
            }
        }
        return false;
    }

    private const int SideSteps = 30;
    private const float SideStep = 0.05f;
    private static readonly Collider2D[] found = new Collider2D[8];

    // Free of ground, not counting this root
    private bool HasRoom(Vector2 centre, Vector2 size)
    {
        ContactFilter2D ground = new ContactFilter2D { useTriggers = false };
        ground.SetLayerMask(1 << platform.gameObject.layer);
        // Slightly smaller, so standing on the floor or touching a wall is fine
        int count = Physics2D.OverlapBox(centre, size - Vector2.one * 0.06f, 0f, ground, found);
        for (int i = 0; i < count; i++)
            if (found[i] != platformCollider && !found[i].usedByEffector) return false;
        return true;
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

        // The stub in the knot is only for looks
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
