using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace PassingLight
{
    // Level 1 set pieces: the open pit under the old tree, the trees that close the path, and the cave stone.
    // Artwork only. Colliders, the darkness and the drop itself stay on the original objects.
    // Runs after Level01GroundTrial, which picks the turf colours for outside and inside the cave.
    [DefaultExecutionOrder(700)]
    public sealed class Level01Landmarks : MonoBehaviour
    {
        const float PitLeft = 84f, PitRight = 86f;         // Collider edges of the drop.
        const float Ppu = 87.5f;                           // Terrain_Level01_*.
        static readonly Vector2 HillCorner = new Vector2(83.53143f,12.14857f), FlatCorner = new Vector2(60.14857f,.46857f);
        static readonly Color WoodShade = new Color(.11f,.20f,.17f), WoodPaper = new Color(1.0f,1.04f,.70f);

        readonly List<Object> owned = new List<Object>();
        readonly List<Renderer> buried = new List<Renderer>();   // Rock inside the hill, seen only from the cave.
        readonly List<Renderer> hillParts = new List<Renderer>();
        readonly List<(MeshRenderer art, Texture tex)> turf = new List<(MeshRenderer, Texture)>();
        readonly Dictionary<(Material, Texture), Material> paints = new Dictionary<(Material, Texture), Material>();
        readonly List<SpriteRenderer> motes = new List<SpriteRenderer>();
        Material shade, wood, roots, stone, haze;
        SpriteRenderer hill, fill;
        Transform scenery;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Register()
        {
            SceneManager.sceneLoaded -= Install;
            SceneManager.sceneLoaded += Install;
        }

        static void Install(Scene scene, LoadSceneMode mode)
        {
            if (scene.name != "Level01") return;
            var root = new GameObject("Level01 landmarks");
            SceneManager.MoveGameObjectToScene(root, scene);
            root.AddComponent<Level01Landmarks>();
        }

        T Own<T>(T item) where T : Object { owned.Add(item); return item; }

        void Start()
        {
            var art = GameObject.Find("Chapter scenery");
            SpriteRenderer flat = null;
            foreach (var s in FindObjectsOfType<SpriteRenderer>())
            {
                if (s.name.StartsWith("Terrain_Level01_05")) hill = s;
                if (s.name.StartsWith("Terrain_Level01_04")) flat = s;
                if (s.name.StartsWith("Level01_CaveFill_05")) fill = s;
                if (s.name == "Turf wall") s.forceRenderingOff = true;
            }
            var paint = Resources.Load<Shader>("Level01Trial/Level01Paint");
            var rock = Resources.Load<Shader>("Level01Trial/CaveStone");
            if (!art || !hill || !flat || !fill || !paint || !rock) { enabled = false; return; }
            scenery = art.transform;

            shade = Own(new Material(Shader.Find("Sprites/Default")));
            roots = Own(new Material(shade) { mainTexture = Resources.Load<Texture2D>("Grove/MoonBarkEntrance") });
            wood = Own(new Material(paint) { mainTexture = Resources.Load<Texture2D>("Grove/GroveFacade") });
            wood.SetFloat("_Keep",.34f);
            haze = Own(new Material(Resources.Load<Shader>("Grove/CanopyTint")));
            haze.SetColor("_Dark",Color.white);
            haze.SetColor("_Light",Color.white);
            haze.SetFloat("_Feather",1);
            stone = Own(new Material(rock));
            stone.SetTexture("_Rock",Resources.Load<Texture2D>("Level02Trial/Level02_Trial_GroundRock"));
            stone.SetTexture("_Moss",Resources.Load<Texture2D>("Level02Trial/Level02_Trial_GroundTop"));

            CutHill();
            Pit(flat.sprite.texture);
            // The first tree stands where an invisible wall stops the hero, the second hides the cliff.
            Tree("Old tree",86.20f,90.2f,false,.12f,.75f,.012f);
            Tree("Shaft tree",94.0f,98.0f,true,.55f,.10f,.010f);
            Cave();
            LateUpdate();
        }

        MeshRenderer Draw(string label, Mesh mesh, Material paint, int order, float z)
        {
            var go = new GameObject(label);
            go.transform.SetParent(transform,false);
            go.transform.position = new Vector3(0,0,z);
            go.AddComponent<MeshFilter>().sharedMesh = Own(mesh);
            var r = go.AddComponent<MeshRenderer>();
            r.sharedMaterial = paint;
            r.sortingOrder = order;
            return r;
        }

        // A grid of points, row by row from the top.
        static Mesh Grid(int width, List<Vector3> points, List<Vector2> uv, List<Color> colors)
        {
            var tris = new List<int>();
            for (int v=width;v<points.Count;v++)
                if (v%width != 0) tris.AddRange(new[] { v-width-1,v-width,v,v-width-1,v,v-1 });
            var mesh = new Mesh();
            mesh.SetVertices(points);
            if (uv != null) mesh.SetUVs(0,uv);
            mesh.SetColors(colors);
            mesh.SetTriangles(tris,0);
            mesh.RecalculateBounds();
            return mesh;
        }

        // ---- ground pictures ----

        // Redraw the hill picture without the turf wall and without the closed funnel at the pit.
        void CutHill()
        {
            void Part(int x, int top, int right, int bottom)
            {
                var tex = hill.sprite.texture;
                float k = tex.width/2048f;             // Follow the import size.
                var rect = new Rect(x*k,tex.height-bottom*k,(right-x)*k,(bottom-top)*k);
                var s = new GameObject("Hill").AddComponent<SpriteRenderer>();
                s.transform.SetParent(transform,false);
                s.sprite = Own(Sprite.Create(tex,rect,new Vector2(0,1),Ppu*k,0,SpriteMeshType.FullRect));
                s.transform.position = new Vector3(HillCorner.x+x/Ppu,HillCorner.y-top/Ppu,hill.transform.position.z);
                s.sortingOrder = hill.sortingOrder;
                hillParts.Add(s);
            }
            Part(216,985,880,2025);
            Part(880,1064,1300,2025);
            Part(1500,0,2048,2025);
            hill.forceRenderingOff = true;

            // The cover over the cave closes the funnel too. Start it at the right side of the pit.
            var old = fill.sprite;
            const float cut = 232f/1790f;
            Rect r = old.rect;
            float wide = fill.bounds.size.x;
            fill.sprite = Own(Sprite.Create(old.texture,new Rect(r.x+r.width*cut,r.y,r.width*(1-cut),r.height),Vector2.one*.5f,old.pixelsPerUnit,0,SpriteMeshType.FullRect));
            fill.transform.position += Vector3.right*wide*cut*.5f;
        }

        // Turf that follows a path: the grass keeps to the outside while the path turns down into the pit.
        void Lip(Texture tex, float from, float edge, float bottom, float start)
        {
            float dir = Mathf.Sign(edge-from);
            const float bend = .42f;
            var path = new List<(Vector2 p, Vector2 n, float depth, float a)>();
            float run = Mathf.Abs(edge-from)-bend;
            for (int i=0;i<=14;i++)
            {
                float t = i/14f;
                path.Add((new Vector2(from+dir*run*t,0),Vector2.up,Mathf.Lerp(1.5f,.40f,Mathf.SmoothStep(0,1,t)),Mathf.Clamp01(t*5)));
            }
            for (int i=1;i<=8;i++)
            {
                float a = i/8f*Mathf.PI*.5f;
                var n = new Vector2(dir*Mathf.Sin(a),Mathf.Cos(a));
                path.Add((new Vector2(edge-dir*bend,-bend)+n*bend,n,.40f,1));
            }
            for (int i=1;i<=12;i++)
            {
                float t = i/12f;
                float y = Mathf.Lerp(-bend,bottom,t);
                path.Add((new Vector2(edge+dir*(.05f*Mathf.Sin(y*3.1f)-.04f*t),y),Vector2.right*dir,Mathf.Lerp(.40f,.62f,t),1-t*t));
            }
            var points = new List<Vector3>();
            var uv = new List<Vector2>();
            var colors = new List<Color>();
            float along = start;
            for (int i=0;i<path.Count;i++)
            {
                if (i>0) along += (path[i].p-path[i-1].p).magnitude;
                var (p,n,depth,a) = path[i];
                // Rows across the turf: loose blades, the surface, then into the soil.
                foreach (var (d,fade) in new[] { (-.34f,1f),(0f,1f),(depth*.62f,1f),(depth,0f) })
                {
                    points.Add(p-n*d);
                    uv.Add(new Vector2((along-FlatCorner.x)*Ppu/2048f,1-(FlatCorner.y+d)*Ppu/825f));
                    colors.Add(new Color(1,1,1,a*fade));
                }
            }
            turf.Add((Draw("Pit lip",Grid(4,points,uv,colors),shade,-1,-.02f),tex));
        }

        void Pit(Texture grass)
        {
            Mesh Fade(float left, float right, params (float y, Color c)[] rows)
            {
                var points = new List<Vector3>();
                var colors = new List<Color>();
                foreach (var (y,c) in rows)
                {
                    points.Add(new Vector3(left,y)); colors.Add(c);
                    points.Add(new Vector3(right,y)); colors.Add(c);
                }
                return Grid(2,points,null,colors);
            }
            // Soil under both lips, where the old picture sloped away from the walkable edge.
            void Soil(float solid, float clear, float bottom)
            {
                float near = Mathf.Lerp(clear,solid,.45f);
                var points = new List<Vector3>();
                var uv = new List<Vector2>();
                var colors = new List<Color>();
                foreach (float y in new[] { -.08f,-1.2f,-2.0f,bottom })
                    foreach (float x in new[] { clear,near,solid })
                    {
                        // The same painted turf, borrowed from the level stretch before the pit.
                        points.Add(new Vector3(x,y));
                        uv.Add(new Vector2((70+Mathf.Abs(x-solid)-FlatCorner.x)*Ppu/2048f,1-(FlatCorner.y-Mathf.Max(y,-2.35f))*Ppu/825f));
                        colors.Add(new Color(1,1,1,x == clear || (y == bottom && solid > 90) ? 0 : 1));
                    }
                turf.Add((Draw("Pit soil",Grid(3,points,uv,colors),shade,-1,-.01f),grass));
            }
            Color night = new Color(.0015f,.0045f,.0055f), blue = new Color(.009f,.026f,.026f);
            // Back wall of the pit, darker with depth. The front shade swallows the far bottom.
            back = Draw("Pit back",Fade(PitLeft-.25f,PitRight+.45f,(-.30f,new Color(.030f,.075f,.050f)),(-.75f,blue),(-1.9f,night),(-7f,night)),shade,-1,.04f);
            front = Draw("Pit depth",Fade(PitLeft-.02f,PitRight+.45f,(-1.6f,new Color(night.r,night.g,night.b,0)),(-3.2f,night),(-9f,night)),shade,6,0);
            low = Draw("Pit side",Fade(83.5f,PitLeft+.02f,(-2.6f,new Color(night.r,night.g,night.b,0)),(-3.2f,night),(-9f,night)),shade,6,0);
            Soil(PitLeft-.04f,80.4f,-3.2f);
            Soil(PitRight+.04f,89f,-3.2f);
            Soil(97.9f,91.6f,-2.38f);
            // Far rim: a low line of grass behind the opening.
            var rim = new List<Vector3>(); var rimUv = new List<Vector2>(); var rimColors = new List<Color>();
            for (int i=0;i<=10;i++)
            {
                float t = i/10f, x = Mathf.Lerp(PitLeft-.3f,PitRight+.5f,t), y = -.16f-.20f*Mathf.Sin(t*Mathf.PI);
                foreach (var (d,c) in new[] { (-.30f,1f),(.05f,1f),(.34f,.0f) })
                {
                    rim.Add(new Vector3(x,y-d));
                    rimUv.Add(new Vector2((x-10-FlatCorner.x)*Ppu/2048f,1-(FlatCorner.y+d)*Ppu/825f));
                    rimColors.Add(new Color(.62f,.70f,.66f,c));
                }
            }
            turf.Add((Draw("Pit far rim",Grid(3,rim,rimUv,rimColors),shade,-1,.03f),grass));
            Lip(grass,81.3f,PitLeft,-2.9f,71.5f);
            Lip(grass,88.6f,PitRight,-2.9f,64.8f);
            Lip(grass,92.6f,98f,-3.1f,70.2f);

            // Roots of the old tree hang into the pit.
            void Hang(Vector2 a, Vector2 b, Vector2 c, Vector2 d, float thick, int seed)
            {
                Color bark = new Color(.74f,.80f,.62f);
                var mesh = GroveLandmarks.Ribbon("Pit root",roots.mainTexture,GroveLandmarks.Curve(a,b,c,d,22),
                    t => Mathf.Lerp(thick,.012f,Mathf.Pow(t,.8f)),t =>
                    {
                        var c = Color.Lerp(bark,new Color(.24f,.34f,.32f),t*1.2f);
                        c.a = Mathf.Clamp01(t*7);      // Grows out of the turf instead of starting with a cut end.
                        return c;
                    },seed*53);
                Draw("Pit root",mesh,roots,-1,-.03f-.001f*seed);
            }
            Hang(new Vector2(86.9f,.18f),new Vector2(86.0f,.42f),new Vector2(85.72f,-.5f),new Vector2(85.78f,-2.7f),.15f,1);
            Hang(new Vector2(86.8f,.10f),new Vector2(85.9f,.30f),new Vector2(85.30f,-.2f),new Vector2(85.38f,-1.75f),.09f,2);
            Hang(new Vector2(86.6f,-.3f),new Vector2(85.9f,-.5f),new Vector2(86.10f,-1.7f),new Vector2(85.55f,-3.4f),.10f,3);
            Hang(new Vector2(83.3f,-.25f),new Vector2(84.0f,-.15f),new Vector2(84.34f,-.7f),new Vector2(84.20f,-2.2f),.075f,4);
            Hang(new Vector2(83.5f,-.7f),new Vector2(84.1f,-.8f),new Vector2(84.12f,-1.6f),new Vector2(84.42f,-3.1f),.06f,5);

            // Drops of light sink into the opening and point the way down.
            var glow = Resources.Load<Sprite>("WorldArt/SoftCircle");
            for (int i=0;glow && i<11;i++)
            {
                var m = new GameObject("Sinking light").AddComponent<SpriteRenderer>();
                m.transform.SetParent(transform,false);
                m.sprite = glow;
                m.sharedMaterial = haze;
                m.sortingOrder = 7;
                motes.Add(m);
            }
        }

        Renderer back, front, low;

        // ---- trees ----

        // The painted old tree, fitted so its trunk covers a collider. Roots are drawn in at a drop.
        void Tree(string label, float left, float right, bool flip, float squeezeLeft, float squeezeRight, float lift)
        {
            const float trunkLeft = 372, trunkRight = 754, floor = 1236, wide = 1122, high = 1402;
            float unit = (right-left)/(trunkRight-trunkLeft);
            var cols = new List<float>();
            for (float x=0;x<wide;x+=34) cols.Add(x);
            cols.AddRange(new[] { 357f,363f,wide });
            cols.Sort();
            var rows = new List<float>();
            for (float y=0;y<high;y+=38) rows.Add(y);
            rows.AddRange(new[] { 700f,706f,774f,781f,high });
            rows.Sort();
            var points = new List<Vector3>();
            var uv = new List<Vector2>();
            var colors = new List<Color>();
            foreach (float y in rows)
                foreach (float x in cols)
                {
                    // Distance outside the trunk, measured in the direction it faces in the world.
                    float at = flip ? trunkRight-x : x-trunkLeft, trunk = trunkRight-trunkLeft;
                    float low = Mathf.SmoothStep(0,1,Mathf.InverseLerp(820,1120,y));
                    if (at < 0) at *= Mathf.Lerp(1,squeezeLeft,low);
                    if (at > trunk) at = trunk+(at-trunk)*Mathf.Lerp(1,squeezeRight,low);
                    points.Add(new Vector3(left+at*unit,(floor-y)*unit+lift));
                    uv.Add(new Vector2(x/wide,1-y/high));
                    // Leave out the painted shelf, which looks like a platform.
                    bool shelf = x < 360 && y > 703 && y < 778;
                    colors.Add(new Color(1,1,1,shelf ? 0 : 1));
                }
            Draw(label,Grid(cols.Count,points,uv,colors),wood,-1,-.05f);
        }

        // ---- cave ----

        void Cave()
        {
            var boxes = new List<Bounds>();
            var block = new MaterialPropertyBlock();
            var sheet = Resources.Load<Texture2D>("Grove/GrowingWood");
            Sprite Cut(int x, int y, int w, int h) => Own(Sprite.Create(sheet,new Rect(x,sheet.height-y-h,w,h),new Vector2(.5f,0),130,0,SpriteMeshType.FullRect));
            var tuft = Cut(408,120,120,52);
            var fern = Cut(112,86,110,82);
            foreach (var box in FindObjectsOfType<BoxCollider2D>())
            {
                string n = box.name.Split(' ')[0];
                if (box.isTrigger || !(n.StartsWith("Cave_") || n.StartsWith("Shaft_Ledge") || n.StartsWith("TunnelPit_") || n == "TunnelFloor_B" || n == "Bedrock")) continue;
                Bounds b = box.bounds;
                boxes.Add(b);
                bool wall = n.Contains("Wall") || n == "Cave_UnderPitFill" || n == "Bedrock";
                bool ledge = !wall && b.size.y < 1.05f && n != "TunnelPit_Floor";
                const float pad = .5f;
                var mesh = new Mesh { vertices = new[] { new Vector3(b.min.x-pad,b.min.y-pad),new Vector3(b.min.x-pad,b.max.y+pad),
                    new Vector3(b.max.x+pad,b.max.y+pad),new Vector3(b.max.x+pad,b.min.y-pad) }, triangles = new[] { 0,1,2,0,2,3 } };
                mesh.RecalculateBounds();
                var r = Draw("Stone "+n,mesh,stone,wall ? 0 : 1,ledge ? -.01f : 0);
                block.SetVector("_Box",new Vector4(b.center.x,b.center.y,b.extents.x,b.extents.y));
                block.SetFloat("_Kind",wall ? 2 : ledge ? 0 : 1);
                r.SetPropertyBlock(block);
                if (b.center.x < 67) buried.Add(r);
                if (wall) continue;
                // A few plants, never at the very edge of a jump.
                for (float x=b.min.x+.55f;x<b.max.x-.45f;x+=1.9f+.9f*Mathf.Abs(Mathf.Sin(x*1.7f)))
                {
                    bool tall = Mathf.Repeat(x*.37f,1) > .68f && b.size.x > 3;
                    var s = new GameObject("Cave plant").AddComponent<SpriteRenderer>();
                    s.transform.SetParent(transform,false);
                    s.sprite = tall ? fern : tuft;
                    s.flipX = Mathf.Sin(x*5) > 0;
                    s.color = new Color(.62f,.78f,.66f);
                    s.sortingOrder = 1;
                    s.transform.position = new Vector3(x,b.max.y-.03f,-.02f);
                    s.transform.localScale = Vector3.one*(tall ? .62f : .52f);
                }
            }
            // Tiles, ferns and speckled fills that ChapterScenery placed on the same boxes.
            foreach (Transform t in scenery)
            {
                if (!t.TryGetComponent<SpriteRenderer>(out var s)) continue;
                if (!(t.name.StartsWith("Tile_1") || t.name.StartsWith("Object_") || t.name.StartsWith("Branch") || t.name == "mossy_rock")) continue;
                Vector2 c = s.bounds.center;
                foreach (var b in boxes)
                    if (c.x > b.min.x-.6f && c.x < b.max.x+.6f && c.y > b.min.y-2.1f && c.y < b.max.y+.6f) { s.enabled = false; break; }
            }
        }

        // ---- every frame ----

        void LateUpdate()
        {
            if (!hill || !fill) return;
            // The turf colour changes at the cave mouth, so follow the hill.
            var now = hill.sharedMaterial;
            foreach (var part in hillParts) part.sharedMaterial = now;
            foreach (var (art,tex) in turf)
            {
                if (!paints.TryGetValue((now,tex),out var m))
                    paints[(now,tex)] = m = Own(new Material(now) { mainTexture = tex });
                art.sharedMaterial = m;
            }
            float open = fill.color.a;
            foreach (var r in buried) r.enabled = open < 1;
            var see = new Color(1,1,1,open);
            shadeFront ??= new MaterialPropertyBlock();
            shadeFront.SetColor("_RendererColor",see);
            back.SetPropertyBlock(shadeFront);
            front.SetPropertyBlock(shadeFront);
            low.SetPropertyBlock(shadeFront);
            wood.SetColor("_Shade",Color.Lerp(new Color(.05f,.10f,.14f),WoodShade,open));
            wood.SetColor("_Paper",Color.Lerp(new Color(.36f,.50f,.50f),WoodPaper,open));
            for (int i=0;i<motes.Count;i++)
            {
                float t = Mathf.Repeat(Time.time*.17f+i*.618f,1);
                float narrow = Mathf.Lerp(1.5f,.45f,Mathf.SmoothStep(0,1,t*1.6f));
                motes[i].transform.position = new Vector3(85+narrow*Mathf.Sin(i*2.4f+t*5),Mathf.Lerp(1.9f,-3.6f,t*t*.6f+t*.4f),0);
                motes[i].transform.localScale = Vector3.one*(.10f+.07f*(i%3));
                motes[i].color = new Color(1,.90f,.55f,open*.85f*Mathf.Sin(t*Mathf.PI));
            }
        }
        MaterialPropertyBlock shadeFront;

        void OnDestroy()
        {
            foreach (var item in owned) if (item) Destroy(item);
        }
    }
}
