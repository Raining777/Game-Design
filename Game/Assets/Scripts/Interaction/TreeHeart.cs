using System;
using UnityEngine;

// Tree heart (end of Level 3): the only object that keeps the light for good.
public class TreeHeart : LightReceiver
{
    // E hooks the ending animation here (light spreading through the tree)
    public event Action<TreeHeart> FinalLightGiven;

    public override bool CanTakeBack => false;
    public override bool CanReceiveLight => LevelProgress.Current == null || LevelProgress.Current.CanExit;

    protected override void OnWake()
    {
        FinalLightGiven?.Invoke(this);
        if (LevelProgress.Current != null) LevelProgress.Current.ReachExit();
    }

    protected override void OnLightRefused()
    {
        Debug.Log("The tree heart needs all the seeds first."); // Remove once A's UI shows a hint instead
    }
}