using System;

namespace PassingLight
{
    [Serializable]
    public struct LevelSnapshot
    {
        public int seedCount;
        public string lightOwner;
        public string interaction;
        public string checkpoint;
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
