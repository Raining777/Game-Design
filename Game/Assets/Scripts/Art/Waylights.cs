using System.Collections.Generic;
using UnityEngine;

namespace PassingLight
{
    // Checkpoint artwork for every level: a crooked stem with three bell flowers.
    // They sleep until the hero passes, then open and light one after another.
    // Triggers, sounds and saved progress stay on CheckpointNotifier.
    internal sealed class Waylights
    {
        static readonly int Lit = Shader.PropertyToID("_Lit"), Grain = Shader.PropertyToID("_Grain"), Halo = Shader.PropertyToID("_Halo");
        readonly List<Lamp> lamps = new List<Lamp>();
        readonly List<Object> owned = new List<Object>();
        readonly Texture bark;
        readonly Material stem, petals, kelp;
        readonly Sprite blade;
        readonly bool sea;

        internal Waylights(int chapter, Material moss)
        {
            sea = chapter == 2;
            kelp = moss;
            bark = Resources.Load<Texture2D>("Grove/MoonBarkEntrance");
            stem = Own(new Material(Shader.Find("Sprites/Default")) { mainTexture = bark });
            petals = Own(new Material(Resources.Load<Shader>("Grove/BellLight")));
            if (sea)
            {
                petals.SetColor("_Petal",new Color(1,.90f,.93f));
                petals.SetColor("_Shade",new Color(.62f,.36f,.62f));
                petals.SetColor("_Calyx",new Color(.20f,.58f,.56f));
            }
            var sheet = Resources.Load<Texture2D>("Grove/LeafPlatforms");
            blade = Own(Sprite.Create(sheet,new Rect(118,sheet.height-442-140,540,140),new Vector2(.03f,.6f),540,0,SpriteMeshType.FullRect));
            blade.name = "Waylight leaf";
        }

        T Own<T>(T item) where T : Object { owned.Add(item); return item; }

        internal void Add(CheckpointNotifier point)
        {
            var sprout = point.transform.Find("Sprout");
            var halo = point.transform.Find("Glow");
            if (!sprout || !halo || !halo.TryGetComponent<SpriteRenderer>(out var signal)) return;
            sprout.GetComponent<SpriteRenderer>().forceRenderingOff = true;
            lamps.Add(new Lamp(this,point,signal));
        }

        internal void Tick(float t)
        {
            foreach (var lamp in lamps) lamp.Tick(t);
        }

        internal void Dispose()
        {
            foreach (var item in owned) Object.Destroy(item);
        }

        sealed class Lamp
        {
            // Bells along the stem, largest at the tip: path position, sideways offset, drop and size.
            static readonly (float at, float aside, float drop, float size)[]
                Standing = { (1f,0,.12f,.27f),(.80f,0,.10f,.225f),(.62f,0,.08f,.185f) },
                Hanging = { (1f,0,.10f,.27f),(.66f,.23f,.12f,.225f),(.40f,-.21f,.10f,.185f) };
            static readonly (float angle, float length, float open)[] Leaves =
                { (70,.86f,-9),(112,.70f,9),(32,.52f,-8),(150,.46f,8) };
            readonly SpriteRenderer signal;
            readonly List<Renderer> parts = new List<Renderer>();
            readonly Transform[] hooks = new Transform[3];
            readonly Renderer[] bells = new Renderer[3], glows = new Renderer[3];
            readonly SpriteRenderer[] leaves = new SpriteRenderer[4];
            readonly float[] lit = new float[3];
            readonly MaterialPropertyBlock block = new MaterialPropertyBlock();
            readonly float phase, turn;
            readonly bool sea;
            float awake, delay;

            public Lamp(Waylights set, CheckpointNotifier point, SpriteRenderer signal)
            {
                this.signal = signal;
                sea = set.sea;
                // The authored halo is centred on the old marker. Each bell carries its own light instead.
                signal.color = new Color(1,1,1,0);
                Vector3 at = point.transform.position;
                // Keep clear of a bounce flower that shares the spot. The trigger itself stays put.
                foreach (var flower in Object.FindObjectsOfType<BounceFlower>())
                {
                    Vector2 apart = flower.transform.position-at;
                    if (Mathf.Abs(apart.x) < 1.2f && Mathf.Abs(apart.y) < 1.5f) at.x = flower.transform.position.x-1.42f;
                }
                phase = at.x*1.7f+at.y;
                var root = new GameObject("Waylight").transform;
                root.SetParent(point.transform,false);
                // Just behind the hero, with the base sunk into the moss. Some triggers float above their ground.
                bool ground = !Clear(at,Vector2.down,2.5f,out float drop);
                root.position = new Vector3(at.x,at.y-(ground ? drop : .6f)-.02f,.06f);
                // Without ground below, the lamp hangs from the strand above.
                float hang = !ground && !Clear(at,Vector2.up,3f,out float height) ? height+.62f : 0;
                var layout = hang>0 ? Hanging : Standing;
                // The flowers lean towards the arriving hero, away from the gate flowers of Level 1.
                if (hang==0) root.localScale = new Vector3(-1,1,1);

                for (int i=0;i<Leaves.Length;i++)
                {
                    leaves[i] = GroveGrowth.Layer(root,set.blade,0);
                    leaves[i].transform.localPosition = hang>0 ? new Vector3(0,hang,-.01f) :
                        new Vector3(-.16f+(i%2==0 ? .02f : -.02f),0,i<2 ? .01f : -.01f);
                    if (sea) leaves[i].sharedMaterial = set.kelp;
                    leaves[i].flipY = Leaves[i].angle>90;
                    leaves[i].transform.localScale = new Vector3(Leaves[i].length,Leaves[i].length*1.15f,1)*(hang>0 ? .62f : 1);
                    parts.Add(leaves[i]);
                }

                turn = hang>0 ? -1 : 1;
                var path = hang>0 ? GroveLandmarks.Curve(new Vector2(0,hang+.03f),new Vector2(-.16f,hang-.45f),new Vector2(.16f,1.25f),new Vector2(0,.98f),30) :
                    GroveLandmarks.Curve(new Vector2(-.16f,-.04f),new Vector2(-.52f,.72f),new Vector2(-.30f,1.72f),new Vector2(.34f,1.36f),30);
                Color low = sea ? new Color(.50f,1.05f,1.0f) : new Color(.92f,1.08f,.58f);
                Color high = sea ? new Color(.72f,1.45f,1.30f) : new Color(1.25f,1.55f,.70f);
                Strand(set,root,path,t => Mathf.Lerp(.055f,.020f,t),t => Color.Lerp(low,high,t));
                for (int i=0;i<3;i++)
                {
                    var (along,aside,cord,size) = layout[i];
                    Vector2 hook = path[Mathf.RoundToInt(along*(path.Count-1))];
                    hooks[i] = new GameObject("Bell").transform;
                    hooks[i].SetParent(root,false);
                    hooks[i].localPosition = new Vector3(hook.x,hook.y,-.01f*(3-i));
                    Strand(set,hooks[i],GroveLandmarks.Curve(Vector2.zero,new Vector2(aside*.6f+.04f,.05f),new Vector2(aside+.02f,-cord*.4f),new Vector2(aside,-cord-.04f),8),
                        _ => .013f,_ => high);
                    float r = size*4.4f;
                    glows[i] = Draw(Quad(set,"Bell light",r,r),set.petals,hooks[i],new Vector3(aside,-cord-size*1.3f,.02f));
                    bells[i] = Draw(Quad(set,"Bell flower",size,0),set.petals,hooks[i],new Vector3(aside,-cord+size*.08f,-.004f));
                }
                Tick(0);
            }

            static Mesh Quad(Waylights set, string name, float half, float top) => set.Own(new Mesh { name = name,
                vertices = new[] { new Vector3(-half,top-2*half),new Vector3(-half,top),new Vector3(half,top),new Vector3(half,top-2*half) },
                uv = new[] { new Vector2(-1,-1),new Vector2(-1,1),new Vector2(1,1),new Vector2(1,-1) }, triangles = new[] { 0,1,2,0,2,3 } });

            static bool Clear(Vector2 from, Vector2 direction, float reach, out float distance)
            {
                distance = 0;
                foreach (var hit in Physics2D.RaycastAll(from,direction,reach))
                {
                    if (hit.collider.isTrigger || hit.collider.CompareTag("Player")) continue;
                    // Silk is no soil, and props beside the trigger are not the ground.
                    if (direction.y < 0 && (hit.distance < .45f || hit.collider.name.StartsWith("Thread_"))) continue;
                    distance = hit.distance;
                    return false;
                }
                return true;
            }

            Renderer Draw(Mesh mesh, Material paint, Transform parent, Vector3 at)
            {
                var go = new GameObject(mesh.name);
                go.transform.SetParent(parent,false);
                go.transform.localPosition = at;
                go.AddComponent<MeshFilter>().sharedMesh = mesh;
                var renderer = go.AddComponent<MeshRenderer>();
                renderer.sharedMaterial = paint;
                parts.Add(renderer);
                return renderer;
            }

            void Strand(Waylights set, Transform parent, List<Vector2> path, System.Func<float,float> half, System.Func<float,Color> tint) =>
                Draw(set.Own(GroveLandmarks.Ribbon("Waylight stem",set.bark,path,half,tint,0)),set.stem,parent,Vector3.zero);

            public void Tick(float t)
            {
                if (!signal) return;
                // CheckpointNotifier switches this renderer, also after a restart or a saved game.
                bool on = signal.enabled;
                delay = on ? delay+Time.deltaTime : 0;
                awake = Mathf.MoveTowards(awake,on ? 1 : 0,Time.deltaTime*2.4f);
                float ease = Mathf.SmoothStep(0,1,awake);
                for (int i=0;i<3;i++)
                {
                    lit[i] = Mathf.MoveTowards(lit[i],on && delay > i*.28f ? 1 : 0,Time.deltaTime*2.6f);
                    float open = Mathf.SmoothStep(0,1,lit[i]);
                    // A bell swings as it opens, then settles into a slow sway.
                    float ring = on ? 13*Mathf.Sin((delay-i*.28f)*9)*Mathf.Exp(-Mathf.Max(0,delay-i*.28f)*2.2f)*open : 0;
                    float sway = (sea ? 5.5f : 3f)*Mathf.Sin(t*(sea ? 1.1f : 1.5f)+phase+i*.8f);
                    hooks[i].localRotation = Quaternion.Euler(0,0,sway+ring);
                    block.SetFloat(Lit,open);
                    block.SetFloat(Grain,phase+i*7.3f);
                    block.SetColor(Halo,Color.clear);
                    bells[i].SetPropertyBlock(block);
                    float pulse = .5f+.5f*Mathf.Sin(t*1.8f-i*.7f+phase);
                    block.SetColor(Halo,new Color(1,sea ? .88f : .76f,sea ? .66f : .38f,.42f+.10f*pulse));
                    glows[i].SetPropertyBlock(block);
                }
                Color sleep = sea ? new Color(.52f,.62f,.70f) : new Color(.56f,.64f,.58f);
                Color wake = Color.white;
                for (int i=0;i<leaves.Length;i++)
                {
                    var leaf = Leaves[i];
                    float breathe = 1.6f*Mathf.Sin(t*1.2f+phase+i);
                    leaves[i].transform.localRotation = Quaternion.Euler(0,0,turn*(leaf.angle+leaf.open*ease+breathe));
                    leaves[i].color = Color.Lerp(sleep,wake,ease);
                }
                // Level 3 hides the inside of the tree while the hero is outside.
                foreach (var part in parts) part.forceRenderingOff = signal.forceRenderingOff;
            }
        }
    }
}
