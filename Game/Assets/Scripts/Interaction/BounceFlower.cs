using UnityEngine;

// Bounce flower: while awake, the player bounces high when landing on it from above
public class BounceFlower : LightReceiver
{
    [SerializeField] private float bounceVelocity = 14f; // Convert to "tiles of height" later and give the number to D

    private Collider2D flowerCollider;

    protected override void Awake()
    {
        flowerCollider = GetComponent<Collider2D>();
        base.Awake(); // Must call the base Awake so the starting state is set
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!IsAwake) return;                                 // Asleep: acts as a normal platform
        if (!collision.collider.CompareTag("Player")) return; // Only bounce the player

        Rigidbody2D playerBody = collision.rigidbody;
        if (playerBody == null) return;

        // Only counts as landing from above if the player's feet are near the top of the flower
        bool fromAbove = collision.collider.bounds.min.y >= flowerCollider.bounds.max.y - 0.1f;
        if (!fromAbove) return;

        playerBody.velocity = new Vector2(playerBody.velocity.x, bounceVelocity);
    }
}