using UnityEngine;

namespace PassingLight
{
    // One hit event drives both player recovery and the screen transition.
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
