using UnityEngine;

// Puts the light on the water (Level 4). One in the scene.
// It waits under the player's feet while she stands on a plank above a pool, so the normal E key
// gives it the light. Once lit, E takes the light back from anywhere in the circle, even in the air.
public class WaterLight : LightReceiver
{
    public enum Shrinking { ByPool, Never, Always }

    [Header("Circle")]
    [SerializeField] private float radius = 7f;
    [Tooltip("The light can still be taken back this far outside the circle.")]
    [SerializeField] private float extraReach = 1f;
    [SerializeField] private float openTime = 0.15f;

    [Header("Shrinking")]
    [SerializeField] private Shrinking shrinking = Shrinking.ByPool;
    [SerializeField] private float smallestRadius = 2.5f;
    [Tooltip("Used when Shrinking is set to Always.")]
    [SerializeField] private float testShrinkTime = 5f;

    [Header("Thread of light to the player")]
    [Range(0f, 1f)] [SerializeField] private float threadStrength = 0.5f; // 0 = off
    [SerializeField] private float threadWidth = 0.07f;
    [SerializeField] private Color threadColor = new Color(1f, 0.85f, 0.45f, 1f);

    public Shrinking Mode { get { return shrinking; } set { shrinking = value; } }

    private const float HandleDrop = 1.3f; // Below the player, so any other object in range is chosen first
    private const float MaxDrop = 1f;      // Height of a plank above the water

    private PlayerLight playerLight;
    private PlayerController controller;
    private Collider2D playerCollider;
    private CircleCollider2D handle;
    private WaterSurface pool;
    private float litFor;

    private LineRenderer thread;
    private float threadAlpha;
    private Transform mask;
    private SpriteRenderer area;

    protected override void Awake()
    {
        // The small glow where the light rests; LightReceiver finds it and the light orb flies to it
        SoftGlow.Add(transform, 1.4f, Color.clear, 5);
        base.Awake();

        GameObject handleObject = new GameObject("Handle");
        handleObject.transform.SetParent(transform, false);
        handle = handleObject.AddComponent<CircleCollider2D>();
        handle.isTrigger = true;
        handle.radius = 0.1f;
        handle.enabled = false;

        MakeThread();
        Sprite disc = MakeDisc();
        GameObject maskObject = new GameObject("Circle Mask");
        maskObject.transform.SetParent(transform, false);
        maskObject.AddComponent<SpriteMask>().sprite = disc;
        mask = maskObject.transform;

        GameObject areaObject = new GameObject("Circle Area");
        areaObject.transform.SetParent(transform, false);
        area = areaObject.AddComponent<SpriteRenderer>();
        area.sprite = disc;
        area.color = new Color(1f, 0.93f, 0.65f, 0.22f);
        area.sortingOrder = -3;
    }

    private void Start()
    {
        GameObject p = GameObject.FindWithTag("Player");
        if (p == null) return;
        playerLight = p.GetComponent<PlayerLight>();
        controller = p.GetComponent<PlayerController>();
        playerCollider = p.GetComponent<Collider2D>();
    }

    protected override void Update()
    {
        base.Update();
        if (playerCollider == null) return;

        Bounds body = playerCollider.bounds;
        if (IsAwake)
        {
            litFor += Time.deltaTime;
            LightCircle.Centre = transform.position;
            LightCircle.Radius = RadiusNow();
            // Full size on purpose: a shrunken circle must never leave the light out of reach
            handle.enabled = Vector2.Distance(body.center, transform.position) <= radius + extraReach;
        }
        else if (!playerLight.IsLightTravelling)
        {
            pool = controller.HasSupport() ? WaterSurface.Under(new Vector2(body.center.x, body.min.y), MaxDrop) : null;
            handle.enabled = pool != null;
            if (pool != null) transform.position = new Vector3(body.center.x, pool.Height, 0f);
        }
        handle.transform.position = body.center + Vector3.down * HandleDrop;
    }

    private float RadiusNow()
    {
        if (litFor < openTime) return radius * (litFor / openTime);
        float time = shrinking == Shrinking.Always ? testShrinkTime
                   : shrinking == Shrinking.ByPool && pool != null ? pool.ShrinkTime : 0f;
        if (time <= 0f) return radius;
        return Mathf.Lerp(radius, smallestRadius, (litFor - openTime) / time);
    }

    protected override void OnWake() { litFor = 0f; }
    protected override void OnSleep() { LightCircle.Clear(); }
    protected override void OnReset() { LightCircle.Clear(); }

    private void LateUpdate()
    {
        ShowThread();
        bool on = LightCircle.Radius > 0f;
        mask.gameObject.SetActive(on);
        area.enabled = on;
        if (!on) return;
        Vector3 size = Vector3.one * (LightCircle.Radius * 2f);
        mask.position = area.transform.position = LightCircle.Centre;
        mask.localScale = area.transform.localScale = size;
    }

    // ---------- Thread of light between the light and the player ----------
    // Shows that the light is still hers, and only while E can take it back.

    private const int ThreadPoints = 16;

    private void MakeThread()
    {
        GameObject go = new GameObject("Thread");
        go.transform.SetParent(transform, false);
        thread = go.AddComponent<LineRenderer>();
        thread.sharedMaterial = new Material(Shader.Find("Sprites/Default"));
        thread.positionCount = ThreadPoints;
        thread.widthMultiplier = threadWidth;
        thread.useWorldSpace = true;
        thread.sortingOrder = 4;
        thread.enabled = false;
    }

    private void ShowThread()
    {
        bool canTake = IsAwake && handle.enabled && playerCollider != null;
        threadAlpha = Mathf.MoveTowards(threadAlpha, canTake ? 1f : 0f, Time.deltaTime / 0.25f);
        if (!IsAwake) threadAlpha = 0f; // Taken back: gone at once
        thread.enabled = threadAlpha > 0f && threadStrength > 0f;
        if (!thread.enabled) return;

        Vector2 from = LightPoint;
        Vector2 to = playerCollider.bounds.center;
        Vector2 along = to - from;
        Vector2 side = new Vector2(-along.y, along.x).normalized;
        for (int i = 0; i < ThreadPoints; i++)
        {
            float t = i / (ThreadPoints - 1f);
            float wave = Mathf.Sin(t * 7f - Time.time * 3f) * Mathf.Sin(t * Mathf.PI) * 0.15f; // Still at both ends
            thread.SetPosition(i, from + along * t + side * wave);
        }
        Color c = threadColor;
        c.a = threadStrength * threadAlpha * (0.8f + 0.2f * Mathf.Sin(Time.time * 4f));
        thread.startColor = thread.endColor = c;
    }

    // White disc, one tile wide
    private static Sprite MakeDisc()
    {
        const int size = 256;
        Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        texture.wrapMode = TextureWrapMode.Clamp;
        Color32[] pixels = new Color32[size * size];
        float half = (size - 1) / 2f;
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), new Vector2(half, half));
                pixels[y * size + x] = new Color32(255, 255, 255, (byte)(255f * Mathf.Clamp01(half - d + 0.5f)));
            }
        texture.SetPixels32(pixels);
        texture.Apply(false);
        return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }
}
