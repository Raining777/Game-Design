using UnityEngine;

/// <summary>
/// Electric eel. Swims back and forth and discharges every few seconds.
/// Touching the body always stuns hardest. During a discharge, the inner ring
/// gives a medium stun and the outer ring a light one. Outside the rings is safe.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class Eel : MonoBehaviour
{
    private enum State { Swimming, Warning, Discharging }

    [SerializeField] private Sprite painting;
    [SerializeField] private Shader paintingShader;
    private Material paintedMaterial;

    [Header("Swimming")]
    [SerializeField] private Vector2 swimDirection = Vector2.right;
    [SerializeField] private float travelDistance = 5f;
    [SerializeField] private float speed = 2.5f;
    [Tooltip("If on, the eel keeps moving while warning and discharging (harder to dodge).")]
    [SerializeField] private bool keepSwimmingWhileCharging = false;

    [Header("Discharge timing")]
    [Tooltip("Seconds of swimming between two discharges.")]
    [SerializeField] private float timeBetweenDischarges = 3f;
    [SerializeField] private float warningTime = 0.8f;
    [SerializeField] private float dischargeTime = 1f;
    [Tooltip("Extra delay before the first discharge, so several eels are not in sync.")]
    [SerializeField] private float startDelay = 0f;

    [Header("Ranges (measured from the eel's centre)")]
    [SerializeField] private float innerRadius = 1.5f;
    [SerializeField] private float outerRadius = 3f;
    [Tooltip("How close counts as touching the body.")]
    [SerializeField] private float contactMargin = 0.05f;

    [Header("Stun per level (duration in seconds, strength 0..1)")]
    [SerializeField] private float contactStun = 1.5f;
    [SerializeField] private float contactStrength = 1f;
    [SerializeField] private float innerStun = 1f;
    [SerializeField] private float innerStrength = 0.7f;
    [SerializeField] private float outerStun = 0.4f;
    [SerializeField] private float outerStrength = 0.3f;
    [Tooltip("Extra safe time after a stun ends, so the player can get away.")]
    [SerializeField] private float safeTime = 1.5f;

    [Header("Parts")]
    [SerializeField] private Collider2D bodyCollider;
    [SerializeField] private SpriteRenderer innerVisual;
    [SerializeField] private SpriteRenderer outerVisual;

    [Header("Look")]
    [Tooltip("Replace the ring sprites with a generated soft glow. Turn off when using real art.")]
    [SerializeField] private bool useSoftGlow = true;
    [Tooltip("Show a very faint field while just swimming.")]
    [SerializeField] private bool showFieldWhenIdle = false;
    [SerializeField] private Color idleFieldColor = new Color(1f, 0.95f, 0.5f, 0.05f);
    [SerializeField] private Color warningColor = new Color(1f, 0.95f, 0.5f, 0.25f);
    [SerializeField] private Color innerShockColor = new Color(1f, 0.95f, 0.45f, 0.55f);
    [SerializeField] private Color outerShockColor = new Color(1f, 0.95f, 0.5f, 0.3f);
    [Tooltip("How fast the warning glow breathes.")]
    [SerializeField] private float warningPulseSpeed = 12f;
    [Tooltip("How fast the discharge glow flickers.")]
    [SerializeField] private float flickerRate = 15f;

    private static Sprite softCircle;

    private Rigidbody2D rb;
    private Collider2D playerCollider;
    private Vector2 startPoint;
    private Vector2 endPoint;
    private bool goingToEnd = true;
    private State state = State.Swimming;
    private float stateTimer;
    private float hurtCooldown;

    public bool IsDischarging => state == State.Discharging;

    private void Awake()
    {
        if (painting && paintingShader && bodyCollider)
        {
            bodyCollider.GetComponent<SpriteRenderer>().enabled = false;
            var fish = new GameObject("Painted Eel").AddComponent<SpriteRenderer>();
            fish.transform.SetParent(transform, false);
            fish.transform.rotation = Quaternion.identity;
            fish.transform.position = bodyCollider.bounds.center;
            fish.sprite = painting;
            paintedMaterial = new Material(paintingShader);
            fish.sharedMaterial = paintedMaterial;
        }
        rb = GetComponent<Rigidbody2D>();
        rb.isKinematic = true;
        startPoint = rb.position;
        endPoint = startPoint + swimDirection.normalized * travelDistance;
        stateTimer = timeBetweenDischarges + startDelay;

        if (useSoftGlow)
        {
            Sprite glow = GetSoftCircle();
            if (innerVisual != null) innerVisual.sprite = glow;
            if (outerVisual != null) outerVisual.sprite = glow;
        }

        ApplyFieldSizes();
        UpdateVisuals();
    }

    private void Start()
    {
        GameObject player = GameObject.FindWithTag("Player");
        if (player != null) playerCollider = player.GetComponent<Collider2D>();
        if (playerCollider == null) Debug.LogWarning("Eel: no object tagged 'Player' with a Collider2D.");
    }

    private void Update()
    {
        UpdateVisuals();
    }

    private void OnDestroy()
    {
        if (paintedMaterial) Destroy(paintedMaterial);
    }

    private void FixedUpdate()
    {
        float dt = Time.fixedDeltaTime;
        stateTimer -= dt;
        if (hurtCooldown > 0f) hurtCooldown -= dt;

        if (state == State.Swimming || keepSwimmingWhileCharging) Swim(dt);

        switch (state)
        {
            case State.Swimming:
                if (stateTimer <= 0f) EnterState(State.Warning, warningTime);
                break;
            case State.Warning:
                if (stateTimer <= 0f) EnterState(State.Discharging, dischargeTime);
                break;
            case State.Discharging:
                if (stateTimer <= 0f) EnterState(State.Swimming, timeBetweenDischarges);
                break;
        }

        CheckPlayer();
    }

    private void EnterState(State next, float duration)
    {
        state = next;
        stateTimer = duration;
    }

    private void Swim(float dt)
    {
        Vector2 target = goingToEnd ? endPoint : startPoint;
        Vector2 next = Vector2.MoveTowards(rb.position, target, speed * dt);
        rb.MovePosition(next);
        if ((next - target).sqrMagnitude < 0.0001f) goingToEnd = !goingToEnd;
    }

    private void CheckPlayer()
    {
        if (playerCollider == null || !playerCollider.enabled || hurtCooldown > 0f) return;

        // Touching the body is always the worst, even when not discharging.
        if (bodyCollider != null)
        {
            ColliderDistance2D d = Physics2D.Distance(bodyCollider, playerCollider);
            if (d.isValid && d.distance <= contactMargin)
            {
                Stun(contactStun, contactStrength);
                return;
            }
        }

        if (state != State.Discharging) return;

        Vector2 centre = rb.position;
        float distance = Vector2.Distance(centre, playerCollider.ClosestPoint(centre));

        if (distance <= innerRadius) Stun(innerStun, innerStrength);
        else if (distance <= outerRadius) Stun(outerStun, outerStrength);
    }

    private void Stun(float duration, float strength)
    {
        hurtCooldown = duration + safeTime;
        HazardEvents.StunPlayer(rb.position, duration, strength);
    }

    private void UpdateVisuals()
    {
        if (paintedMaterial)
        {
            // Both capsules stay horizontal, even on the vertical patrol.
            paintedMaterial.SetFloat("_Right", (goingToEnd ? swimDirection.x : -swimDirection.x) > 0f ? 1f : 0f);
            float charge = state == State.Discharging ? 1f : state == State.Warning
                ? 0.35f + 0.25f * Mathf.Sin(Time.time * warningPulseSpeed) : 0f;
            paintedMaterial.SetFloat("_Charge", charge);
        }
        Color inner = Color.clear;
        Color outer = Color.clear;

        switch (state)
        {
            case State.Warning:
                // Soft breathing on the outer field only.
                float pulse = 0.5f + 0.5f * Mathf.Sin(Time.time * warningPulseSpeed);
                outer = ScaleAlpha(warningColor, pulse);
                break;
            case State.Discharging:
                // Uneven flicker, like electricity.
                float flicker = Mathf.Lerp(0.6f, 1f, Mathf.PerlinNoise(Time.time * flickerRate, 0f));
                inner = ScaleAlpha(innerShockColor, flicker);
                outer = ScaleAlpha(outerShockColor, flicker);
                break;
            default:
                if (showFieldWhenIdle) inner = outer = idleFieldColor;
                break;
        }

        if (innerVisual != null) innerVisual.color = inner;
        if (outerVisual != null) outerVisual.color = outer;
    }

    private static Color ScaleAlpha(Color c, float k)
    {
        c.a *= k;
        return c;
    }

    // The sprite is 1 unit wide, so scale = diameter.
    private void ApplyFieldSizes()
    {
        if (innerVisual != null) innerVisual.transform.localScale = Vector3.one * innerRadius * 2f;
        if (outerVisual != null) outerVisual.transform.localScale = Vector3.one * outerRadius * 2f;
    }

    // White circle that is fairly even inside and fades out near the edge.
    private static Sprite GetSoftCircle()
    {
        if (softCircle != null) return softCircle;

        const int size = 128;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;

        float half = (size - 1) / 2f;
        Color[] pixels = new Color[size * size];
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float r = Vector2.Distance(new Vector2(x, y), new Vector2(half, half)) / half;
                float body = Mathf.Lerp(0.5f, 1f, 1f - Mathf.Clamp01(r));
                float edge = 1f - Mathf.SmoothStep(0.7f, 1f, r);
                pixels[y * size + x] = new Color(1f, 1f, 1f, Mathf.Clamp01(body * edge));
            }
        }
        tex.SetPixels(pixels);
        tex.Apply();

        softCircle = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
        softCircle.name = "EelSoftGlow";
        return softCircle;
    }

    private void OnValidate()
    {
        innerRadius = Mathf.Max(0f, innerRadius);
        outerRadius = Mathf.Max(innerRadius, outerRadius);
        ApplyFieldSizes();
    }

    private void OnDrawGizmosSelected()
    {
        Vector2 from = Application.isPlaying ? startPoint : (Vector2)transform.position;
        Vector2 to = Application.isPlaying ? endPoint : from + swimDirection.normalized * travelDistance;

        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(from, to);

        Gizmos.color = new Color(1f, 0.9f, 0.2f);
        Gizmos.DrawWireSphere(transform.position, innerRadius);
        Gizmos.color = new Color(1f, 0.9f, 0.2f, 0.4f);
        Gizmos.DrawWireSphere(transform.position, outerRadius);
    }
}