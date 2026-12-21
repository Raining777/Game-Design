using System.Collections.Generic;
using UnityEngine;

// Crab: while awake it walks back and forth, carrying the player
[RequireComponent(typeof(Rigidbody2D))]
public class Crab : LightReceiver
{
    [SerializeField] private float travelDistance = 4f; // Tiles from the start point; negative walks left.
    [SerializeField] private float speed = 2f;          // Tiles per second.
    [Tooltip("Collider width in world units, set when the game starts. 0 = keep the collider as drawn in the editor.")]
    [SerializeField] private float colliderWidth = 2.12f;

    private Rigidbody2D body;
    private Collider2D crabCollider;
    private Vector2 startPoint;
    private Vector2 endPoint;
    private bool movingToEnd = true;

    // Everything currently standing on the crab's back
    private readonly HashSet<Rigidbody2D> riders = new HashSet<Rigidbody2D>();

    protected override void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        body.bodyType = RigidbodyType2D.Kinematic; // Moved by this script, not by gravity
        body.interpolation = RigidbodyInterpolation2D.Interpolate;

        crabCollider = GetComponent<Collider2D>();
        // No friction, so the only sideways push on riders is the one this script applies
        if (colliderWidth > 0f) LandingContact.Width(crabCollider, colliderWidth);
        crabCollider.sharedMaterial = new PhysicsMaterial2D("CrabNoFriction") { friction = 0f };

        startPoint = transform.position;
        endPoint = startPoint + Vector2.right * travelDistance;

        base.Awake();
    }

    // FixedUpdate does not run while Time.timeScale is 0, so the crab also stops in A's pause menu
    private void FixedUpdate()
    {
        if (!IsAwake) return;

        Vector2 target = movingToEnd ? endPoint : startPoint;
        Vector2 next = Vector2.MoveTowards(body.position, target, speed * Time.fixedDeltaTime);
        Vector2 step = next - body.position;

        body.MovePosition(next);

        // Carry riders by the same amount the crab moved this step
        foreach (Rigidbody2D rider in riders)
        {
            if (rider != null) rider.position += step;
        }

        // Turn around at either end
        if ((next - target).sqrMagnitude < 0.0001f) movingToEnd = !movingToEnd;
    }

    // Keep track of what is standing on top of the crab
    private void OnCollisionEnter2D(Collision2D collision) => TrackRider(collision);
    private void OnCollisionStay2D(Collision2D collision) => TrackRider(collision);

    private void TrackRider(Collision2D collision)
    {
        Rigidbody2D other = collision.rigidbody;
        if (other == null || other.bodyType != RigidbodyType2D.Dynamic) return;

        bool onTop = LandingContact.FromAbove(collision);
        if (onTop) riders.Add(other);
        else riders.Remove(other);
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.rigidbody != null) riders.Remove(collision.rigidbody);
    }

    // Return to checkpoint
    protected override void OnReset()
    {
        body.position = startPoint;
        transform.position = startPoint;
        movingToEnd = true;
        riders.Clear();
    }

    // Shows the walking path in the Scene view when the crab is selected
    private void OnDrawGizmosSelected()
    {
        Vector3 from = Application.isPlaying ? (Vector3)startPoint : transform.position;
        Vector3 to = from + Vector3.right * travelDistance;
        Gizmos.color = new Color(1f, 0.5f, 0.2f);
        Gizmos.DrawLine(from, to);
        Gizmos.DrawWireSphere(to, 0.2f);
    }
}