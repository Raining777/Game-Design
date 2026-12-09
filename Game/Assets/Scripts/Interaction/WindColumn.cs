using UnityEngine;

// Dandelion updraft (D request 6). Always on, needs no light.
// Only works while the player's centre is inside the column: it cancels gravity and blows the player up
// to near the top, where they bob. Gusts make it bumpy and push the player gently sideways.
// The moment the player leaves the column, normal gravity takes over again.
// (Different from UnderwaterVent: no floating outside, and it is gusty.)
//
// Set the column size with the BoxCollider2D (Is Trigger).
[RequireComponent(typeof(BoxCollider2D))]
public class WindColumn : MonoBehaviour
{
    [SerializeField] private float liftSpeed = 7f;     // Upward speed in the lower part of the column (tiles per second)
    [Tooltip("Distance below the top where the lift eases off, so the player bobs near the top instead of flying out.")]
    [SerializeField] private float slowZone = 1.8f;
    [SerializeField] private float gustStrength = 4.5f; // How strong the up-and-down gusts are
    [SerializeField] private float gustSpeed = 1.6f;    // How quickly the gusts change
    [SerializeField] private float sideWobble = 1.6f;   // Sideways push from the gusts (tiles per second)
    [SerializeField] private float steer = 10f;         // How quickly the player's speed follows the wind

    private BoxCollider2D zone;
    private Rigidbody2D player;
    private Collider2D playerCollider;
    private float seed;

    private void Awake()
    {
        zone = GetComponent<BoxCollider2D>();
        zone.isTrigger = true;
        seed = Random.Range(0f, 100f);
    }

    private void Start()
    {
        GameObject p = GameObject.FindWithTag("Player");
        if (p != null)
        {
            playerCollider = p.GetComponent<Collider2D>();
            player = p.GetComponent<Rigidbody2D>();
        }
    }

    private void FixedUpdate()
    {
        if (player == null || playerCollider == null || player.bodyType != RigidbodyType2D.Dynamic) return;

        Bounds column = zone.bounds;
        Vector3 centre = playerCollider.bounds.center;
        centre.z = column.center.z;
        if (!column.Contains(centre)) return; // Only the player's centre counts

        float dt = Time.fixedDeltaTime;
        float t = Time.time * gustSpeed;
        float gust = Mathf.PerlinNoise(t, seed) * 2f - 1f;          // -1..1
        float sideGust = Mathf.PerlinNoise(t, seed + 37f) * 2f - 1f;

        // Strong lift low down, easing to nothing at the top; gusts on top of that
        float distanceToTop = column.max.y - centre.y;
        float target = liftSpeed * Mathf.Clamp01(distanceToTop / slowZone) + gust * gustStrength * 0.5f;

        float vy = Mathf.Lerp(player.velocity.y, target, 1f - Mathf.Exp(-steer * dt));
        vy -= Physics2D.gravity.y * player.gravityScale * dt; // Cancel the gravity Unity adds this step
        player.velocity = new Vector2(player.velocity.x, vy);

        // Sideways drift moves the position directly, so the movement script does not cancel it
        player.position += Vector2.right * (sideGust * sideWobble * dt);
    }

    private void OnDrawGizmos()
    {
        BoxCollider2D box = zone != null ? zone : GetComponent<BoxCollider2D>();
        if (box == null) return;
        Bounds b = box.bounds;
        Gizmos.color = new Color(0.8f, 0.95f, 1f, 0.5f);
        Gizmos.DrawWireCube(b.center, b.size);
        // Arrow up, and the line where the lift starts to ease off
        Vector3 bottom = new Vector3(b.center.x, b.min.y);
        Vector3 top = new Vector3(b.center.x, b.max.y);
        Gizmos.DrawLine(bottom, top);
        Gizmos.DrawLine(top, top + new Vector3(-0.3f, -0.4f));
        Gizmos.DrawLine(top, top + new Vector3(0.3f, -0.4f));
        Gizmos.color = new Color(0.8f, 0.95f, 1f, 0.25f);
        Gizmos.DrawLine(new Vector3(b.min.x, b.max.y - slowZone), new Vector3(b.max.x, b.max.y - slowZone));
    }
}
