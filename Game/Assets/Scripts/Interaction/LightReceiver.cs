using System;
using System.Collections;
using UnityEngine;

// Base class for every object that can receive the light.
// Handles the awake/asleep state, the placeholder look, and the withered timer.
public class LightReceiver : MonoBehaviour
{
    [Header("Placeholder colours (E will replace these with final art)")]
    [SerializeField] private Color sleepColor = Color.gray;
    [SerializeField] private Color awakeColor = Color.yellow;
    [SerializeField] private Color witheredSleepColor = new Color(0.45f, 0.35f, 0.25f); // Grey-brown "cracked" look
    [SerializeField] private SpriteRenderer visual;

    [Header("Withered (Level 3): wakes only briefly, then returns the light on its own")]
    [SerializeField] private bool isWithered = false;
    [SerializeField] private float awakeDuration = 4f; // Seconds; give this number to D

    // Other scripts can read this, but only this class can change it
    public bool IsAwake { get; private set; }
    public bool IsWithered => isWithered;
    public float AwakeDuration => awakeDuration;

    // Rules a subclass can change. Most objects accept the light any time and give it back when asked.
    public virtual bool CanTakeBack => true;
    public virtual bool CanReceiveLight => true;

    // Raised when the object wakes up or falls asleep (E hooks animation and sound here)
    public event Action<LightReceiver> Woke;
    public event Action<LightReceiver> Slept;

    // Raised when the player tries to give the light but this object cannot accept it yet.
    // The UI adapter can turn this into a hint for the player.
    public event Action<LightReceiver> LightRefused;

    // Raised when a withered object gives the light back by itself. PlayerLight listens to this.
    public static event Action<LightReceiver> LightAutoReturned;

    private Coroutine witherTimer;

    protected virtual void Awake()
    {
        // If no renderer was assigned, find one on this object or its children
        if (visual == null) visual = GetComponentInChildren<SpriteRenderer>();
        SetAwake(false, false); // Every object starts asleep
    }

    public void Wake()
    {
        if (IsAwake) return;
        SetAwake(true, true);
        if (isWithered) witherTimer = StartCoroutine(WitherCountdown());
    }

    // The player takes the light back by hand
    public void Sleep()
    {
        if (!IsAwake) return;
        StopWitherTimer();
        SetAwake(false, true);
    }

    // Used when returning to a checkpoint: go straight back to sleep
    // without raising the event (no "fall asleep" animation)
    public void ResetToSleep()
    {
        StopWitherTimer();
        SetAwake(false, false);
        OnReset(); // Lets subclasses restore their starting position or state
    }

    // Called by PlayerLight when CanReceiveLight is false
    public void RefuseLight()
    {
        OnLightRefused();
        LightRefused?.Invoke(this);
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
        if (visual != null)
        {
            Color asleepLook = isWithered ? witheredSleepColor : sleepColor;
            visual.color = awake ? awakeColor : asleepLook;
        }

        // Lets subclasses add their own behaviour (e.g. a vine bridge turning its collider on)
        if (awake) OnWake();
        else OnSleep();

        if (notify)
        {
            if (awake) Woke?.Invoke(this);
            else Slept?.Invoke(this);
        }
    }

    protected virtual void OnWake() { }
    protected virtual void OnSleep() { }
    protected virtual void OnReset() { }
    protected virtual void OnLightRefused() { }
}