using UnityEngine;

// The circle of light on the water (Level 4). Inside it, the swamp is as it was in the past.
public static class LightCircle
{
    public static Vector2 Centre;
    public static float Radius;   // 0 = no light on the water
    public static bool Restored;  // The broken root has been healed: the past stays, thorns bloom, the fog lifts

    public static void Clear()
    {
        Radius = 0f;
        Restored = false;
    }
}
