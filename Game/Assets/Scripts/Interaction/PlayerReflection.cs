using UnityEngine;

// The player's reflection in the water (Level 4). It has wings: a hint of Level 5. Goes on the player.
public class PlayerReflection : MonoBehaviour
{
    [Range(0f, 1f)] [SerializeField] private float alpha = 0.45f;

    private SpriteRenderer source;
    private Collider2D body;
    private SpriteRenderer copy;

    private void Awake()
    {
        source = GetComponentInChildren<SpriteRenderer>();
        body = GetComponent<Collider2D>();

        copy = new GameObject("Player Reflection").AddComponent<SpriteRenderer>();
        copy.sortingOrder = -1;
        copy.flipY = true;
        Color wing = new Color(1f, 0.9f, 0.5f, 0.7f);
        for (int side = -1; side <= 1; side += 2)
        {
            Transform t = SoftGlow.Add(copy.transform, 1f, wing, -1).transform;
            t.localPosition = new Vector3(side * 0.75f, -0.1f, 0f);
            t.localRotation = Quaternion.Euler(0f, 0f, side * 25f);
            t.localScale = new Vector3(1.3f, 0.6f, 1f);
        }
    }

    private void LateUpdate()
    {
        Bounds b = body.bounds;
        WaterSurface pool = WaterSurface.Under(new Vector2(b.center.x, b.min.y), 12f);
        copy.gameObject.SetActive(pool != null);
        if (pool == null) return;

        copy.sprite = source.sprite;
        Color c = source.color;
        c.a = alpha;
        copy.color = c;
        Vector3 p = source.transform.position;
        copy.transform.position = new Vector3(p.x, 2f * pool.Height - p.y, 0f);
        copy.transform.localScale = source.transform.lossyScale;
    }

    private void OnDestroy()
    {
        if (copy != null) Destroy(copy.gameObject);
    }
}
