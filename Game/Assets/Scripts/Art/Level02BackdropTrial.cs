using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace PassingLight
{
    // Trial backdrop for Level 2. Runs after ChapterScenery and only covers the old look,
    // so setting Enabled to false (or deleting this file) brings the old one back.
    [DefaultExecutionOrder(600)]
    public sealed class Level02BackdropTrial : MonoBehaviour
    {
        const bool Enabled = true;

        // Far layer
        const float FarHeight = 1.18f;                                // Times the screen height.
        static readonly Vector2 CamMin = new Vector2(-4.5f, 2f);
        static readonly Vector2 CamMax = new Vector2(112f, 21f);

        // Coral layer
        const float MidHeight = 7f;                                   // World units, without the soft base under the rocks.
        const float MidArtRows = 732f;                                // Picture rows above that base.
        const float MidDrift = .35f;                                  // 0 = fixed on screen, 1 = moves with the ground.
        const float MidSink = .4f;                                    // How far the base sits below the floor line (y = 0).
        static readonly Color MidTint = new Color(.66f, .84f, .86f, 1f);

        // Muted mossy ground cut from E's reef rock. Spans past both ends of the level.
        static readonly Color GroundTint = new Color(.92f, .97f, 1f, 1f);
        const float GroundLeft = -40f, GroundRight = 135f, GroundBottom = -14f;

        static readonly Color CliffTint = new Color(.7f, .8f, .86f, 1f);
        static readonly Color RockTint = new Color(.92f, .97f, 1f, 1f);

        Camera lens;
        readonly List<(SpriteRenderer rock, Material material, Color color)> rocks =
            new List<(SpriteRenderer, Material, Color)>();
        // Checkpoint glows: the soft circle has a faint square edge, so feather it.
        readonly List<(SpriteRenderer glow, Material material)> glows = new List<(SpriteRenderer, Material)>();
        readonly List<Renderer> covered = new List<Renderer>();       // Hidden while the new look is on.
        readonly List<Renderer> added = new List<Renderer>();         // Shown while the new look is on.
        readonly List<Sprite> ledgeArt = new List<Sprite>();
        static readonly float[] LedgeWidths = { 3f, 5.25f, 15.5f };
        const float LedgePpu = 128f, LedgePad = .2f;                  // Empty rows above the walking line, in units.
        readonly List<Renderer> restored = new List<Renderer>();      // E's jellyfish and seaweed, hidden by ChapterScenery.
        Material plain, feather, ground;
        Mesh groundMesh;
        SpriteRenderer old, far;
        readonly SpriteRenderer[] mid = new SpriteRenderer[5];
        Sprite farArt, midArt;
        bool showNew = true;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Register()
        {
            SceneManager.sceneLoaded -= Install;
            SceneManager.sceneLoaded += Install;
        }

        static void Install(Scene scene, LoadSceneMode mode)
        {
            if (!Enabled || scene.name != "Level02") return;
            var root = new GameObject("Level02 backdrop trial");
            SceneManager.MoveGameObjectToScene(root, scene);
            root.AddComponent<Level02BackdropTrial>();
        }

        void Start()
        {
            lens = Camera.main;
            farArt = Load("Level02_Trial_Far");
            midArt = Load("Level02_Trial_Mid");
            foreach (var s in FindObjectsOfType<SpriteRenderer>())
            {
                if (s.name.StartsWith("BG_Level02_CoralWash")) old = s;
                if (s.sprite && s.sprite.name == "CrabReef_Moss_v1") rocks.Add((s, s.sharedMaterial, s.color));
            }
            if (!lens || !farArt || !midArt) { enabled = false; return; }

            far = Layer("Far", farArt, -8, Color.white);
            for (int i = 0; i < mid.Length; i++) mid[i] = Layer("Coral " + i, midArt, -7, MidTint);
            FindGround();
            FindTerrain();
            FindDecor();
            FindGlows();
            Show(true);
        }

        void FindGround()
        {
            var wash = Resources.Load<Shader>("Level02Trial/Level02Sprite");
            plain = new Material(wash ? wash : Shader.Find("Sprites/Default"));
            var shader = Resources.Load<Shader>("Level02Trial/Level02Ground");
            var top = Resources.Load<Texture2D>("Level02Trial/Level02_Trial_GroundTop");
            var rock = Resources.Load<Texture2D>("Level02Trial/Level02_Trial_GroundRock");
            if (!shader || !top || !rock) return;
            foreach (var floor in FindObjectsOfType<MeshRenderer>())
            {
                if (!floor.sharedMaterial || floor.sharedMaterial.shader.name != "Passing Light/Seabed Pebbles") continue;
                ground = new Material(shader);
                ground.SetTexture("_MainTex", top);
                ground.SetTexture("_Rock", rock);
                ground.SetVector("_Banks", floor.sharedMaterial.GetVector("_Banks"));
                ground.SetVector("_Heights", floor.sharedMaterial.GetVector("_Heights"));
                ground.SetColor("_Tint", GroundTint);
                groundMesh = new Mesh();
                groundMesh.vertices = new[] { new Vector3(GroundLeft, GroundBottom), new Vector3(GroundLeft, 1.5f),
                    new Vector3(GroundRight, 1.5f), new Vector3(GroundRight, GroundBottom) };
                groundMesh.triangles = new[] { 0, 1, 2, 0, 2, 3 };
                groundMesh.RecalculateBounds();
                var go = new GameObject("Ground");
                go.transform.SetParent(transform, false);
                go.transform.position = new Vector3(0, 0, floor.transform.position.z);
                go.AddComponent<MeshFilter>().sharedMesh = groundMesh;
                var draw = go.AddComponent<MeshRenderer>();
                draw.sharedMaterial = ground;
                draw.sortingLayerID = floor.sortingLayerID;
                draw.sortingOrder = floor.sortingOrder;
                covered.Add(floor);
                added.Add(draw);
                break;
            }
        }

        // ChapterScenery draws fish over E's background jellyfish and flat strips over her seaweed.
        void FindDecor()
        {
            foreach (var s in FindObjectsOfType<SpriteRenderer>())
            {
                if (!s.sprite) continue;
                var parent = s.transform.parent;
                if (parent && parent.name == "Reef shoal") covered.Add(s);
                else if (s.sprite.name == "Jellyfish" && parent && parent.name == "CoralWash Art") covered.Add(s);
                else if (parent && parent.name == "Chapter scenery" && s.sprite.name.StartsWith("background_seaweed")) covered.Add(s);
                else if (s.name == "SeaweedDecorAnimated") restored.Add(s);
                else if (s.name == "CoralWash Art" && s.sortingOrder == -4 && s.sprite.name.StartsWith("Jelly_") &&
                         !s.GetComponentInParent<Jellyfish>()) restored.Add(s);
            }
        }

        // Art only: colliders stay where they are.
        void FindTerrain()
        {
            var cliff = Load("Level02_Trial_Cliff");
            foreach (var key in new[] { "S", "M", "L" }) ledgeArt.Add(Load("Level02_Trial_Ledge" + key));
            if (!cliff || ledgeArt.Contains(null)) return;
            ledgeArt.Add(cliff);

            foreach (var s in FindObjectsOfType<SpriteRenderer>())
            {
                if (!s.sprite) continue;
                string n = s.name.Split(' ')[0], art = s.sprite.name;
                if (s.transform.parent && s.transform.parent.name == "Chapter scenery")
                {
                    if (art.StartsWith("Tile_1") || art.StartsWith("Object_") || art.StartsWith("Branch") || art == "mossy_sandstone")
                        covered.Add(s);
                    continue;
                }
                if (art != "Square") continue;
                Bounds b = s.bounds;
                if (n.StartsWith("Reef_") || n.StartsWith("Ledge_") || n == "ClamReef")
                {
                    int pick = 0;
                    for (int i = 1; i < LedgeWidths.Length; i++)
                        if (Mathf.Abs(LedgeWidths[i] - b.size.x) < Mathf.Abs(LedgeWidths[pick] - b.size.x)) pick = i;
                    var ledge = Layer("Ledge " + n, ledgeArt[pick], 1, RockTint);
                    ledge.sharedMaterial = plain;
                    float unit = 100f / LedgePpu;
                    ledge.transform.localScale = new Vector3(b.size.x / ledge.sprite.bounds.size.x, unit, 1);
                    float tall = ledge.sprite.bounds.size.y * unit;
                    ledge.transform.position = new Vector3(b.center.x, b.max.y + LedgePad + .03f - tall / 2, 0);
                    added.Add(ledge);
                }
                if (n == "ClamReef") Cliff(cliff, b.min.x, -6f, b.max.y - .3f, -2, false);
                if (n == "Wall_RightBound")
                {
                    float mid = b.center.y;
                    Cliff(cliff, b.min.x, b.min.y, mid, 0, false);
                    Cliff(cliff, b.min.x, mid, b.max.y, 0, true);
                }
            }
        }

        void Cliff(Sprite art, float left, float bottom, float top, int order, bool flip)
        {
            var s = Layer("Cliff", art, order, CliffTint);
            s.sharedMaterial = plain;
            float scale = (top - bottom) / art.bounds.size.y;
            s.transform.localScale = new Vector3(scale, scale, 1);
            s.transform.position = new Vector3(left + art.bounds.size.x * scale / 2, (top + bottom) / 2, 0);
            s.flipY = flip;
            added.Add(s);
        }

        void FindGlows()
        {
            feather = new Material(Resources.Load<Shader>("Grove/CanopyTint"));
            feather.SetColor("_Dark", Color.white);
            feather.SetColor("_Light", Color.white);
            feather.SetFloat("_Feather", 1);
            foreach (var s in FindObjectsOfType<SpriteRenderer>(true))
                if (s.sprite && s.sprite.name == "SoftCircle" && s.GetComponentInParent<CheckpointNotifier>(true))
                    glows.Add((s, s.sharedMaterial));
        }

        static Sprite Load(string key)
        {
            var tex = Resources.Load<Texture2D>("Level02Trial/" + key);
            if (!tex) return null;
            tex.wrapMode = TextureWrapMode.Clamp;
            return Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), Vector2.one * .5f, 100, 0, SpriteMeshType.FullRect);
        }

        SpriteRenderer Layer(string label, Sprite art, int order, Color tint)
        {
            var s = new GameObject(label).AddComponent<SpriteRenderer>();
            s.transform.SetParent(transform, false);
            s.sprite = art;
            s.sortingOrder = order;
            s.color = tint;
            return s;
        }

        void Show(bool on)
        {
            showNew = on;
            if (old) old.forceRenderingOff = on;
            far.enabled = on;
            foreach (var s in mid) s.enabled = on;
            foreach (var j in restored) if (j) j.forceRenderingOff = !on;
            foreach (var c in covered) if (c) c.forceRenderingOff = on;
            foreach (var a in added) a.enabled = on;
            foreach (var g in glows) if (g.glow) g.glow.sharedMaterial = on ? feather : g.material;
            foreach (var r in rocks)
            {
                r.rock.sharedMaterial = on ? plain : r.material;
                r.rock.color = on ? r.color * RockTint : r.color;
            }
        }

#if UNITY_EDITOR
        // Editor only: F8 switches between the new and the old look.
        void OnGUI()
        {
            var e = Event.current;
            if (e.type == EventType.KeyDown && e.keyCode == KeyCode.F8) Show(!showNew);
        }
#endif

        void LateUpdate()
        {
            if (!lens || !far) return;
            Vector2 cam = lens.transform.position;
            float viewH = lens.orthographicSize * 2, viewW = viewH * lens.aspect;

            // Far: one picture stretched over the whole level, so it never repeats.
            Vector2 size = farArt.bounds.size;
            float scale = Mathf.Max(viewH * FarHeight / size.y, viewW * 1.05f / size.x);
            float slackX = size.x * scale - viewW, slackY = size.y * scale - viewH;
            far.transform.localScale = new Vector3(scale, scale, 1);
            far.transform.position = new Vector3(
                cam.x + (.5f - Mathf.InverseLerp(CamMin.x, CamMax.x, cam.x)) * slackX,
                cam.y + (.5f - Mathf.InverseLerp(CamMin.y, CamMax.y, cam.y)) * slackY, 5);

            // Coral: the picture tiles left to right.
            size = midArt.bounds.size;
            scale = MidHeight / (MidArtRows / 100f);
            float w = size.x * scale;
            float origin = cam.x * (1 - MidDrift);
            int first = Mathf.RoundToInt((cam.x - origin) / w) - mid.Length / 2;
            // Follow the floor while it is on screen, then sink more slowly as the player climbs.
            float half = lens.orthographicSize;
            float baseY = -MidSink + Mathf.Max(0, cam.y - half) * (1 - MidDrift);
            for (int i = 0; i < mid.Length; i++)
            {
                int k = first + i;
                mid[i].transform.localScale = new Vector3(scale * 1.0005f, scale, 1); // Hides hairline gaps.
                mid[i].transform.position = new Vector3(origin + k * w, baseY + MidHeight - size.y * scale / 2, 4.9f);
            }
        }

        void OnDestroy()
        {
            if (farArt) Destroy(farArt);
            if (midArt) Destroy(midArt);
            foreach (var a in ledgeArt) if (a) Destroy(a);
            if (plain) Destroy(plain);
            if (feather) Destroy(feather);
            if (ground) Destroy(ground);
            if (groundMesh) Destroy(groundMesh);
        }
    }
}
