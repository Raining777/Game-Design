using UnityEngine;

// Temporary test player for Sandbox_C only. Will be replaced by B's player.
[RequireComponent(typeof(Rigidbody2D))]
public class TempTestPlayer : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float jumpVelocity = 10f;
    [SerializeField] private int maxJumps = 2; // 1 ground jump + 1 air jump (double jump)

    [Header("Placeholder look (E will replace this)")]
    [SerializeField] private Color brightColor = new Color(0.3f, 0.6f, 1f);    // Holding the light
    [SerializeField] private Color dimColor = new Color(0.15f, 0.25f, 0.45f);  // Light given away

    private Rigidbody2D body;
    private Collider2D bodyCollider;
    private SpriteRenderer spriteRenderer;
    private PlayerLight playerLight;
    private int jumpsLeft;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        bodyCollider = GetComponent<Collider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        playerLight = GetComponent<PlayerLight>();
        jumpsLeft = maxJumps;
    }

    private void OnEnable()
    {
        if (playerLight != null) playerLight.LightCountChanged += UpdateBrightness;
    }

    private void OnDisable()
    {
        if (playerLight != null) playerLight.LightCountChanged -= UpdateBrightness;
    }

    // Bright while holding light, dim once it has been given away
    private void UpdateBrightness(int current, int max)
    {
        if (spriteRenderer != null) spriteRenderer.color = current > 0 ? brightColor : dimColor;
    }

    private void Update()
    {
        // Move left/right with A/D or the arrow keys
        float x = Input.GetAxisRaw("Horizontal");
        body.velocity = new Vector2(x * moveSpeed, body.velocity.y);

        // Refill jumps when standing on something and not moving upwards
        // (the velocity check stops the refill on the frame the player jumps)
        if (IsGrounded() && body.velocity.y <= 0.01f)
        {
            jumpsLeft = maxJumps;
        }

        // Jump with Space: works on the ground and once more in the air
        if (Input.GetKeyDown(KeyCode.Space) && jumpsLeft > 0)
        {
            body.velocity = new Vector2(body.velocity.x, jumpVelocity);
            jumpsLeft--;
        }
    }

    // Checks a thin box just below the player's feet; touching anything counts as grounded
    // Checks a thin box just below the player's feet for any solid collider.
    // The box starts right at the feet because Unity's 2D physics leaves a tiny gap
    // between colliders, so a box that starts lower can miss the ground.
    private bool IsGrounded()
    {
        Bounds b = bodyCollider.bounds;
        Vector2 center = new Vector2(b.center.x, b.min.y - 0.05f);
        Vector2 size = new Vector2(b.size.x * 0.9f, 0.1f);

        foreach (Collider2D hit in Physics2D.OverlapBoxAll(center, size, 0f))
        {
            // Ignore the player's own collider and triggers (e.g. seeds later on)
            if (hit != bodyCollider && !hit.isTrigger) return true;
        }
        return false;
    }
}