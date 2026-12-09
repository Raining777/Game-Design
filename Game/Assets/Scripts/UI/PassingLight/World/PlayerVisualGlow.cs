using UnityEngine;

namespace PassingLight
{
    /// <summary>
    /// A's provisional visual for the firefly spirit: a soft glowing dot that
    /// breathes (bright while the player carries the light, dim while the
    /// light is away), plus E's firefly character sprite + walk animation
    /// when the art is present (flipped by horizontal movement). Reads
    /// PlayerLight's public event and the player Rigidbody2D only.
    /// E's official animation rig (E02) replaces this whole object.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class PlayerVisualGlow : MonoBehaviour
    {
        public PlayerLight playerLight;
        public float litAlpha = 0.95f;
        public float dimAlpha = 0.35f;
        public float pulseSpeed = 2.6f;

        public SpriteRenderer characterSprite;
        public Animator characterAnimator;
        public Transform characterParent;

        private SpriteRenderer sprite;
        private Color color;
        private Rigidbody2D body;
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
            if (playerLight != null)
            {
                playerLight.LightCountChanged += OnLightChanged;
                body = playerLight.GetComponent<Rigidbody2D>();
            }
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

            if (characterParent != null && body != null)
            {
                float vx = body.velocity.x;
                if (Mathf.Abs(vx) > 0.08f)
                {
                    Vector3 s = characterParent.localScale;
                    float scaleX = Mathf.Abs(s.x) * Mathf.Sign(vx);
                    characterParent.localScale = new Vector3(scaleX, s.y, s.z);
                }
            }
            if (characterSprite != null)
            {
                Color cc = characterSprite.color;
                characterSprite.color = new Color(cc.r, cc.g, cc.b, Mathf.Lerp(cc.a, lit ? 1f : 0.72f, Time.deltaTime * 6f));
            }
        }
    }
}
