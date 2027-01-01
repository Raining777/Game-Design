using UnityEngine;

// Fireflies that thorns knocked out of the tail (Level 5). They wait here; fly past to take them back.
public class LooseFireflies : MonoBehaviour
{
    private const float PickUpRadius = 1.8f;
    private const float Wait = 1f; // Not picked up again in the same moment

    private float tiles;
    private float age;
    private FireflyTail tail;
    private Transform[] dots;

    public static void Drop(Vector2 position, float tiles, Color color)
    {
        LooseFireflies loose = new GameObject("Loose Fireflies").AddComponent<LooseFireflies>();
        loose.transform.position = position;
        loose.tiles = tiles;
        loose.dots = new Transform[Mathf.Max(3, Mathf.RoundToInt(tiles * 2f))];
        for (int i = 0; i < loose.dots.Length; i++)
            loose.dots[i] = SoftGlow.Add(loose.transform, 0.45f, color, 9).transform;
    }

    private void Start() { tail = FindObjectOfType<FireflyTail>(); }

    private void Update()
    {
        age += Time.deltaTime;
        float spread = Mathf.SmoothStep(0f, 1.1f, age / 0.5f);
        for (int i = 0; i < dots.Length; i++)
        {
            float a = i * 2.4f + Time.time * (0.6f + 0.1f * i);
            dots[i].localPosition = new Vector3(Mathf.Cos(a), Mathf.Sin(a * 1.3f), 0f) * (spread * (0.5f + 0.5f * i / dots.Length));
        }

        if (tail == null || age < Wait) return;
        if (Vector2.Distance(tail.transform.position, transform.position) > PickUpRadius) return;
        tail.Grow(tiles);
        Destroy(gameObject);
    }
}
