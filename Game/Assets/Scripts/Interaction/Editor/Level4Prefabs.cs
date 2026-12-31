using System.IO;
using UnityEditor;
using UnityEngine;

// Makes the Level 4 prefabs. A prefab that already exists is never changed, so art added later is safe.
// Menu: Tools > Passing Light > Create Level 4 Prefabs
public static class Level4Prefabs
{
    private const string Folder = "Assets/Prefabs/Interaction/Level04";
    private const string SlipperyPath = "Assets/Scenes/Sandbox/Sandbox_D_TerrainNoFriction.physicsMaterial2D";
    private const string SquareGuid = "311925a002f4447b3a28927169b83ea6"; // Unity's built-in 2D square

    private static readonly Color PastColor = new Color(0.35f, 0.75f, 0.68f);
    private static readonly Color WoodColor = new Color(0.45f, 0.32f, 0.2f);
    private static readonly Color ThornColor = new Color(0.78f, 0.2f, 0.28f);

    [MenuItem("Tools/Passing Light/Create Level 4 Prefabs")]
    public static void CreateAll()
    {
        if (!AssetDatabase.IsValidFolder(Folder)) AssetDatabase.CreateFolder(Path.GetDirectoryName(Folder).Replace('\\', '/'), Path.GetFileName(Folder));

        Thing("OldBridge", TimeThing.Era.Past, false, new Vector2(11f, 0.4f), PastColor);
        Thing("OldBranch", TimeThing.Era.Past, false, new Vector2(3f, 0.4f), PastColor);
        Thing("OldDoor", TimeThing.Era.Past, false, new Vector2(1f, 5.5f), PastColor);
        Thing("DeadWood", TimeThing.Era.Present, false, new Vector2(1f, 6f), WoodColor);
        Thing("ThornsPresent", TimeThing.Era.Present, true, new Vector2(3.4f, 4.7f), ThornColor);
        Thing("ThornsPast", TimeThing.Era.Past, true, new Vector2(3f, 1f), ThornColor);
        Water();
        Light();
        Root();
        RootThorns();
        Fog();
        AssetDatabase.SaveAssets();
    }

    // Puts a prefab in the open scene, making the prefabs first if needed
    public static GameObject Place(string name, Vector3 position)
    {
        var prefab = Load(name);
        if (prefab == null)
        {
            CreateAll();
            prefab = Load(name);
        }
        var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        go.transform.position = position;
        PrefabUtility.RecordPrefabInstancePropertyModifications(go.transform);
        return go;
    }

    private static string PathOf(string name) { return Folder + "/" + name + ".prefab"; }
    private static GameObject Load(string name) { return AssetDatabase.LoadAssetAtPath<GameObject>(PathOf(name)); }
    private static Sprite Square() { return AssetDatabase.LoadAssetAtPath<Sprite>(AssetDatabase.GUIDToAssetPath(SquareGuid)); }

    private static void Thing(string name, TimeThing.Era era, bool thorns, Vector2 size, Color color)
    {
        if (Load(name) != null) return;
        var go = new GameObject(name);
        if (thorns) go.tag = "Hazard";
        else go.layer = LayerMask.NameToLayer("Ground");
        var thing = go.AddComponent<TimeThing>();
        Set(thing, "belongsTo", (int)era);
        Set(thing, "size", size);
        Set(thing, "thorns", thorns);
        Set(thing, "surface", AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>(SlipperyPath));
        Set(thing, "sprite", Square());
        Set(thing, "color", color);
        Save(go);
    }

    private static void Water()
    {
        if (Load("WaterPool") != null) return;
        var go = new GameObject("WaterPool");
        var water = go.AddComponent<WaterSurface>(); // Brings its own box collider
        Set(water, "sprite", Square());
        Save(go);
    }

    private static void Light()
    {
        if (Load("WaterLight") != null) return;
        var go = new GameObject("WaterLight");
        var light = go.AddComponent<WaterLight>();
        Set(light, "sleepColor", new Color(1f, 0.85f, 0.45f, 0f)); // Invisible until lit
        Set(light, "awakeColor", new Color(1f, 0.85f, 0.45f, 1f));
        Save(go);
    }

    private static void Root()
    {
        if (Load("BrokenRoot") != null) return;
        var go = new GameObject("BrokenRoot"); // Its pivot is on the ground
        var box = go.AddComponent<BoxCollider2D>();
        box.isTrigger = true;
        box.size = new Vector2(2f, 2f);
        box.offset = new Vector2(0f, 1f);

        var visual = new GameObject("Visual");
        visual.transform.SetParent(go.transform, false);
        visual.transform.localPosition = new Vector3(0f, 2.5f, 0f);
        visual.transform.localScale = new Vector3(2f, 5f, 1f);
        var sr = visual.AddComponent<SpriteRenderer>();
        sr.sprite = Square();
        sr.sortingOrder = -2;

        var root = go.AddComponent<BrokenRoot>();
        Set(root, "visual", sr);
        Set(root, "sleepColor", new Color(0.24f, 0.18f, 0.16f));
        Set(root, "awakeColor", new Color(1f, 0.85f, 0.5f));
        Save(go);
    }

    private static void RootThorns()
    {
        if (Load("RootThorns") != null) return;
        var go = new GameObject("RootThorns");
        Set(go.AddComponent<BloomingThorns>(), "sprite", Square());
        Save(go);
    }

    private static void Fog()
    {
        if (Load("SwampFog") != null) return;
        var go = new GameObject("SwampFog");
        go.AddComponent<SwampFog>();
        Save(go);
    }

    private static void Save(GameObject go)
    {
        PrefabUtility.SaveAsPrefabAsset(go, PathOf(go.name));
        Object.DestroyImmediate(go);
    }

    // Changes one Inspector value; on a prefab instance it is kept as an override
    public static void Set(Component target, string field, object value)
    {
        var so = new SerializedObject(target);
        var p = so.FindProperty(field);
        if (p == null) { Debug.LogError(target.GetType().Name + " has no field " + field); return; }
        if (value is float) p.floatValue = (float)value;
        else if (value is int) p.enumValueIndex = (int)value;
        else if (value is bool) p.boolValue = (bool)value;
        else if (value is Color) p.colorValue = (Color)value;
        else if (value is Vector2) p.vector2Value = (Vector2)value;
        else p.objectReferenceValue = (Object)value;
        so.ApplyModifiedPropertiesWithoutUndo();
    }
}
