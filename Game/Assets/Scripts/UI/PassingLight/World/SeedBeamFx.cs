using UnityEngine;

namespace PassingLight
{
    /// <summary>
    /// A's decoration-only light pillar above a seed: makes the three seeds
    /// read as beacons. Placed on a child of the seed instance by the
    /// Level01Builder. Hides while the seed is collected and reappears on a
    /// full restart (Seed.ResetSeed re-enables the seed's collider), matching
    /// the gameplay rules.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class SeedBeamFx : MonoBehaviour
    {
        public Seed seed;
        public float beamAlpha = 0.18f;

        private SpriteRenderer sprite;
        private Color color;
        private float timeOffset;

        private void Awake()
        {
            sprite = GetComponent<SpriteRenderer>();
            color = sprite.color;
            timeOffset = Random.value * 10f;
            if (seed == null) seed = GetComponentInParent<Seed>();
        }

        private void Update()
        {
            if (sprite == null) return;

            // Collected seeds disable their collider; ResetSeed re-enables it.
            // Polling keeps the beam in sync without any gameplay changes.
            Collider2D seedCollider = seed != null ? seed.GetComponent<Collider2D>() : null;
            bool collected = seedCollider == null || !seedCollider.enabled;
            if (collected)
            {
                if (sprite.enabled) sprite.enabled = false;
                return;
            }
            sprite.enabled = true;

            float pulse = 1f + Mathf.Sin((Time.time + timeOffset) * 2.2f) * 0.12f;
            sprite.color = new Color(color.r, color.g, color.b, beamAlpha * pulse);
        }
    }
}
