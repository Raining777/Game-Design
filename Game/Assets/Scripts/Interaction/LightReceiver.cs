using System;
using UnityEngine;

// Base class for every object that can receive the light.
// Handles the awake/asleep state and the placeholder look.
public class LightReceiver : MonoBehaviour
{
    [Header("Placeholder colours (E will replace these with final art)")]
    [SerializeField] private Color sleepColor = Color.gray;
    [SerializeField] private Color awakeColor = Color.yellow;
    [SerializeField] private SpriteRenderer visual;

    // Other scripts can read this, but only this class can change it
    public bool IsAwake { get; private set; }

    // Raised when the object wakes up or falls asleep (E hooks animation and sound here)
    public event Action<LightReceiver> Woke;
    public event Action<LightReceiver> Slept;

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
    }

    public void Sleep()
    {
        if (!IsAwake) return;
        SetAwake(false, true);
    }

    // Used when returning to a checkpoint: go straight back to sleep
    // without raising the event (no "fall asleep" animation)
    public void ResetToSleep()
    {
        SetAwake(false, false);
    }

    private void SetAwake(bool awake, bool notify)
    {
        IsAwake = awake;
        if (visual != null) visual.color = awake ? awakeColor : sleepColor;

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
}