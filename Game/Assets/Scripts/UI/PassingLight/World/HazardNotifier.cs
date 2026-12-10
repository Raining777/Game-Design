using UnityEngine;

namespace PassingLight
{
    /// <summary>
    /// A's glue on every fall zone / pit hazard trigger.
    /// B's PlayerRespawn already handles the same collider through the "Hazard"
    /// tag and returns the player to the checkpoint. This component only raises
    /// the team's HazardEvents.PlayerHit so A's UI can show the gentle
    /// fade-to-black recovery presentation ("the light drifts back").
    /// Calling HitPlayer again is harmless: Respawn() is idempotent.
    /// Place next to the BoxCollider2D (trigger, tag Hazard).
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public sealed class HazardNotifier : MonoBehaviour
    {
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;
            HazardEvents.HitPlayer(gameObject);
        }
    }
}
