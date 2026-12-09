using System.Collections;
using UnityEngine;

namespace PassingLight
{
    /// <summary>
    /// A's decoration for the exit door flower: a breathing glow that
    /// brightens when the door opens (ExitFlower.Opened), plus three small
    /// sockets that fill with gold as seeds are collected — the "3 seeds"
    /// rule drawn on the door itself. Reads LevelProgress and ExitFlower
    /// public state only.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class DoorFlowerGlow : MonoBehaviour
    {
        public ExitFlower exitFlower;
        public SpriteRenderer[] sockets;   // Three small socket sprites, bottom to top
        public Color socketEmpty = new Color(0.12f, 0.2f, 0.19f, 0.75f);
        public Color socketFilled = new Color(1f, 0.83f, 0.42f, 1f);

        private SpriteRenderer sprite;
        private Color color;
        private float closedAlpha = 0.14f;
        private float openAlpha = 0.5f;
        private bool open;
        private float brighten;

        private void Awake()
        {
            sprite = GetComponent<SpriteRenderer>();
            color = sprite.color;
            if (exitFlower == null) exitFlower = GetComponentInParent<ExitFlower>();
            if (exitFlower != null) exitFlower.Opened += OnOpened;
        }

        private void Start()
        {
            LevelProgress progress = LevelProgress.Current;
            if (progress != null) progress.SeedCountChanged += OnSeedsChanged;
            RefreshSockets();
            ApplyBrightness();
        }

        private void OnDestroy()
        {
            if (exitFlower != null) exitFlower.Opened -= OnOpened;
            LevelProgress progress = LevelProgress.Current;
            if (progress != null) progress.SeedCountChanged -= OnSeedsChanged;
        }

        private void OnOpened(ExitFlower flower)
        {
            open = true;
            StopAllCoroutines();
            StartCoroutine(BrightenTo(openAlpha, 0.5f));
        }

        private void OnSeedsChanged(int current, int required)
        {
            RefreshSockets();
        }

        private void RefreshSockets()
        {
            LevelProgress progress = LevelProgress.Current;
            int count = progress != null ? progress.SeedCount : 0;
            if (sockets == null) return;
            for (int i = 0; i < sockets.Length; i++)
            {
                if (sockets[i] == null) continue;
                sockets[i].color = i < count ? socketFilled : socketEmpty;
            }
        }

        private void ApplyBrightness()
        {
            if (sprite != null)
            {
                sprite.color = new Color(color.r, color.g, color.b, open ? openAlpha : closedAlpha);
            }
        }

        private IEnumerator BrightenTo(float target, float duration)
        {
            float from = closedAlpha;
            float timer = 0f;
            while (timer < duration)
            {
                timer += Time.deltaTime;
                float t = Mathf.Clamp01(timer / duration);
                float eased = 1f - (1f - t) * (1f - t);
                if (sprite != null)
                {
                    sprite.color = new Color(color.r, color.g, color.b, Mathf.Lerp(from, target, eased));
                }
                yield return null;
            }
            ApplyBrightness();
        }

        private void Update()
        {
            // Breathing while closed, gentle shimmer while open.
            if (sprite == null) return;
            float pulse = 1f + Mathf.Sin(Time.time * (open ? 3.2f : 1.6f)) * (open ? 0.06f : 0.15f);
            float baseAlpha = open ? openAlpha : closedAlpha;
            sprite.color = new Color(color.r, color.g, color.b, baseAlpha * pulse);
        }
    }
}
