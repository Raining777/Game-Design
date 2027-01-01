using UnityEditor;
using UnityEngine;

// Makes the Level 5 prefabs. A prefab that already exists is never changed, so art added later is safe.
// Menu: Tools > Passing Light > Create Level 5 Prefabs
public static class Level5Prefabs
{
    private const string Parent = "Assets/Prefabs/Interaction";
    private const string Folder = Parent + "/Level05";
    private const string SquareGuid = "311925a002f4447b3a28927169b83ea6"; // Unity's built-in 2D square

    [MenuItem("Tools/Passing Light/Create Level 5 Prefabs")]
    public static void CreateAll()
    {
        if (!AssetDatabase.IsValidFolder(Folder)) AssetDatabase.CreateFolder(Parent, "Level05");
        Flower("SkyFlowerSmall", 3f);
        Flower("SkyFlowerMedium", 5f);
        Flower("SkyFlowerLarge", 8f);
        Bud();
        Thorns();
        if (Load("CloudSea") == null) Save(new GameObject("CloudSea", typeof(CloudSea)));
        Branch();
        AssetDatabase.SaveAssets();
    }

    // Puts a prefab in the open scene, making the prefabs first if needed
    public static GameObject Place(string name, Vector3 position, float angle = 0f)
    {
        var prefab = Load(name);
        if (prefab == null)
        {
            CreateAll();
            prefab = Load(name);
        }
        var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        go.transform.position = position;
        go.transform.rotation = Quaternion.Euler(0f, 0f, angle);
        PrefabUtility.RecordPrefabInstancePropertyModifications(go.transform);
        return go;
    }

    private static string PathOf(string name) { return Folder + "/" + name + ".prefab"; }
    private static GameObject Load(string name) { return AssetDatabase.LoadAssetAtPath<GameObject>(PathOf(name)); }
    private static Sprite Square() { return AssetDatabase.LoadAssetAtPath<Sprite>(AssetDatabase.GUIDToAssetPath(SquareGuid)); }

    private static void Flower(string name, float circle)
    {
        if (Load(name) != null) return;
        var go = new GameObject(name);
        Level4Prefabs.Set(go.AddComponent<SkyFlower>(), "circle", circle);
        Save(go);
    }

    private static void Bud()
    {
        if (Load("CanopyBud") != null) return;
        var go = new GameObject("CanopyBud");
        var reach = go.AddComponent<CircleCollider2D>(); // E works anywhere near the bud
        reach.isTrigger = true;
        reach.radius = 6f;
        var flower = go.AddComponent<SkyFlower>();
        Level4Prefabs.Set(flower, "circle", 10f);
        Level4Prefabs.Set(flower, "needsSeeds", true);
        Level4Prefabs.Set(flower, "throwSpeed", 0f);
        Level4Prefabs.Set(flower, "tailBonus", 0f);

        var visual = new GameObject("Visual"); // The bright heart of the bud
        visual.transform.SetParent(go.transform, false);
        visual.transform.localRotation = Quaternion.Euler(0f, 0f, 45f);
        visual.transform.localScale = new Vector3(1.2f, 1.2f, 1f);
        var sr = visual.AddComponent<SpriteRenderer>();
        sr.sprite = Square();
        sr.sortingOrder = 3;
        var bud = go.AddComponent<CanopyBud>();
        Level4Prefabs.Set(bud, "visual", sr);
        Level4Prefabs.Set(bud, "sleepColor", new Color(0.75f, 0.55f, 0.3f));
        Level4Prefabs.Set(bud, "awakeColor", new Color(1f, 0.95f, 0.7f));
        Save(go);
    }

    private static void Thorns()
    {
        if (Load("SkyThorns") != null) return;
        var go = new GameObject("SkyThorns");
        var look = go.AddComponent<BloomingThorns>();
        Level4Prefabs.Set(look, "sprite", Square());
        Level4Prefabs.Set(look, "size", new Vector2(3f, 0.45f));
        Level4Prefabs.Set(look, "color", new Color(0.78f, 0.2f, 0.28f));
        go.AddComponent<SkyThorns>();
        Save(go);
    }

    // Can be flown through from below and landed on from above
    private static void Branch()
    {
        if (Load("SkyBranch") != null) return;
        var go = new GameObject("SkyBranch");
        go.layer = LayerMask.NameToLayer("Ground");
        go.transform.localScale = new Vector3(8f, 0.8f, 1f);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = Square();
        sr.color = new Color(0.5f, 0.38f, 0.25f);
        var box = go.AddComponent<BoxCollider2D>();
        box.size = Vector2.one;
        box.usedByEffector = true;
        go.AddComponent<PlatformEffector2D>().surfaceArc = 160f;
        Save(go);
    }

    private static void Save(GameObject go)
    {
        PrefabUtility.SaveAsPrefabAsset(go, PathOf(go.name));
        Object.DestroyImmediate(go);
    }
}
