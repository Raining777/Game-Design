using UnityEngine;

// Bending branch (Level 3 climb), like a diving board. The further out the player stands and the longer
// they stay, the lower it bends. Jumping off while it is bent springs the player higher than a normal jump.
// When the player leaves, it springs back and wobbles. Needs no light.
//
// Prefab layout (place this object where the branch joins the trunk):
//   BendingBranch (this script; Scale 1. To make it point left, set Rotation Y to 180)
//     Branch      (Square sprite + BoxCollider2D, NOT a trigger, Layer Ground;
//                  Position X = half the length, Scale X = length, Scale Y = thickness)
//   For E's art: one straight branch picture with its Pivot at the trunk end works; the script only turns it.
public class BendingBranch : MonoBehaviour
{
    [SerializeField] private Collider2D branchCollider;

    [Header("Bending")]
    [SerializeField] private float maxBend = 25f;       // Degrees at the tip after standing a while
    [SerializeField] private float bendTime = 1.2f;     // Seconds standing still to reach the full bend
    [SerializeField] private float stiffness = 60f;     // How strongly it springs back
    [SerializeField] private float damping = 5f;        // How quickly the wobble settles

    [Header("Spring jump")]
    [Tooltip("Extra upward speed at full bend when jumping off (tiles per second). Scales with how bent it is.")]
    [SerializeField] private float launchBoost = 8f;

    private Rigidbody2D player;
    private Collider2D playerCollider;
    private Quaternion baseRotation; // As placed
    private float bend;         // Current bend in degrees (0 = straight, positive = down)
    private float bendVelocity;
    private float standTime;
    private bool standing;
    private float length;

    private void Awake()
    {
        if (branchCollider == null) branchCollider = GetComponentInChildren<Collider2D>();
        baseRotation = transform.rotation;
        length = branchCollider != null ? branchCollider.bounds.size.magnitude : 3f;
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

    private void FixedUpdate()
    {
        float dt = Time.fixedDeltaTime;
        bool wasStanding = standing;
        standing = PlayerStandingOn(out float reach);

        if (standing) standTime += dt;
        else standTime = 0f;

        // Jumped off while bent: the branch flings the player upwards
        if (wasStanding && !standing && player != null && player.velocity.y > 0.5f)
        {
            float bentPart = Mathf.Clamp01(bend / Mathf.Max(1f, maxBend));
            player.velocity += Vector2.up * (launchBoost * bentPart);
        }

        // Target bend: further out and longer standing = lower
        float target = standing ? maxBend * reach * Mathf.Clamp01(standTime / Mathf.Max(0.01f, bendTime)) : 0f;
        float accel = (target - bend) * stiffness - bendVelocity * damping;
        bendVelocity += accel * dt;
        bend += bendVelocity * dt;

        // Turning around its own Z: the tip goes down (also when it points left with Rotation Y 180)
        Quaternion oldRotation = transform.rotation;
        Quaternion newRotation = baseRotation * Quaternion.Euler(0f, 0f, -bend);
        transform.rotation = newRotation;

        // Keep the player on the branch while it moves
        if (standing && player != null)
        {
            Vector2 pivot = transform.position;
            Vector2 offset = player.position - pivot;
            Quaternion turn = newRotation * Quaternion.Inverse(oldRotation);
            player.position = pivot + (Vector2)(turn * offset);
        }
    }

    // Standing = touching the branch from above. reach = 0 at the trunk, 1 at the tip
    private bool PlayerStandingOn(out float reach)
    {
        reach = 0f;
        if (player == null || playerCollider == null || branchCollider == null) return false;
        if (!branchCollider.IsTouching(playerCollider)) return false;

        Vector2 feet = new Vector2(playerCollider.bounds.center.x, playerCollider.bounds.min.y);
        Vector2 onBranch = branchCollider.ClosestPoint(feet);
        if (feet.y < onBranch.y - 0.15f) return false; // Touching from the side or below

        float along = Vector2.Dot(onBranch - (Vector2)transform.position, transform.right);
        reach = Mathf.Clamp01(along / Mathf.Max(0.1f, length));
        return true;
    }

    // Shows how far down the tip can bend
    private void OnDrawGizmosSelected()
    {
        Collider2D c = branchCollider != null ? branchCollider : GetComponentInChildren<Collider2D>();
        float len = c != null ? c.bounds.size.magnitude : 3f;
        Vector3 bent = (transform.rotation * Quaternion.Euler(0f, 0f, -maxBend)) * Vector3.right;
        Gizmos.color = new Color(0.6f, 1f, 0.4f, 0.6f);
        Gizmos.DrawLine(transform.position, transform.position + bent * len);
    }
}
