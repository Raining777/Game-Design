using UnityEngine;

// Thin drifting fog over the whole level (Level 4). Only for the mood: it never hides the path.
// One in the scene, anywhere; it follows the camera. It lifts when the broken root is healed.
public class SwampFog : MonoBehaviour
{
    [Range(0f, 1f)] [SerializeField] private float strength = 0.3f;
    [SerializeField] private Color color = new Color(0.86f, 0.91f, 0.89f);
    [SerializeField] private int patches = 14;
    [SerializeField] private float patchSize = 11f;
    [SerializeField] private float driftSpeed = 0.5f; // Tiles per second
    [SerializeField] private float liftTime = 3.5f;

    private SpriteRenderer[] looks;
    private Vector2[] places;
    private float[] speeds;
    private float left = 1f; // How much fog is left
    private Camera cam;

    private void Start()
    {
        looks = new SpriteRenderer[patches];
        places = new Vector2[patches];
        speeds = new float[patches];
        for (int i = 0; i < patches; i++)
        {
            looks[i] = SoftGlow.Add(transform, patchSize, color, 30); // In front of everything
            looks[i].transform.localScale = new Vector3(patchSize * Random.Range(0.9f, 1.4f), patchSize * Random.Range(0.35f, 0.6f), 1f);
            places[i] = new Vector2(Random.Range(0f, 1000f), Random.Range(0f, 1000f));
            speeds[i] = driftSpeed * Random.Range(0.5f, 1.5f);
        }
    }

    private void LateUpdate()
    {
        if (cam == null) cam = Camera.main;
        if (cam == null) return;

        // Lifts slowly, but is back at once after a checkpoint
        left = LightCircle.Restored ? Mathf.MoveTowards(left, 0f, Time.deltaTime / Mathf.Max(0.01f, liftTime)) : 1f;

        // Patches wrap around just outside the screen, so a few are enough for any level
        float height = cam.orthographicSize * 2f + patchSize;
        float width = cam.orthographicSize * 2f * cam.aspect + patchSize * 1.5f;
        Vector2 corner = (Vector2)cam.transform.position - new Vector2(width, height) / 2f;

        for (int i = 0; i < looks.Length; i++)
        {
            float x = corner.x + Mathf.Repeat(places[i].x + Time.time * speeds[i] - corner.x, width);
            float y = corner.y + Mathf.Repeat(places[i].y - corner.y, height) + (1f - left) * 3f; // Rises as it fades
            looks[i].transform.position = new Vector3(x, y, 0f);
            Color c = color;
            c.a = strength * left;
            looks[i].color = c;
            looks[i].enabled = c.a > 0.001f;
        }
    }
}
