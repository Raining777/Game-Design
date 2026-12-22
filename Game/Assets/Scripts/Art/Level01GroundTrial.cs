using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace PassingLight
{
    // Trial look for Level 1: E's painted forest and turf, thicker tree ledges and a calmer bridge.
    // Art only. Runs after ChapterScenery; set Enabled to false (or delete this file) to go back.
    [DefaultExecutionOrder(600)]
    public sealed class Level01GroundTrial : MonoBehaviour
    {
        const bool Enabled = true;
        const float LedgePpu = 128f, LedgePad = .45f;     // Empty rows above the walking line, in units.
        const float WallLeft = 780f;                      // Where the wall picture starts on Terrain_Level01_05, in pixels.

        readonly List<SpriteRenderer> turf = new List<SpriteRenderer>();
        readonly List<(Renderer art, Material before, Material after)> swaps = new List<(Renderer, Material, Material)>();
        readonly List<Renderer> covered = new List<Renderer>();
        readonly List<Renderer> added = new List<Renderer>();
        readonly List<SpriteRenderer> trees = new List<SpriteRenderer>();  // E's trees and bell branches.
        readonly List<Object> owned = new List<Object>();
        Material outside, inside, bridge, wood, oldOutside, oldInside;
        SpriteRenderer backdrop, wall, hill;
        readonly SpriteRenderer[] wings = new SpriteRenderer[2];   // The forest mirrored past both ends.
        Sprite forest, oldBackdrop;                       // E's painting, and what ChapterScenery puts over it.
        Material forestPaint, oldBackdropPaint;
        readonly List<(ParticleSystemRenderer fog, int before)> fogs = new List<(ParticleSystemRenderer, int)>();
        readonly List<Renderer> buried = new List<Renderer>();   // Cave wall that pokes out beside the solid ground.
        bool showNew = true;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Register()
        {
            SceneManager.sceneLoaded -= Install;
            SceneManager.sceneLoaded += Install;
        }

        static void Install(Scene scene, LoadSceneMode mode)
        {
            if (!Enabled || scene.name != "Level01") return;
            var root = new GameObject("Level01 ground trial");
            SceneManager.MoveGameObjectToScene(root, scene);
            root.AddComponent<Level01GroundTrial>();
        }

        // Runs while the scene loads, before ChapterScenery swaps the backdrop sprite.
        void Awake()
        {
            foreach (var s in FindObjectsOfType<SpriteRenderer>())
                if (s.name == "BG_Level01_Forest") { backdrop = s; forest = s.sprite; }
        }

        void Start()
        {
            var shader = Resources.Load<Shader>("Level01Trial/Level01Paint");
            if (!shader) { enabled = false; return; }
            outside = Paint(shader);
            outside.SetColor("_Paper", new Color(.62f, .73f, .47f));
            outside.SetFloat("_Keep", .24f);
            bridge = Paint(shader);                       // A touch deeper, so the crossing stays easy to read.
            Calm(bridge);
            inside = Paint(shader);                       // Same turf, seen from inside the cave.
            inside.SetColor("_Shade", new Color(.06f, .11f, .15f));
            inside.SetColor("_Paper", new Color(.42f, .60f, .58f));
            inside.SetFloat("_Keep", .1f);
            wood = Paint(shader);
            wood.SetColor("_Shade", new Color(.11f, .20f, .17f));
            wood.SetColor("_Paper", new Color(.68f, .75f, .50f));
            wood.SetFloat("_Keep", .5f);

            foreach (var s in FindObjectsOfType<SpriteRenderer>())
            {
                if (!s.sprite) continue;
                if (s.name.StartsWith("Terrain_Level01_") || s.name.StartsWith("Level01_CaveFill")) turf.Add(s);
            }
            if (turf.Count > 0) oldOutside = turf[0].sharedMaterial;
            if (backdrop)
            {
                oldBackdrop = backdrop.sprite;
                oldBackdropPaint = backdrop.sharedMaterial;
                forestPaint = Paint(shader);              // Lift the shadows into mist, so the path stands out.
                forestPaint.SetColor("_Shade", new Color(.17f, .30f, .29f));
                forestPaint.SetColor("_Paper", new Color(.74f, .86f, .74f));
                forestPaint.SetFloat("_Keep", .5f);
                for (int i = 0; i < 2; i++)
                {
                    wings[i] = new GameObject("Forest wing").AddComponent<SpriteRenderer>();
                    wings[i].transform.SetParent(backdrop.transform, false);
                    wings[i].flipX = true;
                }
            }
            FindBridges(shader);
            FindTrees();
            FindLedges();
            FindSeams();
            Show(true);
        }

        Material Paint(Shader shader, Texture art = null)
        {
            var m = new Material(shader);
            if (art) m.mainTexture = art;
            owned.Add(m);
            return m;
        }

        static void Calm(Material m)
        {
            m.SetColor("_Shade", new Color(.07f, .17f, .10f));
            m.SetColor("_Paper", new Color(.66f, .76f, .36f));
            m.SetFloat("_Keep", .38f);
        }

        void FindBridges(Shader shader)
        {
            foreach (var vine in FindObjectsOfType<LivingVineBridge>())
                foreach (var r in vine.transform.parent.GetComponentsInChildren<Renderer>(true))
                {
                    if (r is SpriteRenderer s)
                    {
                        if (s.sprite && s.sprite.name != "Square" && s.sprite.name != "SoftCircle") swaps.Add((r, r.sharedMaterial, bridge));
                    }
                    else if (r.name == "Living canopy")
                    {
                        var brushed = Resources.Load<Shader>("Level01Trial/VineDeck");
                        var deck = Paint(brushed ? brushed : shader, r.sharedMaterial.mainTexture);
                        var flat = turf.Find(t => t.name.StartsWith("Terrain_Level01_04"));
                        if (!brushed) Calm(deck);
                        else if (flat) deck.SetTexture("_Turf", flat.sprite.texture);
                        swaps.Add((r, r.sharedMaterial, deck));
                    }
                }
        }

        // With E's forest behind them, her own trees fit better than the replacements.
        void FindTrees()
        {
            foreach (var s in FindObjectsOfType<SpriteRenderer>())
            {
                if (!s.sprite || !s.enabled) continue;
                if (s.name.StartsWith("Tree_Level01_") || s.name.StartsWith("BellBranch_"))
                {
                    trees.Add(s);
                    swaps.Add((s, s.sharedMaterial, wood));
                }
            }
            var scenery = GameObject.Find("Chapter scenery");
            if (!scenery || trees.Count == 0) return;
            foreach (Transform t in scenery.transform)
            {
                var r = t.GetComponent<Renderer>();
                if (!r || r.bounds.max.y < 1f) continue;      // Leave everything in the cave alone.
                bool leaf = t.name.StartsWith("Branch") && r.sortingOrder == -1;
                if (t.name == "Object_16" || t.name == "Object_19" || t.name == "Willow limb" || leaf) covered.Add(r);
            }
        }

        void FindLedges()
        {
            var scenery = GameObject.Find("Chapter scenery");
            foreach (var box in FindObjectsOfType<BoxCollider2D>())
            {
                if (!box.name.StartsWith("HighLedge_Seed")) continue;
                Bounds b = box.bounds;
                bool first = box.name.StartsWith("HighLedge_Seed2");
                // E's trees already carry a mossy branch at this height.
                if (trees.Count == 0) AddLedge(b, first);

                if (!scenery) continue;
                foreach (Transform t in scenery.transform)
                {
                    var r = t.GetComponent<Renderer>();
                    if (!r || r.bounds.min.x < b.min.x - .1f || r.bounds.max.x > b.max.x + .1f ||
                        r.bounds.max.y > b.max.y + .3f || r.bounds.min.y < b.min.y - 1.2f) continue;
                    if (t.name.StartsWith("Tile_1")) covered.Add(r);   // Thin plank and stray fern.
                }
            }
        }

        void FindSeams()
        {
            // Fog in front of the hills is cut off by the patch that covers the cave, so keep it behind them.
            foreach (var p in FindObjectsOfType<ParticleSystemRenderer>())
                if (p.name == "Pit2_Mist" || p.name.StartsWith("Mist ")) fogs.Add((p, p.sortingOrder));

            foreach (var s in FindObjectsOfType<SpriteRenderer>())
            {
                Bounds b = s.bounds;
                if (b.center.x > 64f && b.center.x < 66.5f && b.size.x < 4f && b.max.y < -2f && s.sortingOrder >= 0 && s.sortingOrder < 5 && !s.forceRenderingOff) buried.Add(s);
            }

            // Overlap the patch a little, so no hairline shows where it meets the hill.
            foreach (var t in turf)
                if (t.name.StartsWith("Level01_CaveFill_04")) t.transform.localScale = Vector3.Scale(t.transform.localScale, new Vector3(1.006f, 1.012f, 1));

            // Soft turf over the hard edges of the wall above the cave mouth.
            var art = LoadSprite("Level01_Trial_Wall");
            hill = turf.Find(t => t.name.StartsWith("Terrain_Level01_05"));
            if (!art || !hill) return;
            wall = new GameObject("Turf wall").AddComponent<SpriteRenderer>();
            wall.transform.SetParent(transform, false);
            wall.sprite = art;
            wall.sortingOrder = hill.sortingOrder;
            wall.sharedMaterial = hill.sharedMaterial;
            Bounds area = hill.bounds;
            float unit = area.size.x / hill.sprite.rect.width;     // World units per pixel of the hill picture.
            float scale = unit * LedgePpu;
            wall.transform.localScale = new Vector3(scale, scale, 1);
            wall.transform.position = new Vector3(area.min.x + (WallLeft + art.rect.width / 2) * unit,
                area.max.y - art.rect.height / 2 * unit, hill.transform.position.z - .01f);
            added.Add(wall);
        }

        void AddLedge(Bounds b, bool first)
        {
            var art = LoadSprite("Level01_Trial_Ledge" + (first ? "A" : "B"));
            if (!art) return;

            var ledge = new GameObject("Turf ledge").AddComponent<SpriteRenderer>();
            ledge.transform.SetParent(transform, false);
            ledge.sprite = art;
            ledge.sortingOrder = 1;
            ledge.sharedMaterial = outside;
            float scale = b.size.x / art.bounds.size.x, tall = art.bounds.size.y * scale;
            ledge.transform.localScale = new Vector3(scale, scale, 1);
            ledge.transform.position = new Vector3(b.center.x, b.max.y + LedgePad * scale + .03f - tall / 2, 0);
            added.Add(ledge);
        }

        Sprite LoadSprite(string key)
        {
            var tex = Resources.Load<Texture2D>("Level01Trial/" + key);
            if (!tex) return null;
            var s = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), Vector2.one * .5f, LedgePpu, 0, SpriteMeshType.FullRect);
            owned.Add(s);
            return s;
        }

        void Show(bool on)
        {
            showNew = on;
            foreach (var s in swaps) if (s.art) s.art.sharedMaterial = on ? s.after : s.before;
            if (backdrop)
            {
                backdrop.sprite = on ? forest : oldBackdrop;
                backdrop.sharedMaterial = on ? forestPaint : oldBackdropPaint;
                backdrop.sortingOrder = on ? -5 : -3;
            }
            foreach (var c in covered) if (c) c.enabled = !on;
            foreach (var a in added) a.enabled = on;
            foreach (var f in fogs) if (f.fog) f.fog.sortingOrder = on ? -3 : f.before;
            foreach (var b in buried) if (b) b.forceRenderingOff = on;
            foreach (var t in trees) if (t) t.forceRenderingOff = !on;
            foreach (var t in turf)
                if (t && !on) t.sharedMaterial = t.sharedMaterial == inside && oldInside ? oldInside : oldOutside;
        }

#if UNITY_EDITOR
        // Editor only: F8 switches between the new and the old look.
        void OnGUI()
        {
            var e = Event.current;
            if (e.type == EventType.KeyDown && e.keyCode == KeyCode.F8) Show(!showNew);
        }
#endif

        // The picture may end inside a wide view. Its mirror image carries on from the same edge.
        void SpreadForest()
        {
            if (!backdrop || !backdrop.sprite) return;
            float step = backdrop.sprite.bounds.size.x - .02f;
            for (int i = 0; i < 2; i++)
            {
                var w = wings[i];
                if (!w) continue;
                w.transform.localPosition = new Vector3(i == 0 ? -step : step, 0, .01f);
                w.sprite = backdrop.sprite;
                w.sharedMaterial = backdrop.sharedMaterial;
                w.color = backdrop.color;
                w.sortingOrder = backdrop.sortingOrder;
                w.enabled = backdrop.enabled;
                w.forceRenderingOff = backdrop.forceRenderingOff;
            }
        }

        void LateUpdate()
        {
            SpreadForest();
            if (!showNew) return;
            // ChapterScenery hides the forest while the player is underground.
            bool underground = backdrop && backdrop.forceRenderingOff;
            foreach (var a in added) if (a != wall) a.forceRenderingOff = underground;
            foreach (var b in buried) if (b) b.forceRenderingOff = !underground;
            foreach (var t in trees) if (t) t.forceRenderingOff = underground;
            // ChapterScenery hands out a different material on each side of the cave mouth.
            foreach (var t in turf)
            {
                if (!t) continue;
                var m = t.sharedMaterial;
                if (m == outside || m == inside) continue;
                if (m != oldOutside) oldInside = m;
                t.sharedMaterial = m == oldOutside ? outside : inside;
            }
            if (wall) wall.sharedMaterial = hill.sharedMaterial;
        }

        void OnDestroy()
        {
            foreach (var o in owned) if (o) Destroy(o);
        }
    }
}
