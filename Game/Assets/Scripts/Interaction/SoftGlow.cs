using UnityEngine;

// Soft round placeholder light, until the final art is in.
public static class SoftGlow
{
    public static SpriteRenderer Add(Transform parent, float size, Color color, int order)
    {
        GameObject go = new GameObject("Glow");
        go.transform.SetParent(parent, false);
        go.transform.localScale = Vector3.one * size;
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = LightOrb.GetSoftSprite();
        sr.color = color;
        sr.sortingOrder = order;
        return sr;
    }
}
