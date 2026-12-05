using UnityEngine;

// Vine bridge: a solid platform only while awake.
// Asleep, it shows as a faint outline and the player falls through it.
// The root keeps an always-on trigger so the player can still find it with E while it is asleep.
public class VineBridge : LightReceiver
{
    [SerializeField] private Collider2D platformCollider; // The solid collider on the Platform child

    protected override void Awake()
    {
        if (platformCollider == null)
        {
            Debug.LogWarning("VineBridge needs its Platform collider assigned in the Inspector.", this);
        }
        base.Awake(); // Sets the starting (asleep) state, which turns the platform off
    }

    protected override void OnWake()
    {
        if (platformCollider != null) platformCollider.enabled = true;
    }

    protected override void OnSleep()
    {
        if (platformCollider != null) platformCollider.enabled = false;
    }
}