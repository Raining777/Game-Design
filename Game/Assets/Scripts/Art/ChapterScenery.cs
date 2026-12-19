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
        readonly List<SpriteRenderer> distanceLayers = new List<SpriteRenderer>();
        readonly List<SpriteRenderer> shoal = new List<SpriteRenderer>();
        readonly List<Drift> drifts = new List<Drift>();
        Camera lens;
        int chapter;
        Material stone, moss, wood, haze, turf, grotto;
        readonly List<Transform> leafStreams = new List<Transform>();
        Sprite glow, ring;
        float elapsed;
        // Level 1: E's ground art that sits over the cave/tunnel/shaft. Seen from outside the
        // underground reads as solid ground; swap the entire background when the hero enters either cave volume.
        readonly List<SpriteRenderer> caveFill = new List<SpriteRenderer>();
        readonly List<BoxCollider2D> caveZones = new List<BoxCollider2D>();
        Collider2D hero;
        bool underground;
        readonly List<SpriteRenderer> forest = new List<SpriteRenderer>();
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
                turf = Ground("1a322b", "b1cb56");
                grotto = Ground("101928", "669198");
                var shade = Tint("071221","486778");
                var back = Tint("071221","486778");
                back.SetFloat("_Opaque", 1);
                foreach (var key in new[]{"Cave Back","Cave Far","Cave Mid","Cave Front"})
                    distanceLayers.Add(Place(Art(key), Vector2.zero, 1, 1, -2, key == "Cave Back" ? back : shade));
                // Centres/sizes match where these pixels sat in Terrain_Level01_04/05 (PPU 87.5).
                var fill04 = Resources.Load<Sprite>("WorldArt/Level01_CaveFill_04");
                var fill05 = Resources.Load<Sprite>("WorldArt/Level01_CaveFill_05");
                if (fill04) caveFill.Add(Place(fill04, new Vector2(74.5257f,-5.6286f), 18.0571f, 6.6629f, 5));
                if (fill05) caveFill.Add(Place(fill05, new Vector2(93.76f,-2.7943f), 20.4571f, 16.4f, 5));
                foreach (var patch in caveFill) patch.sharedMaterial = turf;
                // The old tree sprites include the ledge itself. Replace both pieces together.
                foreach (var ledge in FindObjectsOfType<BoxCollider2D>())
                {
                    if (!ledge.name.StartsWith("HighLedge_Seed")) continue;
                    var b = ledge.bounds;
                    var tree = Place(Art(ledge.name.StartsWith("HighLedge_Seed2") ? "Object_16" : "Object_18"),
                        new Vector2(b.center.x + 1.4f, 6.7f), 14, 16, -2, Tint("192e30","9eb962"));
                    forest.Add(tree);
                    var old = ledge.GetComponent<SpriteRenderer>();
                    if (old) old.forceRenderingOff = true;
                    int first = transform.childCount;
                    Surface(b, false, false);
                    for (int i=first;i<transform.childCount;i++) forest.Add(transform.GetChild(i).GetComponent<SpriteRenderer>());
                }
                foreach (var cave in FindObjectsOfType<DarkCave>())
                    if (cave.TryGetComponent<BoxCollider2D>(out var zone)) caveZones.Add(zone);
                var player = GameObject.FindWithTag("Player");
                if (player) hero = player.GetComponent<Collider2D>();
            }
            if (chapter == 3)
                distanceLayers.Add(Place(Art("Sequoia"),Vector2.zero,1,1,-20,Wash("101a2e","756a57",.12f)));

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
            Material silk = null;
            if (chapter == 3)
            {
                silk = Tint("a9bcca","ffffff");
                silk.SetFloat("_Silk",1);
            }
            foreach (var s in originals)
            {
                if (!s.enabled || !s.sprite || s.gameObject.scene != gameObject.scene) continue;
                if (chapter == 1)
                {
                    if (s.name == "BG_Level01_Forest")
                    {
                        s.sprite = Art("Glade");
                        s.sharedMaterial = Wash("17363b", "b1d9a0", .42f);
                        forest.Add(s);
                    }
                    if (s.name.StartsWith("Tree_Level01_")) s.forceRenderingOff = true;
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
                }
                if (sea && s.sprite.name == "CrabReef_Moss_v1") s.sharedMaterial = reef;
                if (sea && s.name == "CoralWash Art" && s.sortingOrder == -4 &&
                    s.GetComponentInParent<Jellyfish>() == null && s.sprite.name.StartsWith("Jelly_"))
                {
                    // Only non-interactive background silhouettes. Real bounce caps stay unmistakable.
                    var b = s.bounds;
                    var fish = Place(Art("fish_blue"), b.center, b.size.x*.62f, b.size.x*.56f, -4, moss);
                    fish.color = Ink("b8f5ff95");
                    fish.flipX = b.center.x % 5 > 2;
                    var pivot = new GameObject("Reef shoal").transform;
                    pivot.SetParent(transform, false);
                    pivot.position = b.center;
                    fish.transform.SetParent(pivot, true);
                    shoal.Add(fish);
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
                if(s.sprite.name!="Square") continue;
                string n = s.name.Split(' ')[0];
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
                    // Preserve the original white / gold puzzle cues and exact strand extents.
                    if (n.StartsWith("Silk_Row") || n.StartsWith("BreakableSilk_") || n.StartsWith("WebSilk_"))
                        s.sharedMaterial = silk;
                    if (n.StartsWith("Forest_") || n.StartsWith("Trunk_") || n.StartsWith("RootHall_") ||
                        n == "FallenLog" || n == "HighBranch" || n == "SapPit_Floor" ||
                        (n.Length >= 2 && n[0] == 'P' && char.IsDigit(n[1]) && (n.Length == 2 || n[2] == ' '))) Terrain(s);
                    if (n == "Branch" || n == "Stem" || (n == "Platform" && s.GetComponentInParent<GrowingRoot>()))
                    {
                        s.sprite = Art("bark_willow");
                        s.sharedMaterial = moss;
                        s.color = Color.white;
                    }
                    if (n == "Visual" && (s.GetComponentInParent<DryLeaf>() || s.transform.parent.name.StartsWith("WallLeaf")))
                        s.sprite = Art("leaf_texture");
                    if (n == "Visual" && s.GetComponentInParent<TreeHeart>())
                    {
                        s.sprite = Resources.Load<Sprite>("WorldArt/Sprout");
                        Place(glow, s.transform.position, 7, 7, -1).color = Ink("ffc55c99");
                        for(int side=-1;side<=1;side+=2)
                        {
                            var branch=Place(Art("Branch2_Grad_1"),(Vector2)s.transform.position+Vector2.right*side*.86f,.9f,1.9f,1);
                            branch.flipX=side<0;
                            branch.color=Ink("ffe4a2");
                        }
                        Place(ring, s.transform.position, 2.25f, 2.25f, -1).color = Ink("ffdf9470");
                    }
                }
            }
            if (chapter == 3)
            {
                // Branch silhouettes behind the trunk, anchored to the walls.
                for(int i=0;i<28;i++) // the trunk now climbs to y 62
                {
                    float side=i%2==0 ? 1 : -1;
                    var branch=Place(Art(i%3==0?"Branch2_Grad_1":"Branch3_Grad_1"),
                        new Vector2(6.8f*side,3.5f+i*2.1f),3.9f+Mathf.Cos(i),5.2f,-5);
                    branch.flipX=side>0;
                    branch.color=Ink("122939b0");
                }
            }
            foreach (var c in FindObjectsOfType<WaterCurrent>()) Stream(c, true);
            foreach (var c in FindObjectsOfType<UnderwaterVent>()) Stream(c, false);
            foreach (var c in FindObjectsOfType<WindColumn>()) Stream(c, false);
            for (int i=0; i<32; i++)
                drifts.Add(new Drift(Place(sea ? ring : glow, Vector2.zero, 1, 1, 2),
                    new Bounds(), i, false, sea ? Ink("bbffff") : Ink("ffe998")));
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
            if (hero)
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
                    foreach (var fill in caveFill) fill.forceRenderingOff = inside;
                    foreach (var tree in forest) tree.forceRenderingOff = inside;
                    foreach (var wall in caveWalls) wall.sharedMaterial = inside ? grotto : turf;
                }
            }
            foreach (var stream in leafStreams)
            {
                if(!stream) continue;
                for(int j=0;j<stream.childCount;j++)
                {
                    var child=stream.GetChild(j);
                    if(child.TryGetComponent<SpriteRenderer>(out var leaf) && leaf.sprite && leaf.sprite.name=="Square")
                        leaf.sprite=Art("leaf_texture");
                }
            }
            elapsed+=Time.deltaTime;
            Vector2 cameraPos=lens.transform.position;
            float height=lens.orthographicSize*2, width=height*lens.aspect;
            for(int i=0;i<distanceLayers.Count;i++)
            {
                var s=distanceLayers[i];
                bool cave=chapter==1;
                s.enabled = !cave || underground;
                if (!s.enabled) continue;
                float panX=cave?Mathf.InverseLerp(63,110,cameraPos.x):Mathf.InverseLerp(-52,7,cameraPos.x);
                float panY=cave?Mathf.InverseLerp(-17,0,cameraPos.y):Mathf.InverseLerp(0,62,cameraPos.y);
                float overscan=.18f+i*.05f;
                if (!cave)
                {
                    // Climb from the roots toward the sunlit canopy without stretching the painting.
                    float scale = Mathf.Max(width * 1.16f, height * 1.05f / s.sprite.bounds.size.y);
                    s.transform.localScale = new Vector3(scale, scale, 1);
                    s.transform.position = new Vector3(cameraPos.x + (.5f-panX)*(scale-width)*.8f,
                        cameraPos.y + (.5f-panY)*(scale*s.sprite.bounds.size.y-height)*.92f, 4);
                    continue;
                }
                s.transform.position=cameraPos+new Vector2((.5f-panX)*width*overscan,(.5f-panY)*height*overscan);
                s.transform.localScale=new Vector3(width*(1.03f+overscan),height*(1.03f+overscan)/s.sprite.bounds.size.y,1);
                s.transform.position+=Vector3.forward*(4-i*.1f);
            }
            for (int i = 0; i < shoal.Count; i++)
            {
                var fish = shoal[i];
                float t = elapsed * .37f + i * 1.7f;
                float dx = Mathf.Sin(t);
                fish.transform.localPosition = new Vector3(dx * 1.25f, .17f * Mathf.Sin(t * 2), 0);
                fish.flipX = Mathf.Cos(t) < 0;
            }
            foreach(var d in drifts)
            {
                bool air=d.area.size.x==0;
                if (!air && Mathf.Abs(cameraPos.x-d.area.center.x)>width*.6f+d.area.extents.x)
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
                float size=(air ? .115f : .215f)*(1+i%4*.32f);
                d.sprite.transform.localScale=d.left?new Vector3(size*2.25f,.065f,1):Vector3.one*size;
                Color tint=d.color;
                if (air && underground) tint = Ink("92dce6");
                float edge = Mathf.SmoothStep(0,1,Mathf.Min(across,1-across)*12);
                float intensity = air ? (underground ? .17f : .31f) : .73f;
                tint.a = Mathf.Sin(t * Mathf.PI) * edge * intensity;
                d.sprite.color=tint;
            }
        }

        void OnDestroy()
        {
            foreach(var sprite in pieces.Values) Destroy(sprite);
            foreach(var palette in palettes) Destroy(palette);
        }
    }
}
