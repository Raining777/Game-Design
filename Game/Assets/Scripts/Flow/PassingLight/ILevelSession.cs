using System;

namespace PassingLight
{
    [Serializable]
    public struct LevelSnapshot
    {
        public int seedCount;
        public string lightOwner;    // "Player", "flying", or the friendly name of the object holding the light
        public string interaction;   // Context prompt line; empty = hide the prompt bar
        public string checkpoint;    // Friendly name of the active checkpoint
        public string objective;     // One-line objective shown under the light panel
        public bool canExit;
    }

    // Implement this adapter for the team's B/C prefabs when they are ready.
    public interface ILevelSession
    {
        LevelSnapshot Snapshot { get; }
        event Action<LevelSnapshot> Changed;
        event Action<string> Notice;
        event Action RecoveryRequested;
        event Action ExitReached;
        void SetInputLocked(bool locked);
        void RestoreCheckpoint();
        void RestartLevel();
    }
}
