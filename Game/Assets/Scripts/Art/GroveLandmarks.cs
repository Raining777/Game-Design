using System.Collections.Generic;
using UnityEngine;

namespace PassingLight
{
    // Level 3 set pieces built from the trunk painting: the rising root pillar, the
    // divider above the second bark door, the two spring branches and the tree heart.
    // Artwork only. Colliders and light logic stay on the original objects.
    // Trunk columns: 352 and 505 are the shaft edges, 428 its centre.
    internal sealed class GroveLandmarks
    {
        const int ShaftTop = 1010, ShaftEnd = 1350;
        static readonly Color Warm = new Color(.86f,.86f,.80f), Cool = new Color(.66f,.71f,.76f);
        readonly MoonlitTerrain trunk;
        readonly GroveGrowth art;
        readonly Material wood, light;
        readonly List<Pillar> pillars = new List<Pillar>();
        readonly List<Spring> springs = new List<Spring>();
        readonly List<(LightReceiver door, SpriteRenderer bud, SpriteRenderer sprout)> knots =
            new List<(LightReceiver, SpriteRenderer, SpriteRenderer)>();
        Heart heart;

        internal GroveLandmarks(MoonlitTerrain trunk, GroveGrowth art, Material sprite)
        {
            this.trunk = trunk;
            this.art = art;
            wood = new Material(sprite) { mainTexture = Resources.Load<Texture2D>("Grove/GrowingWood") };
            light = new Material(Resources.Load<Shader>("Grove/HeartLight"));
        }

        internal void Tick(float t)
        {
            foreach (var p in pillars) p.Tick();
            foreach (var s in springs) s.Tick();
            foreach (var k in knots)
            {
                if (!k.door) continue;
                float open = Mathf.MoveTowards(k.sprout.color.a, k.door.IsAwake ? 1 : 0, Time.deltaTime*3);
                k.sprout.color = new Color(1,1,1,open);
                k.bud.color = new Color(1,1,1,1-open);
            }
            heart?.Tick(t);
        }

        internal void Dispose()
        {
            Object.Destroy(wood);
            Object.Destroy(light);
        }

        // ---- mesh helpers ----

        static Mesh Sheet(string name, Texture tex, (float x, int px, float a)[] cols, (float y, int px, float a)[] rows, Color tint, float moss = 0)
        {
            int w = cols.Length, h = rows.Length;
            var points = new Vector3[w*h];
            var uv = new Vector2[w*h];
            var colors = new Color[w*h];
            var tris = new List<int>();
            for (int j=0;j<h;j++)
            for (int i=0;i<w;i++)
            {
                int v = j*w+i;
                points[v] = new Vector3(cols[i].x,rows[j].y,0);
                uv[v] = new Vector2((float)cols[i].px/tex.width,1f-(float)rows[j].px/tex.height);
                colors[v] = new Color(tint.r,tint.g,tint.b,cols[i].a*rows[j].a);
                // Sunlit moss on the walking surface, matching the painted ledges.
                if (moss > 0 && j < 3) colors[v] = Color.Lerp(colors[v],new Color(1.38f,1.42f,.80f,colors[v].a),moss*(j<2 ? 1 : .6f));
                if (i>0 && j>0) tris.AddRange(new[] { v-w-1,v-w,v,v-w-1,v,v-1 });
            }
            return new Mesh { name = name, vertices = points, uv = uv, colors = colors, triangles = tris.ToArray() };
        }

        // Twisted bark along a path. The painted silhouette supplies the uneven edges.
        Mesh Root(string name, List<Vector2> path, System.Func<float,float> half, System.Func<float,Color> tint, float grain = 0) =>
            Ribbon(name,trunk.Bark.mainTexture,path,half,tint,grain);

        internal static Mesh Ribbon(string name, Texture tex, List<Vector2> path, System.Func<float,float> half, System.Func<float,Color> tint, float grain)
        {
            int n = path.Count;
            var points = new Vector3[n*2];
            var uv = new Vector2[n*2];
            var colors = new Color[n*2];
            var tris = new List<int>();
            float along = grain;
            float scale = 150f/(2*half(0));
            for (int i=0;i<n;i++)
            {
                float t = i/(n-1f);
                if (i>0) along += (path[i]-path[i-1]).magnitude*scale;
                Vector2 d = (path[Mathf.Min(n-1,i+1)]-path[Mathf.Max(0,i-1)]).normalized;
                Vector2 side = new Vector2(-d.y,d.x)*half(t)*1.2f;
                float row = ShaftTop+Mathf.PingPong(along,ShaftEnd-ShaftTop);
                for (int k=0;k<2;k++)
                {
                    points[i*2+k] = path[i]+side*(k==0?1:-1);
                    uv[i*2+k] = new Vector2((k==0?337f:520f)/tex.width,1f-row/tex.height);
                    colors[i*2+k] = tint(t);
                }
                if (i==0) continue;
                int v = i*2;
                tris.AddRange(new[] { v-2,v,v+1,v-2,v+1,v-1 });
            }
            return new Mesh { name = name, vertices = points, uv = uv, colors = colors, triangles = tris.ToArray() };
        }

        internal static List<Vector2> Curve(Vector2 a, Vector2 b, Vector2 c, Vector2 d, int steps = 20)
        {
            var path = new List<Vector2>();
            for (int i=0;i<=steps;i++)
            {
                float t = i/(float)steps, u = 1-t;
                path.Add(u*u*u*a+3*u*u*t*b+3*u*t*t*c+t*t*t*d);
            }
            return path;
        }

        // Moss head whose branches run down into a shaft of half width "neck".
        Mesh Crown(string name, float wide, float neck, float depth, Color tint) =>
            Sheet(name,trunk.Bark.mainTexture,
                new[] { (-wide,24,1f),(-wide*.86f,110,1f),(-Mathf.Lerp(neck,wide,.42f),250,1f),(-neck,352,1f),(0f,428,1f),
                        (neck,505,1f),(Mathf.Lerp(neck,wide,.42f),610,1f),(wide*.86f,775,1f),(wide,868,1f) },
                new[] { (depth*.12f,780,1f),(0f,812,1f),(-depth*.36f,868,1f),(-depth*.62f,925,1f),(-depth,1010,1f),(-depth-.22f,1050,0f) },tint,1);

        // ---- divider and second bark door ----

        internal void Divider(SpriteRenderer source)
        {
            Bounds b = source.TryGetComponent<Collider2D>(out var box) ? box.bounds : source.bounds;
            source.forceRenderingOff = true;
            Vector3 top = new Vector3(b.center.x,b.max.y,0);
            var shaft = new List<Vector2>();
            for (int i=0;i<=24;i++) shaft.Add(new Vector2(0,Mathf.Lerp(-.5f,-b.size.y+.9f,i/24f)));
            trunk.Attach(Root("Divider bark",shaft,_=>b.extents.x,t=>new Color(Cool.r,Cool.g,Cool.b,Mathf.Clamp01((1-t)*4)),120),trunk.Bark,-2,top);
            trunk.Attach(Crown("Divider crown",b.extents.x*1.3f,b.extents.x,.95f,Color.Lerp(Cool,Warm,.6f)),trunk.Bark,-1,top);
            // Torn lower end above the doorway, with the painted twig.
            const float k = .0053f;
            float X(int px) => (px-436)*k;
            trunk.Attach(Sheet("Divider stump",trunk.Bark.mainTexture,
                new[] { (X(300),300,1f),(X(436),436,1f),(X(616),616,1f) },
                new[] { (2.35f,20,0f),(1.75f,120,1f),(.66f,310,1f),(-.16f,458,1f) },Cool),trunk.Bark,-1,
                new Vector3(b.center.x,b.min.y,0));
        }

        // The knot stays on the divider, so it marks the doorway open or closed.
        internal void DoorKnot(LightReceiver door, float y)
        {
            SpriteRenderer Add(Sprite s, float size)
            {
                var sr = GroveGrowth.Layer(door.transform.parent,s,1);
                sr.transform.position = new Vector3(door.transform.position.x,y,0);
                sr.transform.localScale = Vector3.one*size;
                return sr;
            }
            var bud = Add(art.Closed,.62f);
            bud.transform.localRotation = Quaternion.Euler(0,0,90);
            knots.Add((door,bud,Add(art.Opened,.56f)));
        }

        // ---- rising pillar ----

        internal void Rise(GrowingRoot root) => pillars.Add(new Pillar(this,root));

        sealed class Pillar
        {
            const int Steps = 44;
            readonly GrowingRoot root;
            readonly Mesh shaft;
            readonly Renderer body, crown, feet;
            readonly Vector3[] points = new Vector3[(Steps+1)*2];
            readonly Vector2[] uv = new Vector2[(Steps+1)*2];
            readonly Texture tex;
            float drawn = -1;

            public Pillar(GroveLandmarks set, GrowingRoot root)
            {
                this.root = root;
                tex = set.trunk.Bark.mainTexture;
                float half = root.MovingPlatform.localScale.y*.5f+.10f;
                var path = new List<Vector2>();
                for (int i=0;i<=Steps;i++) path.Add(new Vector2(0,-i*.1f));
                shaft = set.Root("Pillar bark",path,_=>half,_=>Warm);
                shaft.MarkDynamic();
                shaft.vertices.CopyTo(points,0);
                shaft.uv.CopyTo(uv,0);
                body = set.trunk.Attach(shaft,set.trunk.Bark,0,Vector3.zero,root.transform);
                crown = set.trunk.Attach(set.Crown("Pillar crown",half*1.95f,half,.72f,new Color(1.05f,1.08f,.86f)),set.trunk.Bark,1,Vector3.zero,root.transform);
                // Roots spread over the moss, shorter on the side of the drop.
                feet = set.trunk.Attach(Sheet("Pillar roots",tex,
                    new[] { (-half-.95f,90,1f),(-half-.38f,235,1f),(-half*1.02f,340,1f),(0f,428,1f),(half*.96f,540,1f),(half,640,1f),(half+.05f,798,1f) },
                    new[] { (1.15f,1440,0f),(.86f,1520,1f),(.5f,1610,1f),(.2f,1690,1f),(-.02f,1752,1f),(-.08f,1774,1f) },Warm),
                    set.trunk.Bark,2,Vector3.zero,root.transform);
            }

            public void Tick()
            {
                if (!root) return;
                bool solid = root.Solid && root.Solid.enabled;
                body.enabled = crown.enabled = feet.enabled = solid;
                float length = root.MovingPlatform.localScale.x;
                if (!solid || Mathf.Approximately(length,drawn)) return;
                drawn = length;
                // The grain is fixed to the tip, so new bark slides out of the ground.
                float half = Mathf.Abs(points[0].x)/1.2f, bottom = Mathf.Max(.45f,length-.55f);
                for (int i=0;i<=Steps;i++)
                {
                    float down = bottom*i/Steps;
                    float row = ShaftTop+Mathf.PingPong(down*75f/half,ShaftEnd-ShaftTop);
                    for (int k=0;k<2;k++)
                    {
                        points[i*2+k].y = length-.55f-down+.02f;
                        uv[i*2+k].y = 1f-row/tex.height;
                    }
                }
                shaft.vertices = points;
                shaft.uv = uv;
                shaft.RecalculateBounds();
                crown.transform.localPosition = Vector3.up*length;
                feet.transform.localScale = new Vector3(1,Mathf.Clamp01(length/1.6f),1);
            }
        }

        // ---- spring branch ----

        internal void Springy(BendingBranch branch, SpriteRenderer source)
        {
            source.forceRenderingOff = true;
            springs.Add(new Spring(this,branch,source.transform));
        }

        sealed class Spring
        {
            readonly BendingBranch branch;
            readonly Transform coil, tip;
            readonly Quaternion rest;

            public Spring(GroveLandmarks set, BendingBranch branch, Transform bar)
            {
                this.branch = branch;
                rest = branch.transform.rotation;
                float length = bar.localScale.x, top = bar.localPosition.y+bar.localScale.y*.5f;
                // Mossy limb, thick at the trunk and thin at the tip. The walking line stays straight.
                const int n = 24;
                var points = new List<Vector3>();
                var uv = new List<Vector2>();
                var colors = new List<Color>();
                var tris = new List<int>();
                var tex = set.wood.mainTexture;
                for (int i=0;i<=n;i++)
                {
                    float t = i/(float)n, x = Mathf.Lerp(-.26f,length+.16f,t);
                    float k = Mathf.Lerp(.0150f,.0062f,Mathf.Pow(t,.7f));
                    float px = Mathf.Lerp(470,1508,t);
                    for (int j=0;j<2;j++)
                    {
                        float row = j==0 ? 494 : 556;
                        points.Add(new Vector3(x,top+(512-row)*k,0));
                        uv.Add(new Vector2(px/tex.width,1-row/tex.height));
                        colors.Add(new Color(1,1,1,Mathf.Clamp01(t*14)));
                    }
                    if (i==0) continue;
                    int v = i*2;
                    tris.AddRange(new[] { v-2,v,v+1,v-2,v+1,v-1 });
                }
                var limb = new Mesh { name = "Spring limb" };
                limb.SetVertices(points); limb.SetUVs(0,uv); limb.SetColors(colors); limb.SetTriangles(tris,0);
                set.trunk.Attach(limb,set.wood,0,Vector3.zero,branch.transform);

                // A coiled tendril under the outer half shows where the branch loads up.
                var loops = new List<Vector2>();
                for (int i=0;i<=150;i++)
                {
                    float t = i/150f, a = t*Mathf.PI*2*5.5f;
                    float swell = Mathf.Sin(Mathf.PI*Mathf.Clamp01(t*1.02f));
                    loops.Add(new Vector2(Mathf.Lerp(-.78f,.78f,t)+.14f*Mathf.Sin(a)*swell,-.22f*swell+.22f*swell*Mathf.Cos(a)));
                }
                var vine = set.trunk.Attach(set.Root("Spring tendril",loops,t=>Mathf.Lerp(.030f,.062f,Mathf.Sin(Mathf.PI*t)),
                    t=>Color.Lerp(new Color(1.5f,1.9f,.62f),new Color(1.95f,1.75f,.6f),t)),set.trunk.Bark,-1,Vector3.zero,branch.transform);
                coil = vine.transform;
                coil.localPosition = new Vector3(length*.70f,top-.22f,0);

                tip = new GameObject("Spring tip").transform;
                tip.SetParent(branch.transform,false);
                tip.localPosition = new Vector3(length+.05f,top-.07f,0);
                for (int i=0;i<3;i++)
                {
                    var leaf = GroveGrowth.Layer(tip,set.art.TipLeaf,i==1 ? 1 : 0);
                    leaf.transform.localRotation = Quaternion.Euler(0,0,new[] { 8f,38f,72f }[i]);
                    float size = new[] { .62f,.78f,.56f }[i];
                    leaf.transform.localScale = new Vector3(size,size*1.5f,1);
                    leaf.transform.localPosition = leaf.transform.localRotation*Vector3.right*size*.5f;
                }
            }

            public void Tick()
            {
                if (!branch) return;
                float bend = Mathf.DeltaAngle((Quaternion.Inverse(rest)*branch.transform.rotation).eulerAngles.z,0);
                coil.localScale = new Vector3(1,1-Mathf.Clamp(bend/25f,-.35f,.6f)*.8f,1);
                tip.localRotation = Quaternion.Euler(0,0,bend*.8f);
            }
        }

        // ---- tree heart ----

        internal void Core(TreeHeart source, Sprite seed, Sprite glow, Material haze) => heart = new Heart(this,source,seed,glow,haze);

        sealed class Heart
        {
            const int Sockets = 9;
            readonly TreeHeart source;
            readonly Material light;
            readonly SpriteRenderer halo, core;
            readonly SpriteRenderer[] seeds = new SpriteRenderer[Sockets], glows = new SpriteRenderer[Sockets];
            readonly float[] filled = new float[Sockets];
            readonly float seedSize;
            float power = .35f, awake;

            public Heart(GroveLandmarks set, TreeHeart source, Sprite seed, Sprite glow, Material haze)
            {
                this.source = source;
                light = set.light;
                var holder = new GameObject("Tree heart art").transform;
                holder.SetParent(source.transform,false);
                Renderer Bark(Mesh m, int order) => set.trunk.Attach(m,set.trunk.Bark,order,Vector3.zero,holder);
                SpriteRenderer Dot(Sprite s, Vector2 at, float width, int order)
                {
                    var sr = GroveGrowth.Layer(holder,s,order);
                    if (s == glow) sr.sharedMaterial = haze; // Feathered to the edge of the quad.
                    sr.transform.localPosition = at;
                    sr.transform.localScale = Vector3.one*(width/s.bounds.size.x);
                    return sr;
                }
                // Floor is .75 below the light point.
                Color dark = new Color(.98f,.86f,.70f), lit = new Color(1.34f,1.12f,.78f);
                halo = Dot(glow,new Vector2(0,.5f),5.2f,-2);

                var quad = new Mesh { name = "Heart light", vertices = new[] { new Vector3(-1.5f,-1.1f),new Vector3(-1.5f,2.0f),new Vector3(1.5f,2.0f),new Vector3(1.5f,-1.1f) },
                    uv = new[] { new Vector2(-1.42f,-1.32f),new Vector2(-1.42f,1.5f),new Vector2(1.42f,1.5f),new Vector2(1.42f,-1.32f) }, triangles = new[] { 0,1,2,0,2,3 } };
                set.trunk.Attach(quad,light,-1,Vector3.zero,holder);

                for (int side=-1;side<=1;side+=2)
                {
                    float Side(float x) => side*x;
                    // Two roots rise from the floor and close into a heart, curling in at the top.
                    var path = new List<Vector2>();
                    for (int i=0;i<=46;i++)
                    {
                        float a = Mathf.PI*(1-i/46f*.965f), s = Mathf.Sin(a);
                        float x = 16*s*s*s, y = 13*Mathf.Cos(a)-5*Mathf.Cos(2*a)-2*Mathf.Cos(3*a)-Mathf.Cos(4*a);
                        path.Add(new Vector2(Side(x*.079f),y*.079f+.62f));
                    }
                    var end = path[path.Count-1];
                    for (int i=1;i<=16;i++)
                    {
                        float a = i/16f*Mathf.PI*1.55f, r = .20f*(1-.45f*i/16f);
                        path.Add(end+new Vector2(Side(r*(1-Mathf.Cos(a))),-r*Mathf.Sin(a)));
                    }
                    Bark(set.Root("Heart root",path,t=>Mathf.Lerp(.27f,.065f,Mathf.Pow(t,.8f)),t=>Color.Lerp(dark,lit,t),side<0?0:210),side<0?1:0);
                    // Feet gripping the floor.
                    Bark(set.Root("Heart foot",Curve(new Vector2(Side(.12f),-.36f),new Vector2(Side(.42f),-.46f),new Vector2(Side(.62f),-.74f),new Vector2(Side(1.32f),-.755f)),
                        t=>Mathf.Lerp(.17f,.012f,t),t=>
                        { var c = Color.Lerp(dark,new Color(.9f,1.0f,.62f),t); c.a = Mathf.Clamp01(t*5); return c; },90),1);
                    // Arch that carries the seeds.
                    var foot = Rim(Side(Mathf.Cos(.06f)),-Mathf.Sin(.06f));
                    var arch = Curve(new Vector2(Side(.92f),-.74f),new Vector2(Side(1.35f),-.70f),foot+Vector2.down*.62f,foot);
                    for (int i=1;i<=26;i++)
                    {
                        float a = Mathf.Lerp(-2,88,i/26f)*Mathf.Deg2Rad;
                        arch.Add(Rim(Side(Mathf.Cos(a)),Mathf.Sin(a)));
                    }
                    Bark(set.Root("Seed arch",arch,t=>Mathf.Lerp(.115f,.05f,t),t=>Color.Lerp(dark,lit,t*.6f),side<0?60:300),-1);
                }
                for (int i=0;i<Sockets;i++)
                {
                    float a = Mathf.Lerp(172,8,i/(Sockets-1f))*Mathf.Deg2Rad;
                    Vector2 at = Rim(Mathf.Cos(a),Mathf.Sin(a));
                    glows[i] = Dot(glow,at,1.05f,0);
                    // A small root curls into a cup, dark until its seed arrives.
                    Dot(glow,at,.62f,1).color = new Color(.10f,.045f,.02f,.95f);
                    var ring = new List<Vector2>();
                    for (int k=0;k<=26;k++)
                    {
                        float b = a-Mathf.PI*.5f+k/26f*Mathf.PI*2.35f, r = .245f-.055f*k/26f;
                        ring.Add(at+r*new Vector2(Mathf.Cos(b),Mathf.Sin(b)));
                    }
                    Bark(set.Root("Seed cup",ring,q=>Mathf.Lerp(.062f,.018f,q),q=>Color.Lerp(dark,lit,q),i*47),1);
                    seeds[i] = Dot(seed,at+Vector2.up*.03f,.46f,2);
                    seedSize = seeds[i].transform.localScale.x;
                    filled[i] = i<Sockets-3 ? 1 : 0;
                }
                core = Dot(seed,new Vector2(0,.36f),1.04f,1);
                Tick(0);
            }

            static Vector2 Rim(float x, float y) => new Vector2(x*1.84f,.42f+y*1.98f);

            public void Tick(float t)
            {
                if (!source) return;
                var progress = LevelProgress.Current;
                int have = progress ? progress.SeedCount : 0, need = progress ? Mathf.Max(1,progress.RequiredSeeds) : 3;
                awake = Mathf.MoveTowards(awake,source.IsAwake ? 1 : 0,Time.unscaledDeltaTime*1.4f);
                // Six seeds came from the first two levels. The last three join as they are found.
                for (int i=0;i<Sockets;i++)
                {
                    bool on = i<Sockets-3 || (i-(Sockets-3)+1)*need <= have*3;
                    filled[i] = Mathf.MoveTowards(filled[i],on ? 1 : 0,Time.unscaledDeltaTime*2.2f);
                    float beat = .5f+.5f*Mathf.Sin(t*1.9f-i*.6f);
                    seeds[i].color = new Color(1,1,1,filled[i]);
                    seeds[i].transform.localScale = Vector3.one*seedSize*(.55f+.45f*filled[i]+.10f*awake);
                    glows[i].color = new Color(1,.72f,.28f,filled[i]*(.34f+.14f*beat+.36f*awake));
                }
                float pulse = .5f+.5f*Mathf.Sin(t*2.1f);
                float target = Mathf.Lerp(.34f+.12f*have/need+(have>=need ? .22f+.12f*pulse : .04f*pulse),1.35f,awake);
                power = Mathf.MoveTowards(power,target,Time.unscaledDeltaTime*1.6f);
                light.SetFloat("_Power",power);
                halo.color = new Color(1,.66f,.24f,.10f+.17f*power);
                halo.transform.localScale = Vector3.one*(5.2f+3.4f*awake+.2f*pulse)/halo.sprite.bounds.size.x;
                float tone = Mathf.Lerp(.72f,1,Mathf.Clamp01(power));
                core.color = new Color(tone,tone*.97f,tone*.92f,1);
                core.transform.localScale = Vector3.one*((1.04f+.03f*pulse+.14f*awake)/core.sprite.bounds.size.x);
            }
        }
    }
}
