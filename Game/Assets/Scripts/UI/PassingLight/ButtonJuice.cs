using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PassingLight
{
    /// <summary>
    /// Small button polish: hover/select grows the button slightly and turns
    /// its outline gold, so mouse and keyboard focus read identically.
    /// Kept in its own file so its MonoScript reference serializes reliably.
    /// </summary>
    public sealed class ButtonJuice : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler
    {
        Outline outline;
        RectTransform rect;

        public void Wire(Button button)
        {
            rect = GetComponent<RectTransform>();
            outline = GetComponent<Outline>();
            if (outline == null) outline = gameObject.AddComponent<Outline>();
            outline.effectColor = new Color(0.85f, 0.68f, 0.3f, 0f);
            outline.effectDistance = new Vector2(2, -2);
        }

        void Highlight(bool on)
        {
            if (outline != null)
            {
                Color c = outline.effectColor;
                c.a = on ? 0.95f : 0f;
                outline.effectColor = c;
            }
            if (rect != null)
            {
                StopAllCoroutines();
                StartCoroutine(Tween.Scale(rect, on ? 1.04f : 1f, 0.12f));
            }
        }

        public void OnPointerEnter(PointerEventData e) => Highlight(true);
        public void OnPointerExit(PointerEventData e) => Highlight(false);
        public void OnSelect(BaseEventData e) => Highlight(true);
        public void OnDeselect(BaseEventData e) => Highlight(false);
    }
}
