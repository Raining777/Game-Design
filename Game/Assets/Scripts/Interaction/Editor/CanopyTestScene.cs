using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Builds Level 5 (canopy dawn) from the Level 5 prefabs, with the positions from docs/19-level04-05-checklist.md.
// Menu: Tools > Passing Light > Build Level 5 Canopy Test
public static class CanopyTestScene
{
    private const string ScenePath = "Assets/Scenes/Sandbox/Sandbox_C_Canopy.unity";
    private const string PlayerPath = "Assets/Prefabs/Player/Player.prefab";
    private const string OrbPath = "Assets/Prefabs/Interaction/LightOrb.prefab";
    private const string SeedPath = "Assets/Prefabs/Interaction/Seed.prefab";
    private const string SquareGuid = "311925a002f4447b3a28927169b83ea6"; // Unity's built-in 2D square

    [MenuItem("Tools/Passing Light/Build Level 5 Canopy Test")]
    public static void Build()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) != null &&
            !EditorUtility.DisplayDialog("Level 5 canopy test", "The scene already exists. Build it again and lose your changes to it?", "Rebuild", "Cancel"))
            return;

        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        var player = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(PlayerPath));
        player.transform.position = new Vector3(4f, 0.6f, 0f);
        Level4Prefabs.Set(player.GetComponent<PlayerLight>(), "orbPrefab", AssetDatabase.LoadAssetAtPath<LightOrb>(OrbPath));
        player.AddComponent<SkyFlight>(); // Only on this copy, not in the prefab
        player.AddComponent<FireflyTail>();
        MakeCamera(player.transform);
        new GameObject("Level Progress").AddComponent<LevelProgress>();

        // Ground, clouds and the edges of the sky
        Block("Swamp", 12f, -2f, 28f, 4f, true);
        Block("Edge Left", -3f, 38f, 2f, 84f, false);
        Block("Edge Right", 133f, 38f, 2f, 84f, false);
        Block("Edge Top", 65f, 81f, 138f, 2f, false);
        var clouds = Level5Prefabs.Place("CloudSea", new Vector3(79f, 0f, 0f));
        Level4Prefabs.Set(clouds.GetComponent<CloudSea>(), "size", new Vector2(106f, 6f));

        Branch(33.5f, 31.5f, 7f);
        Branch(24.5f, 17.5f, 9f);
        Branch(61.5f, 19.5f, 11f);
        Branch(89f, 14.5f, 10f);
        Branch(112.5f, 42.5f, 9f);

        // Part 1: learn to draw a circle
        Level5Prefabs.Place("SkyFlowerSmall", new Vector3(10f, 13f, 0f));
        Level5Prefabs.Place("SkyFlowerSmall", new Vector3(18f, 25f, 0f));

        // Part 2: three medium flowers in any order
        Flower("SkyFlowerMedium", 44f, 36f, 47.8f, 38.5f, null);
        Thorns(48f, 27.8f, 3f, 25f); Thorns(50.6f, 27.6f, 3f, -25f); Thorns(53.4f, 27.6f, 3f, 25f);
        Flower("SkyFlowerMedium", 62f, 33f, 62f, 33f, ThornRing(62f, 33f));
        Flower("SkyFlowerMedium", 78f, 22f, 81.7f, 24.5f, null);

        // Part 3: up through the narrow way to the sunrise
        Thorns(81f, 34.8f, 11f, 84f);
        Thorns(87.3f, 34.2f, 11f, 84f);
        Level5Prefabs.Place("SkyFlowerLarge", new Vector3(97f, 42f, 0f));
        Level5Prefabs.Place("CanopyBud", new Vector3(116f, 64f, 0f));

        MakeStations();
        EditorSceneManager.SaveScene(scene, ScenePath);
        Debug.Log("Level 5 canopy test saved to " + ScenePath);
    }

    private static void MakeStations()
    {
        var test = new GameObject("Mechanics Test").AddComponent<MechanicsTest>();
        test.stations = new[]
        {
            At("1 First circles", 4f, 0.6f, "Jump to take off. Hold an arrow key to turn that way; she never stops by herself. F changes the flight. Fly around the flower until the yellow line closes."),
            At("2 Medium flower", 33.5f, 32.5f, "Needs a tail of about 18 tiles (press T if yours is shorter). The seed appears when the flower wakes."),
            At("3 Thorn ring", 53f, 38f, "Go in through the gap on the upper left and circle close to the flower. Thorns knock fireflies off; fly past to get them back."),
            At("4 Third flower", 70f, 32f, "The last seed."),
            At("5 Narrow way", 84f, 24f, "Fly straight up between the thorns, then circle the large flower."),
            At("6 Canopy bud", 112.5f, 43.5f, "Needs 3 seeds and a long tail (T). Flap with Space on the way up. Close the biggest circle, then press E."),
        };
    }

    private static MechanicsTest.Station At(string title, float x, float y, string hint)
    {
        return new MechanicsTest.Station { title = title, hint = hint, spawn = new Vector2(x, y) };
    }

    // ---------- Pieces ----------

    private static void Flower(string prefab, float x, float y, float seedX, float seedY, List<BloomingThorns> thorns)
    {
        var flower = Level5Prefabs.Place(prefab, new Vector3(x, y, 0f)).GetComponent<SkyFlower>();
        var seed = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(SeedPath));
        seed.transform.position = new Vector3(seedX, seedY, 0f);
        PrefabUtility.RecordPrefabInstancePropertyModifications(seed.transform);
        Level4Prefabs.Set(flower, "seed", seed);
        if (thorns == null) return;

        var so = new SerializedObject(flower);
        var list = so.FindProperty("thorns");
        list.arraySize = thorns.Count;
        for (int i = 0; i < thorns.Count; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = thorns[i];
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    private static BloomingThorns Thorns(float x, float y, float length, float angle)
    {
        var thorns = Level5Prefabs.Place("SkyThorns", new Vector3(x, y, 0f), angle).GetComponent<BloomingThorns>();
        Level4Prefabs.Set(thorns, "size", new Vector2(length, 0.45f));
        return thorns;
    }

    // A ring with a gap on the upper left
    private static List<BloomingThorns> ThornRing(float x, float y)
    {
        const float radius = 5f;
        var ring = new List<BloomingThorns>();
        for (float a = 180f; a <= 460f; a += 20f)
        {
            float rad = a * Mathf.Deg2Rad;
            ring.Add(Thorns(x + Mathf.Cos(rad) * radius, y + Mathf.Sin(rad) * radius, 1.8f, a + 90f));
        }
        return ring;
    }

    private static void Branch(float x, float y, float width)
    {
        var go = Level5Prefabs.Place("SkyBranch", new Vector3(x, y, 0f));
        go.transform.localScale = new Vector3(width, 0.8f, 1f);
        PrefabUtility.RecordPrefabInstancePropertyModifications(go.transform);
    }

    private static void Block(string name, float x, float y, float width, float height, bool visible)
    {
        var go = new GameObject(name) { layer = LayerMask.NameToLayer("Ground") };
        go.transform.position = new Vector3(x, y, 0f);
        go.transform.localScale = new Vector3(width, height, 1f);
        go.AddComponent<BoxCollider2D>().size = Vector2.one;
        if (!visible) return;
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(AssetDatabase.GUIDToAssetPath(SquareGuid));
        sr.color = new Color(0.36f, 0.48f, 0.48f);
    }

    private static void MakeCamera(Transform target)
    {
        var go = new GameObject("Main Camera") { tag = "MainCamera" };
        var cam = go.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 11f; // Wide, so the next flower is in sight
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.55f, 0.6f, 0.72f);
        go.transform.position = new Vector3(4f, 2f, -10f);
        go.AddComponent<AudioListener>();
        var follow = go.AddComponent<CameraFollow>();
        follow.target = target;
        follow.offset = new Vector3(0f, 1f, -10f);
    }
}
