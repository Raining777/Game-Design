using UnityEngine;

// Thorns in the sky (Level 5). Touching them knocks fireflies out of the tail; never a checkpoint.
// Only the player's body counts, not the tail. Set the size on BloomingThorns; it may be rotated.
[RequireComponent(typeof(BloomingThorns))]
public class SkyThorns : MonoBehaviour
{
    [SerializeField] private float tailLost = 4f;
    [Range(0f, 1f)] [SerializeField] private float speedKept = 0.5f;

    private static float safeUntil; // Shared, so a row of thorns hurts once
    private BloomingThorns look;

    private void Awake()
    {
        look = GetComponent<BloomingThorns>();
        BoxCollider2D box = gameObject.AddComponent<BoxCollider2D>();
        box.isTrigger = true;
        box.size = look.Size;
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (look.IsBlooming || Time.time < safeUntil && safeUntil < Time.time + 2f) return;
        FireflyTail tail = other.GetComponent<FireflyTail>();
        if (tail == null) return;
        safeUntil = Time.time + 1f;
        tail.Scatter(tailLost);
        SkyFlight flight = other.GetComponent<SkyFlight>();
        if (flight != null) flight.SlowDown(speedKept);
    }
}
