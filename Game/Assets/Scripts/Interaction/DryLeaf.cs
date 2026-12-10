using UnityEngine;

// Dry leaf (Level 3 climb): a brittle platform. When the player stands on it, it trembles and
// drops away after a moment, so the player has to jump off quickly. A few seconds later it grows back.
// Given the light, it turns green and holds firm. The light is only lent: once the player has been
// on it and moved away, the light flies back on its own.
//
// Prefab layout:
//   DryLeaf  (this script + BoxCollider2D, NOT a trigger, Layer Ground; Scale 1)
//     Visual (SpriteRenderer; drag into Visual. This is what shakes and falls)
[RequireComponent(typeof(Collider2D))]
public class DryLeaf : LightReceiver
{
    [Header("Crumbling")]
    [SerializeField] private float crumbleDelay = 0.6f;  // Seconds standing on it before it drops
    [SerializeField] private float shakeAmount = 0.06f;
    [SerializeField] private float fallDistance = 3f;    // How far the falling leaf drifts down while fading
    [SerializeField] private float fallTime = 0.8f;
    [SerializeField] private float regrowTime = 3f;      // Seconds before it is back

    [Header("Lent light")]
    [SerializeField] private float returnDistance = 2.5f; // Light flies back once the player is this far away
    [SerializeField] private float unusedReturnTime = 6f; // ...or after this long if the player never came

    private enum State { Resting, Trembling, Falling, Gone }

    private Collider2D leafCollider;
    private Transform visualTransform;
    private SpriteRenderer visualRenderer;
    private Vector3 visualBase;
    private Quaternion visualBaseRotation;
    private Collider2D playerCollider;
    private State state = State.Resting;
    private float timer;
    private float fadeIn = 1f;
    private bool playerCameClose;
    private float lentTimer;

    protected override void Awake()
    {
        leafCollider = GetComponent<Collider2D>();
        visualRenderer = GetComponentInChildren<SpriteRenderer>();
        if (visualRenderer != null)
        {
            visualTransform = visualRenderer.transform;
            visualBase = visualTransform.localPosition;
            visualBaseRotation = visualTransform.localRotation;
        }
        base.Awake();
    }

    private void Start()
    {
        GameObject p = GameObject.FindWithTag("Player");
        if (p != null) playerCollider = p.GetComponent<Collider2D>();
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (state != State.Resting || IsAwake || !collision.collider.CompareTag("Player")) return;
        bool onTop = collision.collider.bounds.min.y >= leafCollider.bounds.max.y - 0.1f;
        if (!onTop) return;
        state = State.Trembling;
        timer = crumbleDelay;
    }

    protected override void Update()
    {
        base.Update(); // Colour fade and pop from LightReceiver
        float dt = Time.deltaTime;

        switch (state)
        {
            case State.Trembling:
                if (IsAwake) { StopTrembling(); break; } // Light arrived in time: holds firm
                timer -= dt;
                float strength = 1f - Mathf.Clamp01(timer / crumbleDelay); // Shakes harder just before it goes
                if (visualTransform != null)
                    visualTransform.localPosition = visualBase + (Vector3)(Random.insideUnitCircle * shakeAmount * (0.4f + strength));
                if (timer <= 0f) Drop();
                break;

            case State.Falling:
                timer += dt;
                float t = Mathf.Clamp01(timer / fallTime);
                if (visualTransform != null)
                {
                    visualTransform.localPosition = visualBase + new Vector3(Mathf.Sin(t * 6f) * 0.3f, -fallDistance * t * t, 0f);
                    visualTransform.localRotation = visualBaseRotation * Quaternion.Euler(0f, 0f, Mathf.Sin(t * 5f) * 35f);
                }
                SetAlpha(1f - t);
                if (t >= 1f) { state = State.Gone; timer = regrowTime; }
                break;

            case State.Gone:
                timer -= dt;
                if (timer <= 0f && (playerCollider == null || !PlayerOverlapsLeaf())) GrowBack();
                break;

            default:
                if (fadeIn < 1f)
                {
                    fadeIn = Mathf.MoveTowards(fadeIn, 1f, dt / 0.3f);
                    SetAlpha(fadeIn);
                }
                break;
        }

        TryReturnLight(dt);
    }

    private void Drop()
    {
        state = State.Falling;
        timer = 0f;
        leafCollider.enabled = false; // The player falls through now
    }

    private void GrowBack()
    {
        state = State.Resting;
        leafCollider.enabled = true;
        if (visualTransform != null)
        {
            visualTransform.localPosition = visualBase;
            visualTransform.localRotation = visualBaseRotation;
        }
        fadeIn = 0f;
        SetAlpha(0f);
    }

    private void StopTrembling()
    {
        state = State.Resting;
        if (visualTransform != null) visualTransform.localPosition = visualBase;
    }

    private bool PlayerOverlapsLeaf()
    {
        return leafCollider.bounds.Intersects(playerCollider.bounds);
    }

    // Only the transparency, so the colour fade from LightReceiver keeps working
    private void SetAlpha(float a)
    {
        if (visualRenderer == null) return;
        Color c = visualRenderer.color;
        c.a = a;
        visualRenderer.color = c;
    }

    // ---------- Lent light ----------

    protected override void OnWake()
    {
        playerCameClose = false;
        lentTimer = 0f;
    }

    private void TryReturnLight(float dt)
    {
        if (!IsAwake || AlwaysAwake || playerCollider == null) return;
        lentTimer += dt;

        Vector2 centre = leafCollider.bounds.center;
        bool near = Vector2.Distance(centre, playerCollider.ClosestPoint(centre)) <= returnDistance;
        if (near) playerCameClose = true;

        if ((playerCameClose && !near) || (!playerCameClose && lentTimer > unusedReturnTime))
            ReturnLightToPlayer();
    }

    // Checkpoint: back in place at once
    protected override void OnReset()
    {
        GrowBack();
        fadeIn = 1f;
        SetAlpha(1f);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 0.9f, 0.3f, 0.35f);
        Gizmos.DrawWireSphere(transform.position, returnDistance);
    }
}
