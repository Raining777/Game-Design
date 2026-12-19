using System;
using System.Collections.Generic;
using UnityEngine;

// Sea anemone (Level 2): its tentacles stretch out and pull back on a loop.
[DefaultExecutionOrder(100)] // Runs after the player's own movement each physics step, so the hold wins
public class Anemone : LightReceiver
{
    [Header("Tentacles")]
    [SerializeField] private Collider2D tentacleZone;   // Trigger collider on the Tentacles child
    [SerializeField] private Transform tentacleVisual;  // The Tentacles child; grows and shrinks
    [SerializeField] private float outTime = 2f;        // Seconds the tentacles stay out.
    [SerializeField] private float inTime = 1.5f;       // Seconds they stay in (the safe moment to pass).
    [SerializeField] private float stretchSpeed = 4f;   // How fast the tentacles grow and shrink

    [Header("Tentacle colours (placeholder, E will replace these)")]
    [SerializeField] private Color tentacleColor = new Color(0.93f, 0.5f, 0.66f, 0.86f);     // Normal (pink)
    [SerializeField] private Color calmTentacleColor = new Color(0.72f, 0.88f, 0.97f, 0.86f); // Calmed by the light (pale blue)

    [Header("Grab")]
    [SerializeField] private float pullSpeed = 2f;       // How fast the player is dragged in
    [SerializeField] private float holdTime = 4f;        // Seconds before it lets go by itself.
    [SerializeField] private float releaseCooldown = 1f; // Cannot grab the same player again straight away
    [SerializeField] private bool lightCalmsIt = true;   // If ticked, while it holds the light its tentacles stay in

    [Header("Breaking free")]
    [SerializeField] private int escapePresses = 4;      // Jump presses needed to break free early
    [SerializeField] private float escapeHop = 6f;       // Small upward push when breaking free
    [Tooltip("If ticked, jumping and waiting do not free the player: only giving it light does. " +
             "If the player has no light left to give, it still lets go after Hold Time so nobody gets stuck.")]
    [SerializeField] private bool onlyLightFrees = false;

    // A's HUD can show "press jump to break free" while grabbed
    public event Action<Anemone> PlayerGrabbed;
    public event Action<Anemone, bool> PlayerReleased; // bool: true if the player broke free

    public int EscapePressesNeeded => onlyLightFrees ? 0 : escapePresses;
    public int EscapePressesSoFar => escapeCount;
    public Rigidbody2D HeldPlayer => grabbed;
    public bool IsCalmed => Calm;
    public float Reach => tentacleVisual == null ? 0f : Mathf.InverseLerp(.2f * fullTentacleScale.y, fullTentacleScale.y, tentacleVisual.localScale.y);

    private readonly List<Collider2D> hits = new List<Collider2D>();
    private ContactFilter2D everything;
    private SpriteRenderer[] tentacleSprites = new SpriteRenderer[0];

    private Vector3 fullTentacleScale;
    private float cycleTimer;
    private bool tentaclesOut = true;
    private Rigidbody2D grabbed;
    private float holdTimer;
    private float cooldownTimer;
    private int escapeCount;
    private bool breakFree;

    protected override void Awake()
    {
        everything = new ContactFilter2D().NoFilter(); // Include triggers and every layer
        if (tentacleVisual != null)
        {
            fullTentacleScale = tentacleVisual.localScale;
            tentacleSprites = tentacleVisual.GetComponentsInChildren<SpriteRenderer>(true); // Every tentacle under Tentacles
        }
        if (tentacleZone != null)
        {
            tentacleZone.isTrigger = true;
            // The original four-unit box extended far past the tips on both sides.
            if (tentacleZone is BoxCollider2D box && tentacleSprites.Length > 1)
            {
                bool painted = GetComponentInChildren<AnemoneMotion>() != null;
                var bounds = tentacleSprites[1].bounds;
                foreach (var tip in tentacleSprites)
                    if (tip.transform != tentacleVisual && (tip.enabled || painted)) bounds.Encapsulate(tip.bounds);
                Vector2 lo = box.transform.InverseTransformPoint(bounds.min);
                Vector2 hi = box.transform.InverseTransformPoint(bounds.max);
                box.offset = (lo+hi)*.5f;
                box.size = new Vector2(Mathf.Abs(hi.x-lo.x), Mathf.Abs(hi.y-lo.y));
            }
        }
        cycleTimer = outTime;
        base.Awake();
    }

    private bool Calm => lightCalmsIt && IsAwake;

    // Key presses are read in Update, because FixedUpdate can miss a single key press
    protected override void Update()
    {
        base.Update(); // Colour fade and pop animation from LightReceiver
        if (grabbed == null || escapePresses <= 0 || onlyLightFrees || Time.timeScale == 0f) return;

        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W))
        {
            escapeCount++;
            if (escapeCount >= escapePresses) breakFree = true;
        }
    }

    // FixedUpdate stops while Time.timeScale is 0, so the anemone also freezes in A's pause menu
    private void FixedUpdate()
    {
        float dt = Time.fixedDeltaTime;
        if (cooldownTimer > 0f) cooldownTimer -= dt;

        // Tentacles go out and in on a loop, unless the light has calmed the anemone
        if (Calm)
        {
            tentaclesOut = false;
        }
        else
        {
            cycleTimer -= dt;
            if (cycleTimer <= 0f)
            {
                tentaclesOut = !tentaclesOut;
                cycleTimer = tentaclesOut ? outTime : inTime;
            }
        }
        UpdateTentacleVisual(dt);

        if (grabbed != null)
        {
            HoldPlayer(dt);
        }
        else if (tentaclesOut && cooldownTimer <= 0f)
        {
            Rigidbody2D player = FindPlayerInTentacles();
            if (player != null) Grab(player);
        }
    }

    private void Grab(Rigidbody2D player)
    {
        grabbed = player;
        holdTimer = holdTime;
        escapeCount = 0;
        breakFree = false;
        PlayerGrabbed?.Invoke(this);
    }

    // Slowly drags the grabbed player to the anemone's top and keeps them there
    private void HoldPlayer(float dt)
    {
        if (breakFree)
        {
            grabbed.velocity = new Vector2(0f, escapeHop); // A little hop out of the tentacles
            Release(true);
            return;
        }

        Vector2 holdPoint = (Vector2)transform.position + Vector2.up * 0.8f;
        grabbed.velocity = Vector2.zero;
        grabbed.position = Vector2.MoveTowards(grabbed.position, holdPoint, pullSpeed * dt);

        holdTimer -= dt;
        bool timedOut = holdTimer <= 0f && (!onlyLightFrees || !PlayerCanGiveLight());
        if (timedOut || Calm) Release(false);
    }

    // No-light fallback for onlyLightFrees: the player has no light, and none is on its way back.
    private bool PlayerCanGiveLight()
    {
        if (grabbed == null) return false;
        PlayerLight light = grabbed.GetComponentInParent<PlayerLight>();
        if (light == null) light = grabbed.GetComponentInChildren<PlayerLight>();
        return light != null && (light.LightCount > 0 || light.IsLightTravelling);
    }

    private void Release(bool escaped)
    {
        grabbed = null;
        breakFree = false;
        cooldownTimer = releaseCooldown;
        PlayerReleased?.Invoke(this, escaped);
    }

    private Rigidbody2D FindPlayerInTentacles()
    {
        if (tentacleZone == null) return null;
        tentacleZone.OverlapCollider(everything, hits);
        foreach (Collider2D hit in hits)
        {
            if (hit.CompareTag("Player") && hit.attachedRigidbody != null) return hit.attachedRigidbody;
        }
        return null;
    }

    private void UpdateTentacleVisual(float dt)
    {
        if (tentacleVisual == null) return;
        Vector3 target = tentaclesOut ? fullTentacleScale : new Vector3(fullTentacleScale.x * 0.2f, fullTentacleScale.y * 0.2f, 1f);
        tentacleVisual.localScale = Vector3.MoveTowards(tentacleVisual.localScale, target, stretchSpeed * dt);
    }

    // Tentacles turn pale blue together with the body when the light calms the anemone
    private void SetTentacleColour(bool calm)
    {
        Color colour = calm ? calmTentacleColor : tentacleColor;
        foreach (SpriteRenderer sprite in tentacleSprites)
        {
            if (sprite != null) sprite.color = colour;
        }
    }

    protected override void OnWake()
    {
        SetTentacleColour(lightCalmsIt);
    }

    protected override void OnSleep()
    {
        SetTentacleColour(false);
    }

    // Return to checkpoint: let go of the player and start the loop again
    protected override void OnReset()
    {
        grabbed = null;
        breakFree = false;
        escapeCount = 0;
        cooldownTimer = 0f;
        tentaclesOut = true;
        cycleTimer = outTime;
    }
}