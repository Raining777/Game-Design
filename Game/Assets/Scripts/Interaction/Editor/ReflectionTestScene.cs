using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Builds Level 4 (reflection swamp) from the Level 4 prefabs, with the positions from docs/19-level04-05-checklist.md.
// Menu: Tools > Passing Light > Build Level 4 Reflection Test
public static class ReflectionTestScene
{
    private const string ScenePath = "Assets/Scenes/Sandbox/Sandbox_C_Reflection.unity";
    private const string PlayerPath = "Assets/Prefabs/Player/Player.prefab";
    private const string OrbPath = "Assets/Prefabs/Interaction/LightOrb.prefab";
    private const string SeedPath = "Assets/Prefabs/Interaction/Seed.prefab";
    private const string SlipperyPath = "Assets/Scenes/Sandbox/Sandbox_D_TerrainNoFriction.physicsMaterial2D";
    private const string SquareGuid = "311925a002f4447b3a28927169b83ea6"; // Unity's built-in 2D square

    private static readonly Color Stone = new Color(0.45f, 0.48f, 0.46f);

    private static Sprite square;
    private static PhysicsMaterial2D slippery;

    [MenuItem("Tools/Passing Light/Build Level 4 Reflection Test")]
    public static void Build()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) != null &&
            !EditorUtility.DisplayDialog("Level 4 reflection test", "The scene already exists. Build it again and lose your changes to it?", "Rebuild", "Cancel"))
            return;

        square = AssetDatabase.LoadAssetAtPath<Sprite>(AssetDatabase.GUIDToAssetPath(SquareGuid));
        slippery = AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>(SlipperyPath);
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        var player = MakePlayer();
        MakeCamera(player.transform);
        new GameObject("Level Progress").AddComponent<LevelProgress>();
        Level4Prefabs.Place("WaterLight", Vector3.zero);
        Level4Prefabs.Place("SwampFog", Vector3.zero);

        PartOne();
        PartTwo();
        PartThree();
        MakeStations();

        EditorSceneManager.SaveScene(scene, ScenePath);
        Debug.Log("Level 4 reflection test saved to " + ScenePath);
    }

    // All numbers below: left, bottom, right, top (tiles)

    private static void PartOne()
    {
        Water(8f, -7.5f, 100f, 0f, 0f);
        Block("Edge", -1f, -7.5f, 0f, 14f);
        Block("Mud Bank", 0f, -7.5f, 8f, 0.5f);
        Block("Plank", 8f, 0f, 20f, 0.5f);
        Thing("OldBranch", 15.5f, 2.6f, 18.5f, 3f);
        Block("Stone", 20f, -7.5f, 26f, 5f);
        Block("Plank", 26f, 0f, 46f, 0.5f);
        Thing("DeadWood", 31f, 0.5f, 32f, 6.5f);
        Thing("ThornsPresent", 36f, 0.5f, 39.4f, 5.2f);
        Checkpoint(43.5f, 0.5f);
    }

    private static void PartTwo()
    {
        Thing("OldBridge", 46f, 0.1f, 57f, 0.5f);
        Thing("OldBranch", 48.8f, 3.1f, 51.2f, 3.5f);
        Seed(50f, 4.3f);
        Block("Plank", 57f, 0f, 70f, 0.5f);
        Checkpoint(62f, 0.5f);
        Thing("OldBridge", 70f, 0.1f, 80f, 0.5f);
        Thing("OldDoor", 76f, 0.5f, 77f, 6f);
        Block("Plank", 80f, 0f, 100f, 0.5f);
        Thing("OldBranch", 82f, 2.6f, 84.5f, 3f);
        Block("High Branch", 86f, 5f, 89f, 5.5f);
        Thing("ThornsPast", 86f, 5.5f, 89f, 6.5f);
        Seed(87.5f, 6.9f);
    }

    private static void PartThree()
    {
        Checkpoint(92f, 0.5f);
        Thing("OldBranch", 96.5f, 2.6f, 99f, 3f);

        Block("Rock", 100f, -7.5f, 126f, 0.5f);
        Water(100f, 0.5f, 111f, 5f, 5f); // The circle shrinks from here on
        Block("Pool Wall", 100f, 0.5f, 100.3f, 5f);
        Block("Plank", 100f, 5f, 111f, 5.5f);
        Thing("OldBranch", 101f, 8.1f, 103f, 8.5f);
        Seed(102f, 9.3f);
        Thing("DeadWood", 105f, 5.5f, 106f, 11.5f);
        Thing("OldBranch", 108f, 7.6f, 110.3f, 8f);

        Block("Rock", 111f, 0.5f, 126f, 5.5f);
        Water(111f, 5.5f, 124f, 10f, 5f);
        Block("Pool Wall", 111f, 5.5f, 111.3f, 10f);
        Block("Plank", 111f, 10f, 124f, 10.5f);
        Block("Edge", 124f, 5.5f, 126f, 24f);
        Checkpoint(113f, 10.5f);
        Level4Prefabs.Place("BrokenRoot", new Vector3(120.6f, 10.5f, 0f));
        RootThorn(119.4f, 12f, 65f);
        RootThorn(121.2f, 13.2f, -40f);
        RootThorn(120.2f, 14.8f, 30f);
        RootThorn(121.9f, 11.6f, 80f);
    }

    // Decoration around the root; it never hurts
    private static void RootThorn(float x, float y, float angle)
    {
        var go = Level4Prefabs.Place("RootThorns", new Vector3(x, y, 0f));
        go.transform.rotation = Quaternion.Euler(0f, 0f, angle);
        PrefabUtility.RecordPrefabInstancePropertyModifications(go.transform);
    }

    private static void MakeStations()
    {
        var test = new GameObject("Mechanics Test").AddComponent<MechanicsTest>();
        test.stations = new[]
        {
            At("1 Old branch", 9.5f, 0.5f, "E on a plank puts the light on the water; E again takes it back. The old branch gets you up the stone."),
            At("2 Dead wood + thorns", 27f, 0.5f, "Put the light down: the dead wood is gone. Same for the thorns, but walk out before you take it back!"),
            At("3 Old bridge", 43.5f, 0.5f, "The circle covers only 7 tiles. Run to its end, jump, press E in the air, land."),
            At("4 Bridge and door", 62f, 0.5f, "Look at the water: the old door comes back too. Try putting the light down a few steps back."),
            At("5 Past thorns", 81f, 0.5f, "Light under the branch also brings the old thorns. Put it further left, or take it back in the air."),
            At("6 Three pools", 92f, 0.5f, "Climb up. On the second pool the circle starts to shrink."),
            At("7 Second pool", 101f, 5.5f, "Get past the wood, take the light, put it down again, climb. Be quick."),
            At("8 Broken root", 113f, 10.5f, "Needs 3 seeds. Press E at the root. When the ending is over, press N or B to leave."),
        };
    }

    private static MechanicsTest.Station At(string title, float x, float groundTop, string hint)
    {
        return new MechanicsTest.Station { title = title, hint = hint, spawn = new Vector2(x, groundTop + 0.6f) };
    }

    // ---------- Pieces ----------

    private static GameObject MakePlayer()
    {
        var player = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(PlayerPath));
        player.transform.position = new Vector3(9.5f, 1.1f, 0f);
        Level4Prefabs.Set(player.GetComponent<PlayerLight>(), "orbPrefab", AssetDatabase.LoadAssetAtPath<LightOrb>(OrbPath));
        player.AddComponent<PlayerReflection>(); // Only on this copy, not in the prefab
        return player;
    }

    private static void MakeCamera(Transform target)
    {
        var go = new GameObject("Main Camera") { tag = "MainCamera" };
        var cam = go.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 8f; // Wide enough for the reflections
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.78f, 0.82f, 0.8f);
        go.transform.position = new Vector3(9.5f, 1.1f, -10f);
        go.AddComponent<AudioListener>();
        var follow = go.AddComponent<CameraFollow>();
        follow.target = target;
        follow.offset = new Vector3(0f, 0f, -10f);
    }

    private static GameObject Make(string name, float left, float bottom, float right, float top)
    {
        var go = new GameObject(name);
        go.transform.position = new Vector3((left + right) / 2f, (bottom + top) / 2f, 0f);
        return go;
    }

    private static void Block(string name, float left, float bottom, float right, float top)
    {
        var go = Make(name, left, bottom, right, top);
        go.layer = LayerMask.NameToLayer("Ground");
        go.transform.localScale = new Vector3(right - left, top - bottom, 1f);
        Look(go, Stone, 0);
        var box = go.AddComponent<BoxCollider2D>();
        box.size = Vector2.one;
        box.sharedMaterial = slippery;
    }

    private static void Look(GameObject go, Color color, int order)
    {
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = square;
        sr.color = color;
        sr.sortingOrder = order;
    }

    private static void Water(float left, float bottom, float right, float top, float shrinkTime)
    {
        var go = Level4Prefabs.Place("WaterPool", new Vector3((left + right) / 2f, (bottom + top) / 2f, 0f));
        Level4Prefabs.Set(go.GetComponent<WaterSurface>(), "size", new Vector2(right - left, top - bottom));
        Level4Prefabs.Set(go.GetComponent<WaterSurface>(), "shrinkTime", shrinkTime);
    }

    private static void Thing(string prefab, float left, float bottom, float right, float top)
    {
        var go = Level4Prefabs.Place(prefab, new Vector3((left + right) / 2f, (bottom + top) / 2f, 0f));
        Level4Prefabs.Set(go.GetComponent<TimeThing>(), "size", new Vector2(right - left, top - bottom));
    }

    private static void Checkpoint(float x, float groundTop)
    {
        var go = Make("Checkpoint", x - 0.5f, groundTop - 0.4f, x + 0.5f, groundTop + 1.6f);
        go.tag = "Checkpoint";
        var box = go.AddComponent<BoxCollider2D>();
        box.size = new Vector2(1f, 2f);
        box.isTrigger = true;
    }

    private static void Seed(float x, float y)
    {
        var seed = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(SeedPath));
        seed.transform.position = new Vector3(x, y, 0f);
    }
}
