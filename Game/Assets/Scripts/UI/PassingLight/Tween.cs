using System;
using System.Collections;
using UnityEngine;

namespace PassingLight
{
    /// <summary>
    /// A's tiny unscaled-time tween helper. All UI animations run through this
    /// so they stay responsive while Time.timeScale is zero (pause, confirm,
    /// complete screens). Run the returned coroutines on a MonoBehaviour.
    /// </summary>
    public static class Tween
    {
        public static IEnumerator Fade(CanvasGroup group, float to, float duration, float delay = 0f, Action done = null)
        {
            if (delay > 0f) yield return new WaitForSecondsRealtime(delay);
            if (group == null) { done?.Invoke(); yield break; }
            float from = group.alpha;
            yield return Drive(duration, t => group.alpha = Mathf.Lerp(from, to, EaseOut(t)));
            done?.Invoke();
        }

        public static IEnumerator Scale(RectTransform rect, float to, float duration, float delay = 0f, float from = -1f, Action done = null)
        {
            if (delay > 0f) yield return new WaitForSecondsRealtime(delay);
            if (rect == null) { done?.Invoke(); yield break; }
            float start = from > 0f ? from : rect.localScale.x;
            yield return Drive(duration, t =>
            {
                float s = Mathf.Lerp(start, to, EaseBackOut(t));
                rect.localScale = new Vector3(s, s, 1f);
            });
            done?.Invoke();
        }

        public static IEnumerator MoveY(RectTransform rect, float to, float duration, float delay = 0f, Action done = null)
        {
            if (delay > 0f) yield return new WaitForSecondsRealtime(delay);
            if (rect == null) { done?.Invoke(); yield break; }
            float from = rect.anchoredPosition.y;
            yield return Drive(duration, t =>
            {
                Vector2 p = rect.anchoredPosition;
                p.y = Mathf.Lerp(from, to, EaseOut(t));
                rect.anchoredPosition = p;
            });
            done?.Invoke();
        }

        public static IEnumerator FadeColor(GraphicTarget target, Color to, float duration, Action done = null)
        {
            if (target == null) { done?.Invoke(); yield break; }
            Color from = target.Color;
            yield return Drive(duration, t => target.Color = Color.Lerp(from, to, EaseOut(t)));
            done?.Invoke();
        }

        public static IEnumerator Drive(float duration, Action<float> step)
        {
            float timer = 0f;
            while (timer < duration)
            {
                timer += Time.unscaledDeltaTime;
                step(Mathf.Clamp01(timer / duration));
                yield return null;
            }
            step(1f);
        }

        static float EaseOut(float t) => 1f - (1f - t) * (1f - t);
        static float EaseBackOut(float t)
        {
            const float c1 = 1.70158f;
            const float c3 = c1 + 1f;
            t -= 1f;
            return 1f + c3 * t * t * t + c1 * t * t;
        }
    }

    /// <summary>Small adapter so a Text or Image color can be tweened uniformly.</summary>
    public class GraphicTarget
    {
        readonly UnityEngine.UI.Text text;
        readonly UnityEngine.UI.Image image;

        public GraphicTarget(UnityEngine.UI.Text t) { text = t; }
        public GraphicTarget(UnityEngine.UI.Image i) { image = i; }

        public Color Color
        {
            get => text != null ? text.color : image.color;
            set { if (text != null) text.color = value; else if (image != null) image.color = value; }
        }
    }
}
