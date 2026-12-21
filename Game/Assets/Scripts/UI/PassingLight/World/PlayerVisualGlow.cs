using UnityEngine;

namespace PassingLight
{
    // The controller mirrors the entire player. Mirroring the child as well
    // cancels the left-facing pose. This layer owns brightness only.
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
        }

        private void Update()
        {
            if (sprite == null) return;
            bool lit = playerLight == null || playerLight.LightCount > 0;
            float target = lit ? litAlpha : dimAlpha;
            float pulse = 1f + Mathf.Sin((Time.time + timeOffset) * pulseSpeed) * 0.12f;
            sprite.color = new Color(color.r, color.g, color.b, target * pulse);

            if (characterSprite != null)
            {
                Color cc = characterSprite.color;
                characterSprite.color = new Color(cc.r, cc.g, cc.b, Mathf.Lerp(cc.a, lit ? 1f : 0.72f, Time.deltaTime * 6f));
            }
        }
    }
}
