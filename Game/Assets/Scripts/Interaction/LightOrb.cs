using System;
using UnityEngine;

// The light flying between the player and an object.
// PlayerLight spawns one when the light is given, taken back, or returns on its own,
// and the object only wakes (or the player only gets the light back) when the orb arrives.
// Placeholder look: a soft glow with a faint halo and a thin fading trail, drifting like a firefly.
// E can replace it: turn off "Build Soft Look" and put the final sprite / particles on the prefab.
public class LightOrb : MonoBehaviour
{
    [Header("Flight path")]
    [SerializeField] private float arcHeight = 0.8f;   // How high the path curves (tiles)
    [SerializeField] private float driftAmount = 0.25f; // Sideways sway, like a firefly drifting (tiles)
    [SerializeField] private float driftWaves = 1.5f;   // How many sways along the way

    [Header("Look (placeholder)")]
    [Tooltip("Generate a soft glow, a halo and a gentle trail at runtime. Turn off when using E's art.")]
    [SerializeField] private bool buildSoftLook = true;
    [SerializeField] private Color glowColor = new Color(1f, 0.95f, 0.75f, 1f);  // Warm cream
    [SerializeField] private float haloSize = 2.8f;     // Halo size compared with the orb
    [SerializeField] private float haloAlpha = 0.25f;
    [SerializeField] private float trailTime = 0.45f;
    [SerializeField] private float trailAlpha = 0.45f;
    [SerializeField] private float pulseAmount = 0.1f;  // Slow "breathing" while flying
    [SerializeField] private float pulseSpeed = 6f;

    // Raised when the orb reaches its target (E can hook a sparkle or sound here)
    public event Action<LightOrb> Arrived;

    private static Sprite softSprite;
    private static Material spriteMaterial;

    private Func<Vector3> getStart;
    private Func<Vector3> getEnd;
    private Action onArrive;
    private float duration;
    private float timer;
    private Vector3 baseScale;

    private void Awake()
    {
        baseScale = transform.localScale;
        if (buildSoftLook) BuildSoftLook();
    }

    // start / end are read every frame, so the orb follows a moving player or a moving jellyfish
    public void Launch(Func<Vector3> start, Func<Vector3> end, float flightTime, Action arrive)
    {
        getStart = start;
        getEnd = end;
        duration = Mathf.Max(0.01f, flightTime);
        onArrive = arrive;
        timer = 0f;
        transform.position = start();

        TrailRenderer trail = GetComponent<TrailRenderer>();
        if (trail != null) trail.Clear(); // No streak from where the prefab was spawned
    }

    // Removes the orb without running the arrival (used when the level resets)
    public void Cancel()
    {
        onArrive = null;
        Destroy(gameObject);
    }

    // Update uses deltaTime, so the orb also stops while the game is paused
    private void Update()
    {
        if (getStart == null) return;

        timer += Time.deltaTime;
        float t = Mathf.Clamp01(timer / duration);
        float eased = Mathf.SmoothStep(0f, 1f, t);

        Vector3 a = getStart();
        Vector3 b = getEnd();
        Vector3 control = (a + b) * 0.5f + Vector3.up * arcHeight;
        Vector3 pos = Bezier(a, control, b, eased);

        // Gentle sideways drift, zero at both ends so it still lands exactly on the target
        Vector3 dir = b - a;
        if (dir.sqrMagnitude > 0.0001f)
        {
            Vector3 side = new Vector3(-dir.y, dir.x, 0f).normalized;
            pos += side * (Mathf.Sin(eased * Mathf.PI * driftWaves * 2f) * Mathf.Sin(eased * Mathf.PI) * driftAmount);
        }
        transform.position = pos;

        // Grows in softly at the start, breathes while flying
        float appear = Mathf.SmoothStep(0.4f, 1f, Mathf.Clamp01(t * 4f));
        transform.localScale = baseScale * appear * (1f + Mathf.Sin(Time.time * pulseSpeed) * pulseAmount);

        if (t >= 1f)
        {
            Action arrive = onArrive;
            onArrive = null;
            getStart = null;
            arrive?.Invoke();
            Arrived?.Invoke(this);
            Destroy(gameObject);
        }
    }

    private static Vector3 Bezier(Vector3 a, Vector3 control, Vector3 b, float t)
    {
        float u = 1f - t;
        return u * u * a + 2f * u * t * control + t * t * b;
    }

    // ---------- Placeholder look ----------

    private void BuildSoftLook()
    {
        Sprite soft = GetSoftSprite();

        SpriteRenderer core = GetComponent<SpriteRenderer>();
        if (core != null)
        {
            core.sprite = soft;
            core.color = glowColor;
        }

        // Faint halo around the core
        GameObject halo = new GameObject("Halo");
        halo.transform.SetParent(transform, false);
        halo.transform.localScale = Vector3.one * haloSize;
        SpriteRenderer haloRenderer = halo.AddComponent<SpriteRenderer>();
        haloRenderer.sprite = soft;
        haloRenderer.color = new Color(glowColor.r, glowColor.g, glowColor.b, haloAlpha);
        if (core != null)
        {
            haloRenderer.sortingLayerID = core.sortingLayerID;
            haloRenderer.sortingOrder = core.sortingOrder - 1;
        }

        // Thin trail that tapers to nothing and fades out
        TrailRenderer trail = GetComponent<TrailRenderer>();
        if (trail != null)
        {
            trail.time = trailTime;
            trail.widthMultiplier = transform.localScale.x * 0.6f;
            trail.widthCurve = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 0f));
            trail.numCapVertices = 4;
            trail.minVertexDistance = 0.05f;
            if (trail.sharedMaterial == null) trail.sharedMaterial = GetSpriteMaterial();

            Gradient g = new Gradient();
            g.SetKeys(
                new[] { new GradientColorKey(glowColor, 0f), new GradientColorKey(glowColor, 1f) },
                new[] { new GradientAlphaKey(trailAlpha, 0f), new GradientAlphaKey(0f, 1f) });
            trail.colorGradient = g;
        }
    }

    // White dot that fades smoothly to nothing at the edge (no hard outline)
    private static Sprite GetSoftSprite()
    {
        if (softSprite != null) return softSprite;

        const int size = 64;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;

        float half = (size - 1) / 2f;
        Color[] pixels = new Color[size * size];
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float r = Vector2.Distance(new Vector2(x, y), new Vector2(half, half)) / half;
                float a = Mathf.Clamp01(1f - r);
                pixels[y * size + x] = new Color(1f, 1f, 1f, a * a * (3f - 2f * a)); // Smooth falloff
            }
        }
        tex.SetPixels(pixels);
        tex.Apply();

        softSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
        softSprite.name = "LightOrbSoftGlow";
        return softSprite;
    }

    private static Material GetSpriteMaterial()
    {
        if (spriteMaterial == null) spriteMaterial = new Material(Shader.Find("Sprites/Default"));
        return spriteMaterial;
    }
}
