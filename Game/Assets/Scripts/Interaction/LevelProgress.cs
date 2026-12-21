using System;
using UnityEngine;

// One per level
public class LevelProgress : MonoBehaviour
{
    [SerializeField] private int requiredSeeds = 3;
    [SerializeField] private KeyCode debugRestartKey = KeyCode.Y; // Sandbox testing only: simulates "Restart Level"

    public static LevelProgress Current { get; private set; }

    public int SeedCount { get; private set; }
    public int RequiredSeeds => requiredSeeds;
    public bool CanExit => SeedCount >= requiredSeeds;

    // (current, required); A's HUD and the exit flower listen
    public event Action<int, int> SeedCountChanged;
    // Raised whenever the player enters the exit flower, open or not.
    public event Action ExitReached;

    private void Awake()
    {
        Current = this;
    }

    private void OnDestroy()
    {
        if (Current == this) Current = null;
    }

    private void Start()
    {
        SeedCountChanged?.Invoke(SeedCount, requiredSeeds);
    }

    private void Update()
    {
#if UNITY_EDITOR
        if (gameObject.scene.name=="Sandbox_C" && Input.GetKeyDown(debugRestartKey)) RestartProgress();
#endif
    }

    public void CollectSeed()
    {
        SeedCount++;
        SeedCountChanged?.Invoke(SeedCount, requiredSeeds);
    }

    public void ReachExit()
    {
        Debug.Log($"Exit reached. Seeds {SeedCount}/{requiredSeeds}, can exit: {CanExit}"); // Remove once A's UI is connected
        ExitReached?.Invoke();
    }

    // Full level restart only: every seed comes back and the count returns to zero.
    public void RestartProgress()
    {
        foreach (Seed seed in FindObjectsOfType<Seed>(true))
        {
            seed.ResetSeed();
        }
        SeedCount = 0;
        SeedCountChanged?.Invoke(SeedCount, requiredSeeds);
    }
}
