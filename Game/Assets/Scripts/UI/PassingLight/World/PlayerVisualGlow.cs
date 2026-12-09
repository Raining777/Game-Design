using UnityEngine;

namespace PassingLight
{
    /// <summary>
    /// A's placeholder visual for the firefly spirit (B's player prefab has no
    /// sprite yet). A soft glowing dot that breathes; bright while the player
    /// carries the light, dim while the light is away. Reads PlayerLight's
    /// public event only. E's character art replaces this whole object.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class PlayerVisualGlow : MonoBehaviour
    {
        public PlayerLight playerLight;
        public float litAlpha = 0.95f;
        public float dimAlpha = 0.35f;
        public float pulseSpeed = 2.6f;

        private SpriteRenderer sprite;
        private Color color;
        private float timeOffset;

        private void Awake()
        {
            sprite = GetComponent<SpriteRenderer>();
            color = sprite.color;
            timeOffset = Random.value * 10f;
            if (playerLight == null)
            {
                GameObject player = GameObject.FindGameObjectWithTag("Player");
                if (player != null) playerLight = player.GetComponent<PlayerLight>();
            }
            if (playerLight != null) playerLight.LightCountChanged += OnLightChanged;
        }

        private void OnDestroy()
        {
            if (playerLight != null) playerLight.LightCountChanged -= OnLightChanged;
        }

        private void OnLightChanged(int current, int max) { }

        private void Update()
        {
            if (sprite == null) return;
            bool lit = playerLight == null || playerLight.LightCount > 0;
            float target = lit ? litAlpha : dimAlpha;
            float pulse = 1f + Mathf.Sin((Time.time + timeOffset) * pulseSpeed) * 0.12f;
            sprite.color = new Color(color.r, color.g, color.b, target * pulse);
        }
    }
}
