using System;
using System.Collections;
using UnityEngine;

namespace PassingLight
{
    /// <summary>
    /// A's glue on every checkpoint trigger in a level.
    /// B's PlayerRespawn already reads the "Checkpoint" tag on the same collider;
    /// this component only ADDS the UI-facing notification and the little
    /// "sprout lights up" feedback, so the player sees that the checkpoint took.
    /// Place next to the BoxCollider2D (trigger, tag Checkpoint).
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public sealed class CheckpointNotifier : MonoBehaviour
    {
        [Tooltip("Pretty name for the HUD, e.g. 'First glade'.")]
        [SerializeField] private string displayName = "Checkpoint";
        [Tooltip("Optional visual to pulse when activated (a sprout, a stone).")]
        [SerializeField] private Transform visual;
        [Tooltip("Optional light glow to show while this checkpoint is the active one.")]
        [SerializeField] private SpriteRenderer glow;
        [Tooltip("Optional one-shot spark burst, played once when first activated.")]
        [SerializeField] private ParticleSystem sparks;

        public string DisplayName => string.IsNullOrEmpty(displayName) ? "Checkpoint" : displayName;
        public static event Action<CheckpointNotifier> Activated;

        private bool lit;

        private void Awake()
        {
            SetGlow(false);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Player") || lit) return;
            lit = true;
            SetGlow(true);
            if (sparks != null) sparks.Play();
            StartCoroutine(PulseVisual());
            Activated?.Invoke(this);
        }

        /// <summary>Dimmed again on a full level restart, like everything else.</summary>
        public void ResetForRestart()
        {
            lit = false;
            SetGlow(false);
        }

        private void SetGlow(bool on)
        {
            if (glow != null) glow.enabled = on;
        }

        private IEnumerator PulseVisual()
        {
            if (visual == null) yield break;
            Vector3 baseScale = visual.localScale;
            float duration = 0.35f;
            float timer = 0f;
            while (timer < duration)
            {
                timer += Time.deltaTime;
                float t = Mathf.Clamp01(timer / duration);
                float wobble = Mathf.Sin(t * Mathf.PI * 2.5f) * (1f - t); // springy pop
                visual.localScale = baseScale * (1f + 0.25f * wobble);
                yield return null;
            }
            visual.localScale = baseScale;
        }
    }
}
