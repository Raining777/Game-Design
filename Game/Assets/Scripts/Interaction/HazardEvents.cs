using System;
using UnityEngine;

/// <summary>
/// Global hazard events. Hazards raise them, the player listens.
/// </summary>
public static class HazardEvents
{
    /// <summary>Player is sent back to the checkpoint (e.g. sea urchin).</summary>
    public static event Action<GameObject> PlayerHit;

    /// <summary>
    /// Player is stunned in place.
    /// Args: source position, stun duration (seconds), strength 0..1 (scales knockback / effect).
    /// </summary>
    public static event Action<Vector2, float, float> PlayerStunned;

    public static void HitPlayer(GameObject source)
    {
        PlayerHit?.Invoke(source);
    }

    public static void StunPlayer(Vector2 sourcePosition, float duration, float strength = 1f)
    {
        PlayerStunned?.Invoke(sourcePosition, duration, Mathf.Clamp01(strength));
    }
}