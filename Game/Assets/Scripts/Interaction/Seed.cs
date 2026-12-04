using System;
using UnityEngine;

// A seed: collected when the player touches it, then hidden until a full level restart.
[RequireComponent(typeof(Collider2D))]
public class Seed : MonoBehaviour
{
    // E hooks the pickup sound and particles here.
    // The seed hides itself right after, so effects should not be children of the seed.
    public event Action<Seed> Collected;

    private bool collected;

    private void Awake()
    {
        GetComponent<Collider2D>().isTrigger = true; // The player passes through seeds
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collected || !other.CompareTag("Player")) return;

        if (LevelProgress.Current == null)
        {
            Debug.LogWarning("Seed collected but there is no LevelProgress in this scene.", this);
            return;
        }

        collected = true;
        Collected?.Invoke(this);
        LevelProgress.Current.CollectSeed();
        gameObject.SetActive(false);
    }

    public void ResetSeed()
    {
        collected = false;
        gameObject.SetActive(true);
    }
}