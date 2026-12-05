using System.Collections.Generic;
using UnityEngine;

// Underwater current (Level 2): pushes the player in one direction while they are inside the zone.
// It moves the player's position directly, so it works however the player controller sets its velocity.
// It does not make the player fail; it only makes walking against it slower.
[RequireComponent(typeof(Collider2D))]
public class WaterCurrent : MonoBehaviour
{
    [SerializeField] private Vector2 direction = Vector2.left;
    [SerializeField] private float strength = 3f; // Tiles per second. The test player walks at 6, so it can still walk against it.

    private readonly HashSet<Rigidbody2D> inside = new HashSet<Rigidbody2D>();

    private void Awake()
    {
        GetComponent<Collider2D>().isTrigger = true; // The player swims through the zone, it is not a wall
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

    // FixedUpdate does not run while Time.timeScale is 0, so the current also stops in A's pause menu
    private void FixedUpdate()
    {
        if (inside.Count == 0) return;

        Vector2 step = direction.normalized * strength * Time.fixedDeltaTime;
        foreach (Rigidbody2D body in inside)
        {
            if (body != null) body.position += step;
        }
    }

    // Shows the push direction as an arrow in the Scene view (helps D place it)
    private void OnDrawGizmos()
    {
        Vector3 center = transform.position;
        Vector3 end = center + (Vector3)direction.normalized * 1.5f;
        Gizmos.color = new Color(0.3f, 0.8f, 1f);
        Gizmos.DrawLine(center, end);
        Gizmos.DrawWireSphere(end, 0.15f);
    }
}