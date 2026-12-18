using UnityEngine;

namespace PassingLight
{
    /// <summary>
    /// A's decoration-only breathing glow.
    /// Optional receiver: the glow is bright gold while that object is awake
    /// and dims to a faint sleep colour when it sleeps, so "awake" reads at a
    /// glance even with placeholder art. Without a receiver it just breathes.
    /// Uses the shared feathered orb sprite, including on moving receivers.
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

            if (sprite.sprite && sprite.sprite.name == "SoftCircle")
                sprite.sprite = LightOrb.GetSoftSprite();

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

        private void LateUpdate()
        {
            if (followReceiver && receiver)
                transform.position = WorldFeedback.Anchor(receiver) + Vector3.forward * .1f;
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
            sprite.color = new Color(color.r, color.g, color.b, Mathf.Min(.32f, targetAlpha * pulse));
        }
    }
}
