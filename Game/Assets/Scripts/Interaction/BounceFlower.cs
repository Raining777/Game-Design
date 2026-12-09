using System;
using UnityEngine;

// Bounce flower: lights up by itself when the player touches it, and stays lit while the player
// is still around it (bouncing straight up keeps it lit). It goes dark once the player moves away
// to the side. It does not use the player's light, so E ignores it.
// While lit, the player bounces high when landing on it from above.
// (Turn off Wake On Touch to go back to the old "give the light with E" behaviour.)
public class BounceFlower : LightReceiver
{
    [SerializeField] private float bounceVelocity = 14f; // Convert to "tiles of height" later and give the number to D

    [Header("Touch to wake")]
    [Tooltip("On: lights up when touched and does not use the player's light. Off: needs the light from E.")]
    [SerializeField] private bool wakeOnTouch = true;
    [Tooltip("How far to the side (tiles from the flower's edge) the player can be before it starts to go dark. Height does not matter, so bouncing keeps it lit.")]
    [SerializeField] private float stayLitRange = 1.5f;
    [Tooltip("Seconds the flower stays lit after the player has moved out of range.")]
    [SerializeField] private float stayLitAfterLeaving = 0.8f;

    [Header("Squash when the player bounces")]
    [SerializeField] private Vector2 bounceSquash = new Vector2(0.3f, -0.35f); // Wider and flatter for a moment
    [SerializeField] private float squashDuration = 0.4f;

    // Raised every time the player bounces off this flower (E hooks sound / Animator trigger here)
    public event Action<BounceFlower> Bounced;

    public override bool UsesPlayerLight => base.UsesPlayerLight && !wakeOnTouch;

    private Collider2D flowerCollider;
    private Transform player;  // Remembered from the last touch
    private float sleepTimer;

    protected override void Awake()
    {
        flowerCollider = GetComponent<Collider2D>();
        base.Awake(); // Must call the base Awake so the starting state is set
    }

    protected override void Update()
    {
        base.Update(); // Colour fade and pop animation from LightReceiver

        if (!wakeOnTouch || AlwaysAwake || !IsAwake || player == null) return;

        if (PlayerIsNear())
        {
            sleepTimer = stayLitAfterLeaving; // Still around: keep the countdown full
            return;
        }

        // Moved away: go dark after a short moment
        sleepTimer -= Time.deltaTime;
        if (sleepTimer <= 0f)
        {
            player = null;
            Sleep();
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.collider.CompareTag("Player")) return; // Only the player

        if (wakeOnTouch)
        {
            player = collision.transform;
            sleepTimer = stayLitAfterLeaving;
            WakeWithoutLight(); // Lights up the moment the player touches it
        }

        if (!IsAwake) return; // Light-mode flower that is asleep: acts as a normal platform

        Rigidbody2D playerBody = collision.rigidbody;
        if (playerBody == null) return;

        // Only counts as landing from above if the player's feet are near the top of the flower
        bool fromAbove = collision.collider.bounds.min.y >= flowerCollider.bounds.max.y - 0.1f;
        if (!fromAbove) return;

        playerBody.velocity = new Vector2(playerBody.velocity.x, bounceVelocity);
        PunchVisual(bounceSquash, squashDuration);
        SetAnimatorTrigger(AnimatorParams.Bounce);
        Bounced?.Invoke(this);
    }

    // Only the sideways distance counts, so bouncing high above the flower keeps it lit
    private bool PlayerIsNear()
    {
        Bounds b = flowerCollider.bounds;
        float x = player.position.x;
        float sideways = Mathf.Max(0f, Mathf.Max(b.min.x - x, x - b.max.x));
        return sideways <= stayLitRange;
    }

    // Return to checkpoint: forget any contact
    protected override void OnReset()
    {
        player = null;
        sleepTimer = 0f;
    }

    // Shows how far to the side the player can go before the flower starts to go dark
    private void OnDrawGizmosSelected()
    {
        if (!wakeOnTouch) return;
        Collider2D c = flowerCollider != null ? flowerCollider : GetComponent<Collider2D>();
        if (c == null) return;
        Bounds b = c.bounds;
        Gizmos.color = new Color(1f, 0.9f, 0.3f, 0.6f);
        float left = b.min.x - stayLitRange;
        float right = b.max.x + stayLitRange;
        Gizmos.DrawLine(new Vector3(left, b.min.y), new Vector3(left, b.max.y + 4f));
        Gizmos.DrawLine(new Vector3(right, b.min.y), new Vector3(right, b.max.y + 4f));
    }
}
