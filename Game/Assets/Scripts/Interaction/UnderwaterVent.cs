using System.Collections.Generic;
using UnityEngine;

// Underwater vent (Level 2): always on. Carries the player up the column, then lets them
// float near the top, bobbing gently up and down as if held by the water.
// How high the player goes is set by the column's height (Scale Y), so D can see it in the scene.
[RequireComponent(typeof(Collider2D))]
public class UnderwaterVent : MonoBehaviour
{
    [SerializeField] private float liftSpeed = 8f;        // Fastest upward speed in the column (tiles per second). Give to D.
    [SerializeField] private float hoverDepth = 0.6f;     // How far below the top the player floats (tiles)
    [SerializeField] private float bobAmount = 0.25f;     // How far the player drifts up and down while floating (tiles)
    [SerializeField] private float bobSpeed = 2f;         // How fast the bobbing is
    [SerializeField] private float followStrength = 5f;   // How firmly the water pulls the player towards the floating height

    private Collider2D column;
    private readonly HashSet<Rigidbody2D> inside = new HashSet<Rigidbody2D>();

    private void Awake()
    {
        column = GetComponent<Collider2D>();
        column.isTrigger = true; // The player passes through the column
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && other.attachedRigidbody != null)
        {
            inside.Add(other.attachedRigidbody);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.attachedRigidbody != null) inside.Remove(other.attachedRigidbody);
    }

    // Steers the player's vertical speed towards a floating height that slowly moves up and down.
    // Far below it, the player rises at up to liftSpeed; close to it, they follow the gentle bob.
    // FixedUpdate stops while Time.timeScale is 0 (A's pause menu).
    private void FixedUpdate()
    {
        if (inside.Count == 0) return;

        float floatHeight = column.bounds.max.y - hoverDepth + Mathf.Sin(Time.time * bobSpeed) * bobAmount;

        foreach (Rigidbody2D body in inside)
        {
            if (body == null) continue;

            // Let a jump inside the column carry the player out of it
            if (body.velocity.y > liftSpeed) continue;

            float verticalSpeed = (floatHeight - body.position.y) * followStrength;
            verticalSpeed = Mathf.Clamp(verticalSpeed, -liftSpeed, liftSpeed);
            body.velocity = new Vector2(body.velocity.x, verticalSpeed);
        }
    }

    // Shows the blow direction in the Scene view (helps D place it)
    private void OnDrawGizmos()
    {
        Vector3 center = transform.position;
        Gizmos.color = new Color(0.6f, 0.9f, 1f);
        Gizmos.DrawLine(center, center + Vector3.up * 1.5f);
        Gizmos.DrawWireSphere(center + Vector3.up * 1.5f, 0.15f);
    }
}