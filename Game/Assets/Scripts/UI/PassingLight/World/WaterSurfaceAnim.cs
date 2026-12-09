using UnityEngine;

namespace PassingLight
{
    /// <summary>
    /// A's decoration-only stream surface for the valley pits.
    /// Gently bobs and shimmers. No collider: the fall zone underneath is what
    /// returns the player to the checkpoint.
    /// </summary>
    public sealed class WaterSurfaceAnim : MonoBehaviour
    {
        [SerializeField] private float bobAmount = 0.08f;
        [SerializeField] private float bobSpeed = 1.4f;
        [SerializeField] private float shimmerAmount = 0.05f;
        [SerializeField] private float shimmerSpeed = 2.1f;

        private SpriteRenderer sprite;
        private Vector3 startPosition;
        private float baseAlpha;
        private float timeOffset;

        private void Awake()
        {
            sprite = GetComponent<SpriteRenderer>();
            startPosition = transform.localPosition;
            baseAlpha = sprite != null ? sprite.color.a : 1f;
            timeOffset = Random.value * 10f;
        }

        private void Update()
        {
            float t = Time.time + timeOffset;
            transform.localPosition = startPosition + Vector3.up * (Mathf.Sin(t * bobSpeed) * bobAmount);
            if (sprite != null)
            {
                Color c = sprite.color;
                c.a = Mathf.Clamp01(baseAlpha + Mathf.Sin(t * shimmerSpeed) * shimmerAmount);
                sprite.color = c;
            }
        }
    }
}
