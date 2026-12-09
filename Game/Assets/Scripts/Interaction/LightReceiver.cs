using System;
using System.Collections;
using UnityEngine;

// Base class for every object that can receive the light.
// Handles the awake/asleep state, the placeholder look, the withered timer,
// and small "juice" animations on the Visual child (pop when woken, dip when put to sleep, squash).
public class LightReceiver : MonoBehaviour
{
    [Header("Placeholder colours (E will replace these with final art)")]
    [SerializeField] private Color sleepColor = Color.gray;
    [SerializeField] private Color awakeColor = Color.yellow;
    [SerializeField] private Color witheredSleepColor = new Color(0.45f, 0.35f, 0.25f); // Grey-brown "cracked" look
    [SerializeField] private SpriteRenderer visual;
    [Tooltip("E's Animator. Left empty, it is found on the Visual (or its children) automatically.")]
    [SerializeField] private Animator animator;
    [Tooltip("Tint the visual with the colours above. Turn off once E's final art is in.")]
    [SerializeField] private bool tintVisual = true;
    [Tooltip("Seconds for the colour to change when woken or put to sleep.")]
    [SerializeField] private float colourFadeTime = 0.25f;

    [Header("Feedback animation (only moves the Visual child, never the collider)")]
    [Tooltip("Turn off if E's Animator already animates the Visual's scale.")]
    [SerializeField] private bool animateVisual = true;
    [SerializeField] private float wakePop = 0.2f;      // How much bigger it gets for a moment when woken
    [SerializeField] private float sleepDip = 0.1f;     // How much smaller it gets for a moment when put to sleep
    [SerializeField] private float popDuration = 0.35f;

    [Header("Always awake (environment object)")]
    [Tooltip("Awake from the start, never uses the player's light (E ignores it), and stays awake after a checkpoint.")]
    [SerializeField] private bool alwaysAwake = false;

    [Header("Withered (Level 3): wakes only briefly, then returns the light on its own")]
    [SerializeField] private bool isWithered = false;
    [SerializeField] private float awakeDuration = 4f; // Seconds; give this number to D

    // Other scripts can read this, but only this class can change it
    public bool IsAwake { get; private set; }
    public bool IsWithered => isWithered;
    public float AwakeDuration => awakeDuration;
    
    // Where the light orb flies to: the centre of the visual
    public Vector3 LightPoint => visual != null ? visual.bounds.center : transform.position;

    // Rules a subclass can change. Most objects accept the light any time and give it back when asked.
    public virtual bool CanTakeBack => !alwaysAwake;
    public virtual bool CanReceiveLight => !alwaysAwake;
    public bool AlwaysAwake => alwaysAwake;

    // False for objects that wake by themselves (e.g. touch-activated bounce flowers).
    // PlayerLight ignores these, so E never targets them and they never use the player's light.
    public virtual bool UsesPlayerLight => !alwaysAwake;

    // Multiplies PlayerLight's orb flight time for this object (e.g. wind chimes want the light to arrive fast)
    public virtual float OrbTimeScale => 1f;

    // Raised when the object wakes up or falls asleep (E hooks animation and sound here)
    public event Action<LightReceiver> Woke;
    public event Action<LightReceiver> Slept;

    // Raised when the player tries to give the light but this object cannot accept it yet.
    // The UI adapter can turn this into a hint for the player.
    public event Action<LightReceiver> LightRefused;

    // Raised when a withered object gives the light back by itself. PlayerLight listens to this.
    public static event Action<LightReceiver> LightAutoReturned;

    private Coroutine witherTimer;

    // Colour fade
    private Color fadeFrom;
    private Color fadeTo;
    private float fadeTimer;

    // Scale punch on the Visual
    private bool canAnimate;
    private Vector3 visualBaseScale;
    private Vector3 visualBasePosition;
    private float visualBottom;   // Bottom of the sprite in its own space, so squashing keeps it on the ground
    private Vector2 punchAmount;  // x = width change, y = height change (0.2 = 20 %)
    private float punchDuration;
    private float punchTimer;

    protected virtual void Awake()
    {
        // If no renderer was assigned, find one on this object or its children
        if (visual == null) visual = GetComponentInChildren<SpriteRenderer>();
        if (animator == null && visual != null) animator = visual.GetComponentInChildren<Animator>();
        AnimatorParams.SetBool(animator, AnimatorParams.Withered, isWithered);

        if (visual != null)
        {
            // Never scale an object that has a collider on it (e.g. the vine bridge Platform),
            // otherwise the player could fall through while it animates.
            canAnimate = visual.transform != transform && visual.GetComponent<Collider2D>() == null;
            visualBaseScale = visual.transform.localScale;
            visualBasePosition = visual.transform.localPosition;
            visualBottom = visual.sprite != null ? visual.sprite.bounds.min.y : 0f;
        }

        SetAwake(alwaysAwake, false); // Every object starts asleep, unless it is always awake
        SnapColour();
    }

    protected virtual void Update()
    {
        UpdateColourFade();
        UpdatePunch();
    }

    public void Wake()
    {
        if (IsAwake) return;
        SetAwake(true, true);
        if (isWithered) witherTimer = StartCoroutine(WitherCountdown());
    }

    // Wakes without the player's light (touch, or already lit at the start).
    // No withered countdown, because no light was given that could fly back.
    protected void WakeWithoutLight()
    {
        if (IsAwake) return;
        SetAwake(true, true);
    }

    // Lent light comes home by itself, e.g. a wind chime once the player has moved away.
    // The orb flies back to the player the same way as for a withered object.
    protected void ReturnLightToPlayer()
    {
        if (!IsAwake) return;
        StopWitherTimer();
        SetAwake(false, true);
        LightAutoReturned?.Invoke(this);
    }

    // The player takes the light back by hand
    public void Sleep()
    {
        if (!IsAwake || alwaysAwake) return;
        StopWitherTimer();
        SetAwake(false, true);
    }

    // Used when returning to a checkpoint: go straight back to sleep
    // without raising the event (no "fall asleep" animation)
    public void ResetToSleep()
    {
        StopWitherTimer();
        SetAwake(alwaysAwake, false); // Always-awake objects stay awake after a checkpoint
        SnapColour();
        StopPunch();
        OnReset(); // Lets subclasses restore their starting position or state
    }

    // Called by PlayerLight when CanReceiveLight is false
    public void RefuseLight()
    {
        OnLightRefused();
        PunchVisual(new Vector2(0.08f, -0.08f), 0.25f); // Small "no" wobble
        LightRefused?.Invoke(this);
    }

    // Subclasses use this to fire one-off animations, e.g. "Bounce"
    protected void SetAnimatorTrigger(string name)
    {
        AnimatorParams.SetTrigger(animator, name);
    }

    // Subclasses call this for their own feedback, e.g. the bounce flower squashing when landed on.
    // amount: (0.3, -0.3) = 30 % wider and 30 % flatter at the peak.
    protected void PunchVisual(Vector2 amount, float duration)
    {
        if (!animateVisual || !canAnimate || duration <= 0f) return;
        punchAmount = amount;
        punchDuration = duration;
        punchTimer = duration;
    }

    // Withered objects can only hold the light for a short time.
    // WaitForSeconds follows Time.timeScale, so the countdown also stops while A's pause menu is open.
    private IEnumerator WitherCountdown()
    {
        yield return new WaitForSeconds(awakeDuration);
        witherTimer = null;
        SetAwake(false, true);
        LightAutoReturned?.Invoke(this);
    }

    private void StopWitherTimer()
    {
        if (witherTimer == null) return;
        StopCoroutine(witherTimer);
        witherTimer = null;
    }

    private void SetAwake(bool awake, bool notify)
    {
        IsAwake = awake;
        StartColourFade();
        AnimatorParams.SetBool(animator, AnimatorParams.Awake, awake);

        // Lets subclasses add their own behaviour (e.g. a vine bridge turning its collider on)
        if (awake) OnWake();
        else OnSleep();

        if (notify)
        {
            if (awake) PunchVisual(new Vector2(wakePop, wakePop), popDuration);
            else PunchVisual(new Vector2(-sleepDip, -sleepDip), popDuration);

            if (awake) Woke?.Invoke(this);
            else Slept?.Invoke(this);
        }
    }

    // ---------- Colour ----------

    private Color TargetColour()
    {
        if (IsAwake) return awakeColor;
        return isWithered ? witheredSleepColor : sleepColor;
    }

    private void StartColourFade()
    {
        if (visual == null || !tintVisual) return;
        fadeFrom = visual.color;
        fadeTo = TargetColour();
        fadeTimer = colourFadeTime;
        if (colourFadeTime <= 0f) visual.color = fadeTo;
    }

    private void SnapColour()
    {
        fadeTimer = 0f;
        if (visual != null && tintVisual) visual.color = TargetColour();
    }

    private void UpdateColourFade()
    {
        if (fadeTimer <= 0f || visual == null) return;
        fadeTimer -= Time.deltaTime;
        float t = 1f - Mathf.Clamp01(fadeTimer / colourFadeTime);
        visual.color = Color.Lerp(fadeFrom, fadeTo, t);
    }

    // ---------- Scale punch ----------

    private void UpdatePunch()
    {
        if (punchTimer <= 0f) return;
        punchTimer -= Time.deltaTime;

        float t = 1f - Mathf.Clamp01(punchTimer / punchDuration);
        // Goes out, overshoots a little the other way, and settles: feels springy
        float wobble = Mathf.Sin(t * Mathf.PI * 2.5f) * (1f - t);

        Vector3 scale = visualBaseScale;
        scale.x *= 1f + punchAmount.x * wobble;
        scale.y *= 1f + punchAmount.y * wobble;
        ApplyVisualScale(scale);

        if (punchTimer <= 0f) StopPunch();
    }

    private void StopPunch()
    {
        punchTimer = 0f;
        if (canAnimate && visual != null) ApplyVisualScale(visualBaseScale);
    }

    // Keeps the bottom of the sprite in the same place while the height changes,
    // so the object squashes onto the ground instead of floating.
    private void ApplyVisualScale(Vector3 scale)
    {
        Transform v = visual.transform;
        v.localScale = scale;
        Vector3 pos = visualBasePosition;
        pos.y += visualBottom * (visualBaseScale.y - scale.y);
        v.localPosition = pos;
    }

    protected virtual void OnWake() { }
    protected virtual void OnSleep() { }
    protected virtual void OnReset() { }
    protected virtual void OnLightRefused() { }
}
