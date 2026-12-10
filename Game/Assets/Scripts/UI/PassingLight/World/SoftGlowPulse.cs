using UnityEngine;

namespace PassingLight
{
    /// <summary>
    /// A's decoration-only breathing glow.
    /// Optional receiver: the glow is bright gold while that object is awake
    /// and dims to a faint sleep colour when it sleeps, so "awake" reads at a
    /// glance even with placeholder art. Without a receiver it just breathes.
    /// Replaces the renderer's material with an additive one at runtime.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class SoftGlowPulse : MonoBehaviour
    {
        public LightReceiver receiver;
        public bool followReceiver = true;
        public Color awakeColor = new Color(1f, 0.83f, 0.42f, 1f);
        public Color sleepColor = new Color(0.55f, 0.58f, 0.57f, 1f);
        public float awakeAlpha = 0.35f;
        public float sleepAlpha = 0.07f;
        public float pulseAmount = 0.15f;
        public float pulseSpeed = 2.2f;

        private SpriteRenderer sprite;
        private Color color;
        private float timeOffset;

        private void Awake()
        {
            sprite = GetComponent<SpriteRenderer>();
            color = sprite.color;

            // Additive blending makes it read as light, not paint.
            if (sprite.sharedMaterial == null || sprite.sharedMaterial.name == "Sprites-Default")
            {
                sprite.sharedMaterial = new Material(Shader.Find("Legacy Shaders/Particles/Additive"));
            }

            timeOffset = Random.value * 10f;
            if (receiver != null)
            {
                receiver.Woke += OnStateChanged;
                receiver.Slept += OnStateChanged;
            }
            ApplyState();
        }

        private void OnDestroy()
        {
            if (receiver != null)
            {
                receiver.Woke -= OnStateChanged;
                receiver.Slept -= OnStateChanged;
            }
        }

        private void OnStateChanged(LightReceiver r) => ApplyState();

        // ResetToSleep (checkpoint restore) raises no event, so the state is
        // also read every frame in Update.
        private void ApplyState()
        {
            if (followReceiver && receiver != null && !receiver.IsAwake)
            {
                sprite.enabled = sleepAlpha > 0.001f;
                color = sleepColor;
            }
            else
            {
                sprite.enabled = true;
                color = awakeColor;
            }
        }

        private void Update()
        {
            if (sprite == null) return;

            bool awake = !followReceiver || receiver == null || receiver.IsAwake;
            if (!awake && sleepAlpha <= 0.001f)
            {
                sprite.enabled = false;
                return;
            }
            sprite.enabled = true;

            // Re-read state every frame so checkpoint restores (which raise no
            // events) dim the glow correctly.
            ApplyState();

            float targetAlpha = awake ? awakeAlpha : sleepAlpha;
            float pulse = 1f + Mathf.Sin((Time.time + timeOffset) * pulseSpeed) * pulseAmount;
            sprite.color = new Color(color.r, color.g, color.b, targetAlpha * pulse);
        }
    }
}
