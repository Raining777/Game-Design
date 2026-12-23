using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace PassingLight
{
    // Presentation only. Keep authored colliders, scene transforms and interaction state intact.
    [DefaultExecutionOrder(500)]
    public sealed class ChapterScenery : MonoBehaviour
    {
        readonly Dictionary<string, Sprite> pieces = new Dictionary<string, Sprite>();
        readonly List<Material> palettes = new List<Material>();
        SpriteRenderer caveBackdrop, nightGrove, heartwood, trunkShadow;
        MoonlitTerrain moonlitTerrain;
        GroveGrowth growth;
        GroveLandmarks landmarks;
        Waylights waylights;
        const float DoorX = -8.5f;
        Vector2 heartAnchor;
        bool insideTree, sideReady;
        readonly List<(Renderer art, bool interior)> treeLayers = new List<(Renderer, bool)>();
        float caveFillAlpha = 1;
        readonly List<Drift> drifts = new List<Drift>();
        Camera lens;
        int chapter;
        Material stone, moss, wood, haze, turf, grotto;
        readonly List<Transform> leafStreams = new List<Transform>();
        Sprite glow, ring;
        float elapsed;
        readonly List<(Transform bell, Vector3 rest, Vector3 scale, float phase)> jellyfish = new List<(Transform, Vector3, Vector3, float)>();
        // Level 1: E's ground art that sits over the cave/tunnel/shaft. Seen from outside the
        // underground reads as solid ground; swap the entire background when the hero enters either cave volume.
        readonly List<SpriteRenderer> caveFill = new List<SpriteRenderer>();
        readonly List<BoxCollider2D> caveZones = new List<BoxCollider2D>();
        Collider2D hero;
        bool underground;
        readonly List<Renderer> forest = new List<Renderer>();
        readonly List<Mesh> limbs = new List<Mesh>();
        Material willow;
        readonly List<SpriteRenderer> caveWalls = new List<SpriteRenderer>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Register()
        {
            SceneManager.sceneLoaded -= Install;
            SceneManager.sceneLoaded += Install;
        }

        static void Install(Scene scene, LoadSceneMode mode)
        {
            int id = scene.name == "Level01" ? 1 : scene.name == "Level02" ? 2 : scene.name == "Level03" ? 3 : 0;
            if (id == 0) return;
            var root = new GameObject("Chapter scenery");
            SceneManager.MoveGameObjectToScene(root, scene);
            root.AddComponent<ChapterScenery>().chapter = id;
        }

        static Color Ink(string hex)
        {
            ColorUtility.TryParseHtmlString("#" + hex, out Color color);
            return color;
        }

        Material Tint(string dark, string light)
        {
            var mat = new Material(Resources.Load<Shader>("Grove/CanopyTint"));
            mat.SetColor("_Dark", Ink(dark));
            mat.SetColor("_Light", Ink(light));
            palettes.Add(mat);
            return mat;
        }

        Sprite Art(string key)
        {
            if (pieces.TryGetValue(key, out var sprite)) return sprite;
            var tex = Resources.Load<Texture2D>("Grove/" + key);
            var rect = new Rect(0, 0, tex.width, tex.height);
            // The LudicArts ledges include empty margins for placement on a tile grid.
            if (key == "fish_grey_long_a") rect = new Rect(30,43,98,44);
            if (key == "fish_grey_long_b") rect = new Rect(0,43,98,44);
            if (key == "Tile_10") rect = new Rect(84, 0, 172, 148);
            if (key == "Tile_11") rect = new Rect(0, 0, 256, 148);
            if (key == "Tile_12") rect = new Rect(0, 0, 172, 148);
            if (key == "Object_6" || key == "Object_8") rect = new Rect(90, 0, 76, 51);
            if (key == "Object_13" || key == "Object_14") rect = new Rect(6, 0, 244, 96);
            if (key == "Object_2") rect = new Rect(12, 12, 208, 96);
            sprite = Sprite.Create(tex, rect, Vector2.one * .5f, rect.width, 0, SpriteMeshType.FullRect);
            sprite.name = key;
            pieces.Add(key, sprite);
            return sprite;
        }

        SpriteRenderer Place(Sprite art, Vector2 center, float width, float height, int order, Material palette = null)
        {
            var s = new GameObject(art.name).AddComponent<SpriteRenderer>();
            s.transform.SetParent(transform, false);
            s.transform.position = center;
            s.transform.localScale = new Vector3(width / art.bounds.size.x, height / art.bounds.size.y, 1);
            s.sprite = art;
            s.sortingOrder = order;
            if (palette) s.sharedMaterial = palette;
            else if (art == glow) s.sharedMaterial = haze;
            return s;
        }

        void Start()
        {
            lens = Camera.main;
            glow = Resources.Load<Sprite>("WorldArt/SoftCircle");
            ring = Resources.Load<Sprite>("WorldArt/Ring");
            bool sea = chapter == 2;
            haze = Tint("ffffff","ffffff");
            haze.SetFloat("_Feather",1);
            foreach (var stream in FindObjectsOfType<FallingLeafStream>()) leafStreams.Add(stream.transform);
            stone = sea ? Tint("092344","328f9b") : Tint("10182a","557877");
            moss = sea ? Tint("082340","74f4dd") : chapter == 1 ? Tint("142333","a3dc91") : Tint("281632","ecd183");
            wood = Tint("21132b","c07847");
            var originals = FindObjectsOfType<SpriteRenderer>();
            if (chapter == 1)
            {
                turf = Ground("1a362f", "9fb974");
                grotto = Ground("101928", "669198");
                var caveArt = Resources.Load<Sprite>("Grove/Level01Cave");
                caveBackdrop = Place(caveArt, Vector2.zero, 1, 1, -2);
                var transition = new Material(Resources.Load<Shader>("Grove/CaveTransition"));
                palettes.Add(transition);
                caveBackdrop.sharedMaterial = transition;
                // Centres/sizes match where these pixels sat in Terrain_Level01_04/05 (PPU 87.5).
                var fill04 = Resources.Load<Sprite>("WorldArt/Level01_CaveFill_04");
                var fill05 = Resources.Load<Sprite>("WorldArt/Level01_CaveFill_05");
                if (fill04) caveFill.Add(Place(fill04, new Vector2(74.5257f,-5.6286f), 18.0571f, 6.6629f, 5));
                if (fill05) caveFill.Add(Place(fill05, new Vector2(93.76f,-2.7943f), 20.4571f, 16.4f, 5));
                foreach (var patch in caveFill) patch.sharedMaterial = turf;
                willow = Tint("35442e","abb162");
                willow.mainTexture = Art("bark_willow").texture;
                // The old tree sprites include the ledge itself. Replace both pieces together.
                foreach (var ledge in FindObjectsOfType<BoxCollider2D>())
                {
                    if (!ledge.name.StartsWith("HighLedge_Seed")) continue;
                    var b = ledge.bounds;
                    bool valley = ledge.name.StartsWith("HighLedge_Seed2");
                    // Anchor the roots just below the bank and centre the trunk behind the landing.
                    float height = valley ? 15.2f : 14.2f;
                    var tree = Place(Art(valley ? "Object_16" : "Object_19"),
                        new Vector2(b.center.x - (valley ? .32f : .14f), height*.5f-.32f),
                        valley ? 14.6f : 7.1f, height, -3, Tint("243a32","a6ba69"));
                    forest.Add(tree);
                    var old = ledge.GetComponent<SpriteRenderer>();
                    if (old) old.forceRenderingOff = true;
                    // Each half forks out of the trunk. Keep the top flush with the physical ledge.
                    foreach (int side in new[]{-1,1})
                    {
                        float x=b.center.x, y=b.max.y;
                        Limb(new Vector2(x,y-1.89f), new Vector2(x+side*.11f,y-.44f),
                            new Vector2(x+side*1.52f,y-.22f), new Vector2(x+side*b.extents.x,y-.04f),.36f,.045f,.35f);
                    }
                    var leaves=Place(Art("Branch3_Grad_1"),new Vector2(b.center.x+(valley?-.95f:1.02f),b.max.y-.55f),
                        1.42f,1.06f,-1,moss);
                    leaves.flipY=true;
                    leaves.flipX=valley;
                    forest.Add(leaves);
                    for(int k=0;k<3;k++){
                        float width=b.size.x/3;
                        forest.Add(Place(Art("Tile_"+(10+k)),new Vector2(b.min.x+(k+.5f)*width,b.max.y-.08f),
                            width+.01f,.22f,1,moss));
                    }
                }
                // The two high branches originate on the far bank behind the chimes.
                var farLeaves = Tint("1c3937","819e65");
                forest.Add(Place(Art("Object_19"),new Vector2(38.4f,10.6f),11.4f,30,-3,farLeaves));
                forest.Add(Place(Art("Object_16"),new Vector2(64.9f,6.4f),13.8f,23,-3,farLeaves));
                foreach(var chime in FindObjectsOfType<WindChime>())
                {
                    var anchor=(Vector2)chime.transform.position + Vector2.up*.38f;
                    if(chime.name.StartsWith("WindChime_1")) Bough(new Vector2(28.12f,2.75f),anchor);
                    if(chime.name.StartsWith("WindChime_Mid")) Bough(new Vector2(38.32f,2.45f),anchor);
                    if(chime.name.StartsWith("WindChime_3")) Bough(new Vector2(65.45f,2.5f),anchor);
                }
                foreach (var cave in FindObjectsOfType<DarkCave>())
                    if (cave.TryGetComponent<BoxCollider2D>(out var zone)) caveZones.Add(zone);
                var player = GameObject.FindWithTag("Player");
                if (player) hero = player.GetComponent<Collider2D>();
            }
            if (chapter == 3)
            {
                nightGrove = Place(Art("Level03NightGrove"), Vector2.zero, 1, 1, -21);
                heartwood = Place(Art("Level03Heartwood"), Vector2.zero, 1, 1, -20);
                var player = GameObject.FindWithTag("Player");
                if (player) hero = player.GetComponent<Collider2D>();
                moonlitTerrain = new MoonlitTerrain(transform, nightGrove.sharedMaterial, originals);
                growth = new GroveGrowth();
                foreach (var root in FindObjectsOfType<GrowingRoot>())
                    if (root.gameObject.scene == gameObject.scene) growth.Root(root);
                landmarks = new GroveLandmarks(moonlitTerrain, growth, nightGrove.sharedMaterial);
                foreach (var root in FindObjectsOfType<GrowingRoot>())
                    if (root.gameObject.scene == gameObject.scene && !root.GrowsRight) landmarks.Rise(root);
                foreach (var gate in FindObjectsOfType<WebStrand>())
                    if (gate.name.StartsWith("BarkDoor_Pillar")) landmarks.DoorKnot(gate, 37.35f);
                var heart = FindObjectOfType<TreeHeart>();
                heartAnchor = heart ? (Vector2)heart.transform.position : new Vector2(0, moonlitTerrain.WebTop + 1.75f);

                // Share the full-rect painting geometry, including camera overscan.
                // The shader positions both edges in world space, independent of parallax.
                var shade = new Material(Resources.Load<Shader>("Grove/TrunkShadow"));
                moonlitTerrain.SetShadowBounds(shade);
                palettes.Add(shade);
                trunkShadow = new GameObject("Trunk silhouette").AddComponent<SpriteRenderer>();
                trunkShadow.transform.SetParent(heartwood.transform, false);
                trunkShadow.sprite = heartwood.sprite;
                trunkShadow.sharedMaterial = shade;
                trunkShadow.sortingOrder = 1000;
            }

            Material reef = null;
            if (sea)
            {
                reef = Ground("09304c","76c4bd");
                var shore = Resources.Load<Texture2D>("Grove/Shore");
                reef.SetTexture("_Ground", shore);
                // Preserve the authored ramp function and platform coordinates.
                foreach (var floor in FindObjectsOfType<MeshRenderer>())
                {
                    if (!floor.sharedMaterial || floor.sharedMaterial.shader.name != "Passing Light/Seabed Pebbles") continue;
                    var props = new MaterialPropertyBlock();
                    floor.GetPropertyBlock(props);
                    props.SetTexture("_MainTex", shore);
                    props.SetColor("_Tint", new Color(.76f, 1.64f, 2.06f, 1f));
                    floor.SetPropertyBlock(props);
                }
            }
            Material silk = null, fragileSilk = null;
            if (chapter == 3)
            {
                silk = Tint("a9bcca","ffffff");
                silk.SetFloat("_Silk",1);
                fragileSilk = Tint("a9bcca","ffffff");
                fragileSilk.SetFloat("_Silk",2);
            }
            foreach (var s in originals)
            {
                if (!s.sprite || s.gameObject.scene != gameObject.scene) continue;
                // CheckpointNotifier enables its glow only after the player walks in.
                if (chapter == 3 && s.sprite == glow && s.GetComponentInParent<CheckpointNotifier>())
                    s.sharedMaterial = haze;
                if (!s.enabled) continue;
                if (chapter == 1)
                {
                    if (s.name == "BG_Level01_Forest")
                    {
                        s.sprite = Art("Glade");
                        s.sharedMaterial = Wash("17363b", "b1d9a0", .42f);
                        forest.Add(s);
                    }
                    if (s.name.StartsWith("Tree_Level01_") || s.name.StartsWith("BellBranch_")) s.forceRenderingOff = true;
                    if (s.name.StartsWith("Terrain_Level01_"))
                    {
                        s.sharedMaterial = turf;
                        caveWalls.Add(s);
                    }
                }
                if (sea && s.name.StartsWith("BG_Level02_CoralWash"))
                {
                    s.sprite = Art("Reef");
                    s.sharedMaterial = Wash("113952","3199a9",.14f);
                    s.sharedMaterial.SetFloat("_Reef",1);
                }
                if (sea && s.sprite.name == "CrabReef_Moss_v1") s.sharedMaterial = reef;
                // Use the original parallax anchors. Decorative bells have no colliders.
                if (sea && s.name=="CoralWash Art" && s.sortingOrder==-4 &&
                    s.sprite.name.StartsWith("Jelly_") && !s.GetComponentInParent<Jellyfish>())
                {
                    var b = s.bounds;
                    float size = b.size.y*.88f;
                    var bell = Place(Art("Jellyfish"), b.center, size, size, -4, moss);
                    bell.color = Ink("baffff99");
                    bell.transform.SetParent(s.transform, true);
                    jellyfish.Add((bell.transform, bell.transform.localPosition, bell.transform.localScale, b.center.x));
                    s.forceRenderingOff = true;
                }
                if (sea && s.name=="SeaweedDecorAnimated")
                {
                    // Leave the interactive Seaweed and its animator alone.
                    var b = s.bounds;
                    var plant = Place(Art(s.transform.position.x % 2 < 1 ? "background_seaweed_b" : "background_seaweed_e"),
                        b.center, b.size.x, b.size.y, s.sortingOrder, moss);
                    plant.flipX = s.flipX;
                    s.forceRenderingOff = true;
                }
                // Legacy glow textures have non-zero edge alpha. Only soften decorative lights,
                // never the darkness mask or the eel's gameplay warning.
                if (s.sprite == glow || s.GetComponent<SeedBeamFx>()) s.sharedMaterial = haze;
                if (sea && s.name=="Body" && s.sprite.name=="Capsule" && s.GetComponentInParent<Eel>())
                {
                    s.forceRenderingOff = true;
                    for(int side=0;side<2;side++)
                    {
                        var b=s.bounds;
                        Vector2 center=b.center+Vector3.right*((side==0?-.25f:.25f)*b.size.x);
                        var half=Place(Art(side==0?"fish_grey_long_a":"fish_grey_long_b"),center,b.size.x*.502f,b.size.y,0);
                        half.transform.SetParent(s.GetComponentInParent<Eel>().transform,true);
                        half.color=Ink("ffdf58");
                    }
                }
                string n = s.name.Split(' ')[0];
                if (moonlitTerrain != null && moonlitTerrain.Replaces(s, n)) continue;
                if (growth != null)
                {
                    if (growth.LeafPlatform(s, n)) continue;
                    if (n == "Trunk_Divider") { landmarks.Divider(s); continue; }
                    if (n == "Branch" && s.GetComponentInParent<BendingBranch>() is BendingBranch spring)
                        { landmarks.Springy(spring, s); continue; }
                    if (s.GetComponentInParent<GrowingRoot>()) continue;
                    if (n.Length == 2 && n[0]=='P' && char.IsDigit(n[1]))
                    {
                        growth.Platform(s, moonlitTerrain);
                        continue;
                    }
                }
                if(s.sprite.name!="Square") continue;
                // Level 1 willow now shows as a long wind chime (bells on, no leaves): see Level01.unity.
                if (n == "Spawn" || n == "Seed" || n.StartsWith("TunnelBackground") || n == "Cave_Backdrop")
                    { s.forceRenderingOff = true; continue; }
                if (chapter == 1 && (n.StartsWith("Cave_") || n.StartsWith("Shaft_Ledge") ||
                    n.StartsWith("TunnelPit_") || n == "TunnelFloor_B" || n == "Bedrock" || n == "Balcony_Wall_R" || n == "Wall_RightBound"))
                    Terrain(s);
                if (sea && (n.StartsWith("Reef_") || n.StartsWith("Ledge_") || n.StartsWith("Wall_") || n == "ClamReef"))
                    Terrain(s);
                if (chapter == 3)
                {
                    // Keep both types white, including the loose ends after impact.
                    if (n.StartsWith("Thread_") || n.StartsWith("Silk_Row") || n.StartsWith("BreakableSilk_") || n.StartsWith("WebSilk_"))
                    {
                        s.color = Color.white;
                        s.sharedMaterial = s.GetComponentInParent<BreakableSilk>() ? fragileSilk : silk;
                    }
                    if (n.StartsWith("Forest_") || n.StartsWith("Trunk_") || n.StartsWith("RootHall_") ||
                        n == "FallenLog" || n == "HighBranch" || n == "SapPit_Floor") Terrain(s);
                    if (n == "Branch" || n == "Stem")
                    {
                        s.sprite = Art("bark_willow");
                        s.sharedMaterial = moss;
                        s.color = Color.white;
                    }
                    if (n == "Visual" && s.GetComponentInParent<TreeHeart>())
                    {
                        // Keep the original renderer for its bounds: the light orb flies to its centre.
                        s.forceRenderingOff = true;
                        landmarks.Core(s.GetComponentInParent<TreeHeart>(), SeedArt(), glow, haze);
                    }
                }
            }
            if (!sea || !Level02Reef.Ready)       // Level02Reef paints the currents of Level 2.
            {
                foreach (var c in FindObjectsOfType<WaterCurrent>()) Stream(c, true);
                foreach (var c in FindObjectsOfType<UnderwaterVent>()) Stream(c, false);
            }
            foreach (var c in FindObjectsOfType<WindColumn>())
            {
                if (c.gameObject.scene != gameObject.scene) continue;
                if (growth != null) growth.Air(c,glow);
                else Stream(c,false);
            }
            waylights = new Waylights(chapter, moss);
            foreach (var point in FindObjectsOfType<CheckpointNotifier>())
                if (point.gameObject.scene == gameObject.scene) waylights.Add(point);
            if (heartwood) RegisterTreeLayers();
            for (int i=0; i<32; i++)
                drifts.Add(new Drift(Place(sea ? ring : glow, Vector2.zero, 1, 1, 2),
                    new Bounds(), i, false, sea ? Ink("bbffff") : Ink("ffe998")));
        }

        // The painted seed, taken from a collectible so the sockets always match it.
        Sprite SeedArt()
        {
            foreach (var seed in FindObjectsOfType<Seed>(true))
                foreach (var part in seed.GetComponentsInChildren<SpriteRenderer>(true))
                    if (part.sprite && part.sprite.name == "GoldenSeed")
                        return part.sprite;
            return glow;
        }

        Material Wash(string dark, string light, float saturation)
        {
            var material = Tint(dark, light);
            material.SetFloat("_Wash", saturation);
            return material;
        }

        Material Ground(string dark, string light)
        {
            var material = Tint(dark, light);
            material.SetTexture("_Ground", Art("GrassPath").texture);
            material.SetFloat("_UseGround", 1);
            return material;
        }

        void Bough(Vector2 root, Vector2 hook)
        {
            float span=hook.x-root.x;
            float dir=Mathf.Sign(span);
            var shoulder=new Vector2(root.x+span*(dir<0?.31f:.38f),hook.y+(dir<0?.68f:.3f));
            Limb(root,root+new Vector2(span*.015f,(hook.y-root.y)*.64f),shoulder+Vector2.left*span*.22f,shoulder,.52f,.19f,.38f);
            Limb(shoulder,shoulder+Vector2.right*span*.23f+Vector2.up*.19f,hook-Vector2.right*span*.19f-Vector2.up*.19f,hook,.19f,.09f);
            float length=Mathf.Abs(span);
            var tip=hook+new Vector2(dir*(1.14f+.068f*length),dir<0?.86f:.49f);
            Limb(hook,hook+Vector2.right*dir*.8f,tip-Vector2.up*.34f,tip,.105f,.015f);
            var twig=shoulder+new Vector2(dir*(length>8?.68f:1.24f),dir<0?.84f:1.13f);
            Limb(shoulder,shoulder+Vector2.up*.55f,twig-Vector2.right*dir*.64f,twig,.105f,.025f);
            foreach(var end in new[]{twig,tip})
            {
                var leaf=Place(Art(end==tip?"Branch2_Grad_1":"Branch3_Grad_1"),
                    end+new Vector2(dir*.24f,.35f),1.24f,1.08f,-1,moss);
                leaf.color=Ink("b9cb88");
                leaf.flipX=dir<0;
                forest.Add(leaf);
            }
        }

        // Bend the willow photograph along a tapered cubic strip with a shaded underside.
        void Limb(Vector2 a,Vector2 b,Vector2 c,Vector2 d,float start,float end,float blend=0)
        {
            const int steps=24;
            var v=new Vector3[(steps+1)*3];
            var uv=new Vector2[v.Length];
            var colors=new Color[v.Length];
            var tris=new int[steps*12];
            for(int i=0;i<=steps;i++)
            {
                float t=i/(float)steps,u=1-t;
                Vector2 center=u*u*u*a+3*u*u*t*b+3*u*t*t*c+t*t*t*d;
                Vector2 tangent=(u*u*(b-a)+2*u*t*(c-b)+t*t*(d-c)).normalized;
                Vector2 normal=new Vector2(-tangent.y,tangent.x)*Mathf.Sign(d.x-a.x);
                float radius=Mathf.Lerp(start,end,t);
                for(int k=0;k<3;k++)
                {
                    int n=i*3+k;
                    v[n]=center+normal*((k-1)*radius);
                    uv[n]=new Vector2(.22f+k*.13f,t);
                    float light=k==0?.65f:k==1?.94f:1.12f;
                    colors[n]=new Color(light,light,light,blend>0 ? Mathf.SmoothStep(0,1,t/blend) : 1);
                    if(i==steps || k==2) continue;
                    int f=i*12+k*6;
                    tris[f]=n; tris[f+1]=n+1; tris[f+2]=n+3;
                    tris[f+3]=n+1; tris[f+4]=n+4; tris[f+5]=n+3;
                }
            }
            var mesh=new Mesh {name="Willow limb",vertices=v,uv=uv,colors=colors,triangles=tris};
            limbs.Add(mesh);
            var limb=new GameObject(mesh.name);
            limb.transform.SetParent(transform,false);
            limb.AddComponent<MeshFilter>().sharedMesh=mesh;
            var renderer=limb.AddComponent<MeshRenderer>();
            renderer.sharedMaterial=willow;
            renderer.sortingOrder=-2;
            forest.Add(renderer);
        }

        void Terrain(SpriteRenderer source)
        {
            Bounds b = source.bounds;
            bool sea = chapter == 2, tree = chapter == 3;
            float w=b.size.x, h=b.size.y;
            source.forceRenderingOff = true;
            bool wall = source.name.Contains("Wall") || source.name.Contains("Ceiling");
            if (h > 1.1f || wall)
            {
                var body = Art(tree ? "bark_willow" : sea ? "mossy_sandstone" : "mossy_rock");
                var face = Place(body, b.center, 1, 1, source.name.StartsWith("ClamReef") ? -2 : 0, tree ? wood : stone);
                face.drawMode = SpriteDrawMode.Tiled;
                face.size = new Vector2(w/4, h/4);
                face.transform.localScale = new Vector3(4,4,1);
            }
            if (wall)
            {
                if (w<h)
                    for(float v=b.min.y+1;v<b.max.y;v+=2.35f)
                    {
                        var stem=Place(Art("Branch2_Grad_1"),new Vector2(b.center.x,v),1.35f+Mathf.Abs(Mathf.Sin(v)),2.65f,1);
                        stem.flipY=true;
                        stem.flipX = Mathf.Sin(v)>0;
                        stem.color=tree?Ink("928750"):Ink("3a957d");
                    }
                return;
            }
            Surface(b, sea, tree);
        }

        void Surface(Bounds b, bool sea, bool tree)
        {
            float w=b.size.x, h=b.size.y, y=b.max.y;
            float depth = Mathf.Min(1.06f,h+.06f);
            float tip = Mathf.Min(.85f,w*.46f);
            float mid = w-2*tip;
            float top = y+.06f-depth/2;
            Place(Art("Tile_10"), new Vector2(b.min.x+tip/2,top),tip,depth,1,moss);
            Place(Art("Tile_12"), new Vector2(b.max.x-tip/2,top),tip,depth,1,moss);
            int count = Mathf.CeilToInt(mid/1.85f);
            for(int i=0;i<count;i++)
                Place(Art("Tile_11"),new Vector2(b.min.x+tip+(i+.5f)*mid/count,top),mid/count+.006f,depth,1,moss);
            for(int i=0;i<w/2;i++)
            {
                float x=b.min.x+Mathf.Min(w-.25f, .38f+i*2.1f);
                var tuft = Place(Art(sea?"Object_8":"Object_6"), new Vector2(x,y+.12f),.49f,.32f,1);
                tuft.color = tree ? Ink("fadb88") : Ink("b7eddb");
                if (w<3 || i%3!=0) continue;
                Place(Art(i%2==0 ? (tree?"Object_13":"Object_14") : "Object_2"),
                    new Vector2(x+.35f,y+.2f),1.45f,.56f,-1).color = Ink("b5c9be");
                var vine=Place(Art(i%2==0?"Branch3_Grad_1":"Branch2_Grad_1"),
                    new Vector2(x+.12f,y-depth-.32f),.68f,1.36f,0);
                vine.flipY=true;
                vine.color=tree?Ink("c1ad50"):sea?Ink("4beccc"):Ink("75af91");
            }
        }

        struct Drift
        {
            public SpriteRenderer sprite;
            public Bounds area;
            public int index;
            public bool left;
            public Color color;
            public Drift(SpriteRenderer sprite,Bounds area,int index,bool left,Color color)
            {
                this.sprite=sprite; this.area=area; this.index=index; this.left=left; this.color=color;
            }
        }

        void Stream(Component zone,bool left)
        {
            if (zone.TryGetComponent<SpriteRenderer>(out var s) && s.sprite && s.sprite.name=="Square")
                s.forceRenderingOff=true;
            Bounds b=zone.GetComponent<Collider2D>().bounds;
            Place(glow,b.center,b.size.x*1.08f,b.size.y*1.08f,-1).color=Ink("70ffff46");
            for(int i=0;i<28;i++)
            {
                Sprite particle=left ? glow : chapter==3 ? Art("leaf_texture") : ring;
                drifts.Add(new Drift(Place(particle,Vector2.zero,1,1,2),b,i,left,Ink("dbffff")));
            }
        }

        void LateUpdate()
        {
            if (!lens) return;
            if (caveBackdrop && hero)
            {
                // The camera trails the hero and looks ahead. Never use it as the entry trigger.
                var bounds = hero.bounds;
                bool inside = false;
                foreach (var zone in caveZones)
                {
                    var b = zone.bounds;
                    if (bounds.center.x >= b.min.x && bounds.center.x <= b.max.x &&
                        bounds.min.y < b.max.y && bounds.max.y > b.min.y)
                    {
                        inside = true;
                        break;
                    }
                }
                if (underground != inside)
                {
                    underground = inside;

                    foreach (var tree in forest) tree.forceRenderingOff = inside;
                    foreach (var wall in caveWalls) wall.sharedMaterial = inside ? grotto : turf;
                }
            }
            caveFillAlpha = Mathf.MoveTowards(caveFillAlpha, underground ? 0 : 1, 3 * Time.deltaTime);
            foreach (var patch in caveFill) patch.color = new Color(1, 1, 1, caveFillAlpha);
            elapsed+=Time.deltaTime;
            foreach (var j in jellyfish)
            {
                float t=elapsed*1.35f+j.phase;
                float pulse=.045f*Mathf.Sin(t);
                j.bell.localScale=Vector3.Scale(j.scale,new Vector3(1+pulse,1-pulse,1));
                j.bell.localPosition=j.rest+Vector3.up*(j.scale.y*.09f*Mathf.Cos(t));
            }
            growth?.Tick(elapsed);
            landmarks?.Tick(elapsed);
            Vector2 cameraPos=lens.transform.position;
            float height=lens.orthographicSize*2, width=height*lens.aspect;
            if (caveBackdrop)
            {
                // Both the switchback and the upper shaft use the same darkness volumes.
                // Fade opposite the surface fill, including when returning from the shaft.
                float opacity = 1f - caveFillAlpha;
                caveBackdrop.enabled = opacity > 0f || (cameraPos.x + width * .5f > 65f && cameraPos.y < height * .5f);
                if (caveBackdrop.enabled)
                {
                    caveBackdrop.sharedMaterial.SetFloat("_Inside", opacity);
                    Vector2 size = caveBackdrop.sprite.bounds.size;
                    float scale = 1.25f * Mathf.Max(width / size.x, height / size.y);
                    Vector2 slack = size * scale - new Vector2(width, height);
                    float panX = Mathf.InverseLerp(68f, 107f, cameraPos.x);
                    float panY = Mathf.InverseLerp(-15f, 7f, cameraPos.y);
                    caveBackdrop.transform.localScale = new Vector3(scale, scale, 1);
                    caveBackdrop.transform.position = new Vector3(
                        cameraPos.x + (.5f - panX) * slack.x,
                        cameraPos.y + (.5f - panY) * slack.y, -.1f);
                }
            }
            if (heartwood)
                FrameAncientTree(cameraPos, new Vector2(width, height));
            waylights?.Tick(elapsed);
            foreach (var stream in leafStreams)
            {
                if (!stream) continue;
                bool hidden = heartwood && InTrunk(stream.position) != insideTree;
                foreach (Transform child in stream)
                {
                    if (!child.TryGetComponent<SpriteRenderer>(out var leaf)) continue;
                    if (leaf.sprite && leaf.sprite.name == "Square")
                    {
                        if (growth != null) growth.DriftingLeaf(leaf);
                        else leaf.sprite = Art("leaf_texture");
                    }
                    if (heartwood) leaf.forceRenderingOff = hidden;
                }
            }
            foreach(var d in drifts)
            {
                bool air=d.area.size.x==0;
                if (!air && ((heartwood && InTrunk(d.area.center) != insideTree) || Mathf.Abs(cameraPos.x-d.area.center.x)>width*.6f+d.area.extents.x))
                { d.sprite.enabled=false; continue; }
                d.sprite.enabled=true;
                int i=d.index;
                float t=Mathf.Repeat(i*.71829f+elapsed*(air ? .045f : .24f)*(1+i%5*.14f),1);
                float across=Mathf.Repeat(.17f+i*.23467f,.96f)+.02f*Mathf.Sin(i+elapsed*2);
                var area=air ? new Bounds(cameraPos,new Vector3(width,height,1)) : d.area;
                if(air)
                {
                    float depth=.32f+.12f*(i%4);
                    across=Mathf.Repeat(across-cameraPos.x*depth/width,1);
                    t=Mathf.Repeat(t-cameraPos.y*depth/height,1);
                }
                var p=d.left?new Vector2(1-t,across):new Vector2(across,t);
                d.sprite.transform.position=area.min+Vector3.Scale(area.size,p);
                float size=(air ? .115f : .285f)*(1+i%4*.32f);
                d.sprite.transform.localScale=d.left?new Vector3(size*2.25f,.065f,1):Vector3.one*size;
                Color tint=d.color;
                if (air && underground) tint = Ink("92dce6");
                float edge = Mathf.SmoothStep(0,1,Mathf.Min(across,1-across)*12);
                float intensity = air ? (underground ? .17f : .31f) : .92f;
                tint.a = Mathf.Sin(t * Mathf.PI) * edge * intensity;
                d.sprite.color=tint;
            }
        }

        // Only mask artwork. The door, player, shared ground and game logic stay live.
        void RegisterTreeLayers()
        {
            // Moving leaves are scoped by their source instead of their spawn position.
            var moving = new HashSet<Renderer>();
            foreach (var drift in drifts) moving.Add(drift.sprite);
            foreach (var r in FindObjectsOfType<Renderer>(true))
            {
                if (r.gameObject.scene != gameObject.scene || r.forceRenderingOff ||
                    r == heartwood || r == trunkShadow || r == nightGrove || moving.Contains(r) ||
                    r.name.StartsWith("BarkDoorArt") || (hero && r.transform.IsChildOf(hero.transform)) ||
                    r.GetComponentInParent<LightOrb>() || r.GetComponentInParent<FallingLeafStream>() ||
                    r.GetComponentInParent<Canvas>() || (lens && r.transform.IsChildOf(lens.transform))) continue;
                if (!(r is SpriteRenderer)) continue;
                if (r.TryGetComponent<SoftGlowPulse>(out var pulse) && pulse.receiver &&
                    pulse.receiver.name.StartsWith("BarkDoor_HighBranch")) continue;
                treeLayers.Add((r, InTrunk(r.transform.position)));
            }
        }

        // The left half of the web (including checkpoint 5) extends beyond the
        // entrance x. Above the lower shoulder there is no exterior forest.
        bool InTrunk(Vector2 point, float tolerance = 0f) =>
            point.y >= moonlitTerrain.WebBottom - 1f || point.x > DoorX + tolerance;

        void FrameAncientTree(Vector2 camera, Vector2 view)
        {
            var position = hero ? (Vector2)hero.transform.position : camera;
            bool next = InTrunk(position, !sideReady ? 0f : insideTree ? -.06f : .06f);
            if (!sideReady || next != insideTree)
            {
                insideTree = next;
                sideReady = true;
                foreach (var layer in treeLayers)
                    if (layer.art) layer.art.forceRenderingOff = layer.interior != insideTree;
                nightGrove.enabled = !insideTree;
                moonlitTerrain.ShowInterior(insideTree);
                heartwood.enabled = trunkShadow.enabled = insideTree;
            }
            if (nightGrove.enabled)
            {
                Vector2 pan = new Vector2(Mathf.InverseLerp(-52, -10, camera.x),
                                          Mathf.InverseLerp(-2, 17, camera.y));
                FramePainting(nightGrove, camera, view, 45f, pan);
            }
            if (!heartwood.enabled) return;

            // Keep the mossy ridge behind TreeHeart as the player crosses the chamber.
            // The lower shaft scrolls more slowly to give depth to the foreground web.
            float width = Mathf.Max(23f, Mathf.Max(view.x, view.y / 3f) * 1.02f);
            Vector2 size = new Vector2(width, width * 3);
            Vector2 slack = size - view;
            Vector2 ridge = new Vector2(.39f, .854f);
            Vector2 center = heartAnchor - Vector2.Scale(ridge - Vector2.one * .5f, size);
            float horizontal = Mathf.Clamp01(.5f + (camera.x - center.x) / slack.x);
            float vertical = Mathf.Clamp01(.5f + (camera.y - center.y) / slack.y);
            float upper = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(heartAnchor.y - 12f, heartAnchor.y, camera.y));
            float span = Mathf.Lerp(10f, moonlitTerrain.WebHalfWidth + 1f,
                Mathf.SmoothStep(0, 1, Mathf.InverseLerp(moonlitTerrain.WebBottom - 6f, moonlitTerrain.WebBottom, camera.y)));
            Vector2 shaftPan = new Vector2(Mathf.InverseLerp(-span, span, camera.x),
                                           Mathf.InverseLerp(0, moonlitTerrain.Ceiling + 4f, camera.y));
            Vector2 panInside = Vector2.Lerp(shaftPan, new Vector2(horizontal, vertical), upper);
            FramePainting(heartwood, camera, view, width, panInside);
        }

        static void FramePainting(SpriteRenderer layer, Vector2 camera, Vector2 view, float minWidth, Vector2 pan)
        {
            Vector2 size = layer.sprite.bounds.size;
            float scale = Mathf.Max(minWidth / size.x, Mathf.Max(view.x / size.x, view.y / size.y) * 1.01f);
            Vector2 offset = Vector2.Scale(Vector2.one * .5f - pan, size * scale - view);
            layer.transform.localScale = new Vector3(scale, scale, 1);
            layer.transform.position = new Vector3(camera.x + offset.x, camera.y + offset.y, 4);
        }

        void OnDestroy()
        {
            moonlitTerrain?.Release();
            foreach(var mesh in limbs) Destroy(mesh);
            growth?.Dispose();
            landmarks?.Dispose();
            waylights?.Dispose();
            foreach(var sprite in pieces.Values) Destroy(sprite);
            foreach(var palette in palettes) Destroy(palette);
        }
    }
}
