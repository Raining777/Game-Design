using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace PassingLight
{
    // Level 02, drawing only: painted water currents and one continuous reef wall at the end.
    // Zones, forces and colliders are untouched.
    [DefaultExecutionOrder(700)]
    public sealed class Level02Reef : MonoBehaviour
    {
        readonly List<Object> owned = new List<Object>();
        readonly List<Flow> flows = new List<Flow>();

        internal static bool Ready => Resources.Load<Shader>("Level02Trial/Level02Flow");

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Watch()
        {
            SceneManager.sceneLoaded -= Install;
            SceneManager.sceneLoaded += Install;
        }

        static void Install(Scene scene, LoadSceneMode mode)
        {
            if (scene.name != "Level02") return;
            var root = new GameObject("Level02 reef");
            SceneManager.MoveGameObjectToScene(root,scene);
            root.AddComponent<Level02Reef>();
        }

        void Start()
        {
            if (Ready)
            {
                foreach (var c in FindObjectsOfType<WaterCurrent>()) AddFlow(c,Vector2.left,3f);
                foreach (var c in FindObjectsOfType<UnderwaterVent>())
                {
                    AddFlow(c,Vector2.up,4.4f);
                    var b = c.GetComponent<Collider2D>().bounds;
                    // The jet comes out of a cluster of tube sponges.
                    Grow(1690,508,150,168,1,new Vector2(b.center.x-.10f,-.06f),2.0f,0,false,1);
                    Grow(1690,508,150,168,1,new Vector2(b.center.x+.82f,-.10f),1.15f,0,true,.9f);
                }
            }
            Reef();
        }

        T Own<T>(T thing) where T : Object { owned.Add(thing); return thing; }

        void AddFlow(Component zone, Vector2 way, float speed)
        {
            if (zone.TryGetComponent<SpriteRenderer>(out var s)) s.forceRenderingOff = true;
            flows.Add(new Flow(this,zone.GetComponent<Collider2D>().bounds,way,speed,flows.Count));
        }

        MeshRenderer Draw(string label, Mesh mesh, Material paint, int order, Vector3 at)
        {
            var r = new GameObject(label).AddComponent<MeshRenderer>();
            r.transform.SetParent(transform,false);
            r.transform.position = at;
            r.gameObject.AddComponent<MeshFilter>().sharedMesh = Own(mesh);
            r.sharedMaterial = paint;
            r.sortingOrder = order;
            return r;
        }

        // ---- reef wall ----

        internal static float Shelf(int k, float x) =>
            k*3.3f-.7f+.52f*Mathf.Sin(x*.52f+k*2.1f)+.24f*Mathf.Sin(x*1.27f+k*4.7f)+.06f*Mathf.Sin(x*4.1f+k);

        void Reef()
        {
            var shader = Resources.Load<Shader>("Level02Trial/Level02Cliff");
            var rock = Resources.Load<Texture2D>("Level02Trial/Level02_Trial_GroundRock");
            Bounds? reef = null, wall = null;
            foreach (var box in FindObjectsOfType<BoxCollider2D>())
            {
                if (box.name.StartsWith("ClamReef")) reef = box.bounds;
                if (box.name == "Wall_RightBound") wall = box.bounds;
            }
            if (!shader || !rock || reef == null || wall == null) return;
            // The old look put the crab's boulder on top of a second cliff picture.
            foreach (var s in FindObjectsOfType<SpriteRenderer>())
                if (s.name.StartsWith("ClamReef art") || (s.name == "Cliff" && s.transform.parent && s.transform.parent.name == "Level02 backdrop trial"))
                    s.forceRenderingOff = true;
            var paint = Own(new Material(shader));
            paint.SetTexture("_Rock",rock);
            paint.SetTexture("_Moss",Resources.Load<Texture2D>("Level02Trial/Level02_Trial_GroundTop"));
            float left = reef.Value.min.x, right = wall.Value.min.x, top = reef.Value.max.y;
            paint.SetVector("_Edge",new Vector4(left,right,top-.25f,0));
            var mesh = new Mesh { name = "Reef wall",
                vertices = new[] { new Vector3(left-1,-6),new Vector3(left-1,32),new Vector3(right+22,32),new Vector3(right+22,-6) },
                triangles = new[] { 0,1,2,0,2,3 } };
            mesh.RecalculateBounds();
            Draw("Reef wall",mesh,paint,-2,Vector3.zero);

            // Corals stand on the lips near the open water.
            void OnShelf(int k, float x, int px, int py, int w, int h, int key, float wide, bool flip, float light) =>
                Grow(px,py,w,h,key,new Vector2(x,Shelf(k,x)-.16f),wide,-1,flip,light);
            OnShelf(1,left+1.5f,1800,420,172,160,2,1.7f,false,.95f);
            OnShelf(2,left+.95f,1595,86,264,178,0,1.9f,true,.80f);
            OnShelf(3,left+1.7f,1690,508,150,168,1,1.0f,false,.85f);
            OnShelf(4,left+.9f,1800,420,172,160,2,1.35f,true,.85f);
            Grow(1228,572,172,120,2,new Vector2(left-.7f,.02f),2.0f,-1,true,.95f);
        }

        void Grow(int px, int py, int w, int h, int key, Vector2 foot, float wide, int order, bool flip, float light)
        {
            var tex = Resources.Load<Texture2D>("Level02Trial/Level02_Trial_Mid");
            var shader = Resources.Load<Shader>("Level02Trial/Level02Growth");
            if (!tex || !shader) return;
            float k = tex.width/2012f;
            var rect = new Rect(px*k,tex.height-(py+h)*k,w*k,h*k);
            var art = Own(Sprite.Create(tex,rect,new Vector2(.5f,.06f),rect.width/wide,0,SpriteMeshType.FullRect));
            var paint = Own(new Material(shader));
            paint.SetFloat("_Key",key);
            paint.SetVector("_Rect",new Vector4(rect.x/tex.width,rect.y/tex.height,rect.width/tex.width,rect.height/tex.height));
            var s = new GameObject("Reef growth").AddComponent<SpriteRenderer>();
            s.transform.SetParent(transform,false);
            s.transform.position = new Vector3(foot.x,foot.y,-.02f);
            s.sprite = art;
            s.sharedMaterial = paint;
            s.sortingOrder = order;
            s.flipX = flip;
            s.color = new Color(light*.92f,light,light,1);
        }

        void LateUpdate()
        {
            var cam = Camera.main;
            if (!cam) return;
            foreach (var f in flows) f.Tick(Time.time,cam);
        }

        void OnDestroy()
        {
            foreach (var o in owned) if (o) Destroy(o);
        }

        // ---- currents ----

        sealed class Flow
        {
            const int Steps = 72, Window = 34;
            readonly Bounds area;
            readonly Vector2 along, across;
            readonly float length, width, speed;
            readonly int gusts, bits, seed;
            readonly Vector2[][] paths;
            readonly float[] straight;
            readonly Mesh strokes, floats;
            readonly Vector3[] strokePoints, bitPoints;
            readonly Color[] strokeTint, bitTint;
            readonly bool rising;

            static float Rand(float i) => Mathf.Repeat(Mathf.Sin(i*39.37f+8.2f)*4375.3f,1f);

            public Flow(Level02Reef set, Bounds area, Vector2 way, float speed, int seed)
            {
                this.area = area; this.speed = speed; this.seed = seed*31+5;
                along = way; across = new Vector2(-way.y,way.x);
                rising = Mathf.Abs(way.y) > .5f;
                length = rising ? area.size.y : area.size.x;
                width = rising ? area.size.x : area.size.y;
                var shader = Resources.Load<Shader>("Level02Trial/Level02Flow");
                Material Paint(int kind)
                {
                    var m = set.Own(new Material(shader));
                    m.SetFloat("_Kind",kind);
                    m.SetVector("_Size",new Vector4(length,width,speed,0));
                    return m;
                }

                // Soft body of water, exactly as large as the zone that pushes.
                Vector2 start = (Vector2)area.center-along*length/2;
                var body = new Mesh { name = "Current body",
                    vertices = new Vector3[] { start-across*width/2,start+across*width/2,start+along*length+across*width/2,start+along*length-across*width/2 },
                    uv = new[] { new Vector2(0,-1),new Vector2(0,1),new Vector2(length,1),new Vector2(length,-1) },
                    colors = new[] { Color.white,Color.white,Color.white,Color.white },
                    triangles = new[] { 0,1,2,0,2,3 } };
                body.RecalculateBounds();
                set.Draw("Current body",body,Paint(0),-1,Vector3.zero);

                gusts = Mathf.Clamp(Mathf.RoundToInt(area.size.x*area.size.y/6.5f),4,9);
                paths = new Vector2[gusts][];
                straight = new float[gusts];
                for (int g = 0; g < gusts; g++) paths[g] = Gust(g);
                strokePoints = new Vector3[gusts*Window*2];
                strokeTint = new Color[strokePoints.Length];
                var uv = new Vector2[strokePoints.Length];
                var tris = new List<int>();
                for (int g = 0; g < gusts; g++)
                    for (int i = 0; i < Window; i++)
                    {
                        int v = (g*Window+i)*2;
                        uv[v] = new Vector2(i*.3f+g,0); uv[v+1] = new Vector2(i*.3f+g,1);
                        if (i > 0) tris.AddRange(new[] { v-2,v-1,v,v,v-1,v+1 });
                    }
                strokes = new Mesh { name = "Current strokes", vertices = strokePoints, uv = uv, triangles = tris.ToArray() };
                strokes.MarkDynamic();
                set.Draw("Current strokes",strokes,Paint(1),2,Vector3.zero);

                bits = rising ? 26 : Mathf.Clamp(Mathf.RoundToInt(area.size.x*1.6f),8,24);
                bitPoints = new Vector3[bits*4];
                bitTint = new Color[bits*4];
                uv = new Vector2[bits*4];
                tris.Clear();
                for (int i = 0; i < bits; i++)
                {
                    float o = Weed(i) ? 2 : 0;
                    int v = i*4;
                    uv[v] = new Vector2(o,0); uv[v+1] = new Vector2(o,1); uv[v+2] = new Vector2(o+1,1); uv[v+3] = new Vector2(o+1,0);
                    tris.AddRange(new[] { v,v+1,v+2,v,v+2,v+3 });
                }
                floats = new Mesh { name = "Current bubbles", vertices = bitPoints, uv = uv, triangles = tris.ToArray() };
                floats.MarkDynamic();
                set.Draw("Current bubbles",floats,Paint(2),2,Vector3.zero);
            }

            bool Weed(int i) => !rising && i%3 == 1;

            // A long wave that rolls up into a curl at its head.
            Vector2[] Gust(int g)
            {
                float run = Mathf.Clamp(length*Mathf.Lerp(.30f,.48f,Rand(g+seed)),1.1f,rising ? 3.4f : 5.6f);
                float radius = Mathf.Lerp(.26f,.44f,Rand(g*3+seed));
                float curl = radius*2*Mathf.PI*.95f, step = (run+curl)/(Steps-1);
                float turn = g%2 == 0 ? 1 : -1;
                straight[g] = run/(run+curl);
                var path = new Vector2[Steps];
                float heading = 0, phase = Rand(g*7+seed)*6;
                Vector2 at = Vector2.zero;
                for (int i = 0; i < Steps; i++)
                {
                    path[i] = at;
                    float s = i*step;
                    if (s < run) heading = .24f*Mathf.Sin(s*1.55f+phase)*Mathf.SmoothStep(1,0,Mathf.InverseLerp(run*.7f,run,s));
                    else heading += turn*step/(radius*Mathf.Lerp(1.25f,.42f,(s-run)/curl));
                    at += new Vector2(Mathf.Cos(heading),Mathf.Sin(heading))*step;
                }
                return path;
            }

            public void Tick(float t, Camera cam)
            {
                Vector2 view = cam.transform.position;
                float h = cam.orthographicSize+2, w = h*cam.aspect;
                if (Mathf.Abs(area.center.x-view.x) > area.extents.x+w || Mathf.Abs(area.center.y-view.y) > area.extents.y+h) return;
                Vector2 origin = (Vector2)area.center-along*length/2;

                for (int g = 0; g < gusts; g++)
                {
                    float total = paths[g][Steps-1].x, period = 2.6f+1.3f*Rand(g*5+seed);
                    float clock = t/period+Rand(g*11+seed), turn = Mathf.Floor(clock), life = clock-turn;
                    // New place in the stream on every pass, spread evenly over its width.
                    float lane = (Mathf.Repeat(g*.618f+turn*.382f+.13f,1)-.5f)*width*.74f;
                    float from = Mathf.Lerp(.02f,Mathf.Max(.04f,1-(total+1.0f)/length),Rand(g*2+turn*1.7f+seed))*length;
                    float drift = life*1.0f;
                    float head = Mathf.Lerp(.08f,1.22f,1-(1-life)*(1-life)*.55f-.45f*(1-life));
                    float tail = head-Mathf.Lerp(.30f,.52f,life);
                    float show = Mathf.SmoothStep(0,1,life*6)*Mathf.SmoothStep(0,1,(1-life)*3.2f);
                    var hue = Color.Lerp(new Color(.86f,1,.97f),new Color(.62f,.95f,.90f),Rand(g+seed*3));
                    for (int i = 0; i < Window; i++)
                    {
                        float q = i/(Window-1f), s = Mathf.Clamp01(Mathf.Lerp(tail,head,q))*(Steps-1);
                        int k = Mathf.Min(Steps-2,(int)s);
                        Vector2 a = paths[g][k], d = paths[g][k+1]-a, p = a+d*(s-k);
                        d.Normalize();
                        float half = .062f*Mathf.Pow(q,.65f)*Mathf.Sqrt(Mathf.Clamp01((1-q)*7))*(1.15f-.35f*Rand(g*13));
                        Vector2 n = new Vector2(-d.y,d.x)*half;
                        int v = (g*Window+i)*2;
                        strokePoints[v] = World(origin,p+n,from+drift,lane);
                        strokePoints[v+1] = World(origin,p-n,from+drift,lane);
                        var c = hue; c.a = .78f*show*Mathf.SmoothStep(0,1,q*1.6f);
                        strokeTint[v] = strokeTint[v+1] = c;
                    }
                }
                strokes.vertices = strokePoints;
                strokes.colors = strokeTint;
                strokes.bounds = area;

                for (int i = 0; i < bits; i++)
                {
                    bool weed = Weed(i);
                    float pace = speed*Mathf.Lerp(.42f,.85f,Rand(i*3+seed));
                    float trip = t*pace/length+Rand(i+seed), lap = Mathf.Floor(trip), u = trip-lap;
                    float side = (Rand(i*7+lap*1.3f+seed)-.5f)*.84f;
                    // Bubbles leave the sponge close together and spread as they climb.
                    if (rising) side *= Mathf.Lerp(.34f,1,Mathf.SmoothStep(0,1,u*1.5f));
                    float sway = .13f*Mathf.Sin(t*2.2f+i*2.4f)+.06f*Mathf.Sin(t*4.1f+i);
                    float size = weed ? .17f+.08f*Rand(i*5) : (rising ? .06f+.13f*Rand(i*5)*Rand(i*9) + .05f*u : .045f+.075f*Rand(i*5));
                    Vector2 p = World(origin,Vector2.zero,u*length,side*width+sway);
                    float spin = weed ? t*(1.1f+Rand(i))+i : .12f*Mathf.Sin(t*5+i);
                    Vector2 x = new Vector2(Mathf.Cos(spin),Mathf.Sin(spin))*size, y = new Vector2(-x.y,x.x)*(weed ? .8f : 1+.10f*Mathf.Sin(t*6+i));
                    int v = i*4;
                    bitPoints[v] = p-x-y; bitPoints[v+1] = p-x+y; bitPoints[v+2] = p+x+y; bitPoints[v+3] = p+x-y;
                    var c = weed ? new Color(.16f,.46f,.36f) : new Color(.86f,1,.98f);
                    c.a = Mathf.Clamp01(u*(rising ? 14 : 7))*Mathf.Clamp01((1-u)*6)*(weed ? .85f : .90f);
                    bitTint[v] = bitTint[v+1] = bitTint[v+2] = bitTint[v+3] = c;
                }
                floats.vertices = bitPoints;
                floats.colors = bitTint;
                floats.bounds = area;
            }

            Vector2 World(Vector2 origin, Vector2 p, float u, float v) => origin+along*(u+p.x)+across*(v+p.y);
        }
    }
}
