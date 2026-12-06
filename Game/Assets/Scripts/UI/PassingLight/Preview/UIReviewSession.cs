using System;
using UnityEngine;

namespace PassingLight
{
    // UI-only sample state for Sandbox_A. Never attach this to a real level.
    // B/C supply the authoritative ILevelSession implementation for gameplay.
    public sealed class UIReviewSession : MonoBehaviour, ILevelSession
    {
        LevelSnapshot state = new LevelSnapshot { lightOwner = "Player", checkpoint = "Entrance" };
        public LevelSnapshot Snapshot => state;
        public bool InputLocked { get; private set; }
        public int RecoveryCalls { get; private set; }
        public event Action<LevelSnapshot> Changed;
        public event Action<string> Notice;
        public event Action RecoveryRequested;
        public event Action ExitReached;

        public void SetSeeds(int count)
        {
            state.seedCount = Mathf.Clamp(count, 0, 3);
            state.canExit = state.seedCount == 3;
            Publish();
        }
        public void SetLight(bool withPlant)
        {
            state.lightOwner = withPlant ? "Vine bridge" : "Player";
            Publish();
        }
        public void SetPrompt(bool visible)
        {
            state.interaction = visible ? "E  Give the light to the sleeping plant" : "";
            Publish();
        }
        public void ShowNotice() => Notice?.Invoke("Checkpoint reached. Your seeds are safe.");
        public void RequestRecovery() => RecoveryRequested?.Invoke();
        public void RequestComplete() => ExitReached?.Invoke();
        public void SetInputLocked(bool locked) => InputLocked = locked;
        public void RestoreCheckpoint()
        {
            RecoveryCalls++;
            state.lightOwner = "Player";
            state.interaction = "";
            Publish();
        }
        public void RestartLevel()
        {
            state = new LevelSnapshot { lightOwner = "Player", checkpoint = "Entrance" };
            Publish();
        }
        void Publish() => Changed?.Invoke(state);
    }
}
