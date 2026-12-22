using System.Collections.Generic;
using UnityEngine;

namespace PassingLight
{
    // All artwork is independent of the physics transforms. Atlas coordinates
    // measured from the top left; the running surface is at row 171.
    internal sealed class GroveGrowth
    {
        readonly Texture2D atlas = Resources.Load<Texture2D>("Grove/GrowingWood");
        readonly List<Sprite> sprites = new List<Sprite>();
        readonly List<RootPaint> roots = new List<RootPaint>();
        readonly List<Breeze> winds = new List<Breeze>();
        readonly Sprite ledge, stem, closed, opened, seedA, seedB;

        Sprite Cut(string name, int x, int y, int width, int height, int border = 0)
        {
            var s = Sprite.Create(atlas, new Rect(x, atlas.height-y-height, width, height),
                Vector2.one*.5f, 130, 0, SpriteMeshType.FullRect, new Vector4(border,0,border,0));
            s.name = name;
            sprites.Add(s);
            return s;
        }

        readonly Sprite[] wallLeaves = new Sprite[2], driftingLeaves = new Sprite[2];
        readonly Sprite dryFan;
        readonly Material leafPaint, fanPaint, joinPaint;
        int nextDrift;

        // The pivot keeps the broad part of each blade under the collider.
        // Extra width is reserved for the stem, outside the standing area.
        Sprite Blade(Texture2D sheet, string name, int x, int top, int width, int height, float pivotX)
        {
            var rect = new Rect(x, sheet.height-top-height, width, height);
            var blade = Sprite.Create(sheet, rect, new Vector2(pivotX,.5f), width, 0, SpriteMeshType.FullRect, Vector4.one);
            blade.name = name;
            sprites.Add(blade);
            return blade;
        }

        void PaintLeaf(SpriteRenderer sr, Sprite blade, float width, float height)
        {
            var originalScale = sr.transform.localScale;
            sr.sprite = blade;
            sr.sharedMaterial = blade == dryFan ? fanPaint : leafPaint;
            // Resize only the graphic. FallingLeaf shares its transform with the collider.
            sr.drawMode = SpriteDrawMode.Sliced;
            sr.size = new Vector2(width, height);
            // Unity folds the sprite aspect ratio into localScale on switching draw modes.
            sr.transform.localScale = originalScale;
        }

        internal void DriftingLeaf(SpriteRenderer sr)
        {
            PaintLeaf(sr, driftingLeaves[nextDrift], 1.34f, 2.6f);
            nextDrift = 1 - nextDrift;
        }

        internal bool LeafPlatform(SpriteRenderer sr, string part)
        {
            if (part != "Visual" && part != "Stem") return false;
            if (part == "Visual" && sr.GetComponentInParent<DryLeaf>())
            {
                PaintLeaf(sr, dryFan, 1.14f, 2.3f);
                return true;
            }
            var parent = sr.transform.parent;
            if (!parent || !parent.name.StartsWith("WallLeaf")) return false;
            if (part == "Stem") sr.forceRenderingOff = true;
            else PaintLeaf(sr, wallLeaves[parent.name.EndsWith("_2") ? 1 : 0], 1.24f, 2.95f);
            return true;
        }

        internal GroveGrowth()
        {
            var sheet = Resources.Load<Texture2D>("Grove/LeafPlatforms");
            leafPaint = new Material(Resources.Load<Shader>("Grove/LeafPaint"));
            fanPaint = new Material(leafPaint);
            fanPaint.SetFloat("_Fan", 1);
            joinPaint = new Material(Resources.Load<Shader>("Grove/LedgeJoin"));
            joinPaint.renderQueue--; // Keep the web threads in front at equal sorting order.
            wallLeaves[0] = Blade(sheet,"Wall leaf",45,116,695,188,.45f);
            wallLeaves[1] = Blade(sheet,"Wall leaf",786,116,702,188,.45f);
            driftingLeaves[0] = Blade(sheet,"Drifting leaf",118,442,540,140,.57f);
            driftingLeaves[1] = Blade(sheet,"Drifting leaf",858,442,552,140,.57f);
            dryFan = Blade(sheet,"Amber fan",808,719,670,157,.5f);
            ledge = Cut("Moss branch", 12,78,1510,235,86);
            stem = Cut("Living wood", 420,480,1098,96,38);
            closed = Cut("Dormant bud", 134,772,200,118);
            opened = Cut("Leaf knot", 465,700,230,230);
            seedA = Cut("Floating down",850,705,230,214);
            seedB = Cut("Floating down",1202,719,214,200);
        }

        internal Sprite Closed => closed;
        internal Sprite Opened => opened;
        internal Sprite TipLeaf => driftingLeaves[0];

        internal static SpriteRenderer Layer(Transform parent, Sprite sprite, int order)
        {
            var sr = new GameObject(sprite.name).AddComponent<SpriteRenderer>();
            sr.transform.SetParent(parent,false);
            sr.sprite = sprite;
            sr.sortingOrder = order;
            return sr;
        }

        internal void Platform(SpriteRenderer original, MoonlitTerrain trunk)
        {
            Bounds b = original.TryGetComponent<Collider2D>(out var box) ? box.bounds : original.bounds;
            original.forceRenderingOff = true;
            var s = Layer(original.transform,ledge,1);
            var scale = original.transform.lossyScale;
            float depth = Mathf.Min(b.size.y, .51f+b.size.x*.047f);
            float unit = depth/115f;
            // Sink the attached end into the trunk, leaving the free tip at the collider.
            // P9 grows from the divider on its left instead of the outer wall.
            bool divider = original.name.StartsWith("P9");
            float side = divider ? -1 : Mathf.Sign(b.center.x);
            float inset = divider || Mathf.Abs(b.center.x)+b.extents.x >= 7.99f ? .44f : 0;
            float width = b.size.x+.1f+inset;
            float endScale = Mathf.Min(unit,width/460);
            s.drawMode = SpriteDrawMode.Sliced;
            s.size = new Vector2(width/(130*endScale),235/130f);
            s.transform.localScale = new Vector3(130*endScale/scale.x,130*unit/scale.y,1);
            s.transform.position = new Vector3(b.center.x+side*inset*.5f,b.max.y-24.5f*unit,b.center.z);
            s.flipX = side>0;
            if (inset == 0) return;
            // Hand over to bark that grows out of the trunk instead of ending in a cap.
            Vector2 join = trunk.Shoulder(b,depth,side,side*b.center.x+b.extents.x);
            var block = new MaterialPropertyBlock();
            s.sharedMaterial = joinPaint;
            s.GetPropertyBlock(block);
            block.SetVector("_Join",new Vector4(side,join.x,join.y,b.max.y));
            s.SetPropertyBlock(block);
        }

        internal void Root(GrowingRoot root) => roots.Add(new RootPaint(root,this));
        internal void Air(WindColumn wind, Sprite glow) => winds.Add(new Breeze(wind,glow,this));

        internal void Tick(float t)
        {
            foreach (var root in roots) root.Tick();
            foreach (var wind in winds) wind.Tick(t);
        }

        internal void Dispose()
        {
            Object.Destroy(leafPaint);
            Object.Destroy(fanPaint);
            Object.Destroy(joinPaint);
            foreach (var s in sprites) Object.Destroy(s);
            foreach (var wind in winds) Object.Destroy(wind.air);
        }

        sealed class RootPaint
        {
            readonly GrowingRoot root;
            readonly SpriteRenderer body, bud, sprout;
            float growth;

            public RootPaint(GrowingRoot root, GroveGrowth art)
            {
                this.root = root;
                var platform = root.MovingPlatform;
                platform.GetComponent<SpriteRenderer>().forceRenderingOff = true;
                var knot = root.transform.Find("Knot");
                knot.GetComponent<SpriteRenderer>().forceRenderingOff = true;
                bud = Layer(knot,art.closed,3);
                sprout = Layer(knot,art.opened,3);
                // Upright roots are drawn as a trunk by GroveLandmarks.
                if (!root.GrowsRight)
                {
                    bud.transform.localRotation = Quaternion.Euler(0,0,90);
                    Tick();
                    return;
                }
                body = Layer(root.transform,art.stem,1);
                body.drawMode = SpriteDrawMode.Sliced;
                body.transform.localRotation = platform.localRotation;
                Tick();
            }

            void Stretch()
            {
                var p = root.MovingPlatform;
                float length = p.localScale.x;
                float thickness = p.localScale.y;
                body.enabled = root.Solid && root.Solid.enabled;
                // Preserve the tip while the trunk grows. Align moss to collider top.
                float overlap = .20f*Mathf.SmoothStep(0,1,Mathf.InverseLerp(root.Reach-.5f,root.Reach,length));
                body.transform.localPosition = p.localPosition + p.localRotation * new Vector3(overlap*.5f,.10f*thickness,0);
                body.size = new Vector2(length+.09f+overlap,thickness*2.52f);
            }

            public void Tick()
            {
                if (!root) return;
                if (body) Stretch();
                growth = Mathf.MoveTowards(growth,root.IsAwake ? 1 : 0,Time.deltaTime*4);
                bud.color = new Color(1,1,1,1-growth);
                sprout.color = new Color(1,1,1,growth);
                bud.transform.localScale = Vector3.one*.96f;
                sprout.transform.localScale = Vector3.one*Mathf.Lerp(.63f,1.18f,growth);
                bud.transform.localPosition = root.GrowsRight ? new Vector3(.22f,.21f,0) : Vector3.up*.43f;
                sprout.transform.localPosition = Vector3.up*(root.GrowsRight ? .42f : .4f);
            }
        }

        sealed class Breeze
        {
            readonly WindColumn wind;
            readonly Bounds area;
            readonly SpriteRenderer[] seeds;
            readonly float[] heights, visibility;
            float roofY, lowerCover, upperCover, lowerSpeed, upperSpeed;
            internal readonly Material air;

            public Breeze(WindColumn wind, Sprite glow, GroveGrowth art)
            {
                this.wind = wind;
                area = wind.GetComponent<BoxCollider2D>().bounds;
                if (wind.TryGetComponent<SpriteRenderer>(out var sr)) sr.forceRenderingOff = true;
                var wash = Layer(wind.transform,glow,-1);
                wash.transform.position = area.center;
                wash.transform.localScale = new Vector3(area.size.x*1.25f/glow.bounds.size.x,
                    area.size.y/glow.bounds.size.y,1);
                air = new Material(Resources.Load<Shader>("Grove/DandelionAir"));
                wash.sharedMaterial = air;
                air.SetVector("_Zone",new Vector4(area.center.x,area.extents.x*1.25f,area.min.y,area.max.y));
                seeds = new SpriteRenderer[Mathf.CeilToInt(area.size.y*3.1f)];
                heights = new float[seeds.Length];
                visibility = new float[seeds.Length];
                roofY = area.max.y;
                for (int i=0;i<seeds.Length;i++)
                {
                    var s = Layer(wind.transform,i%2==0 ? art.seedA : art.seedB,2);
                    s.flipX = i%3==0;
                    s.transform.localScale = Vector3.one*((.37f+.09f*Noise(i+2))/s.sprite.bounds.size.x);
                    heights[i] = (i+.8f*Noise(i))*area.size.y/seeds.Length;
                    visibility[i] = 1;
                    seeds[i] = s;
                }
            }

            static float Noise(int i) => Mathf.Repeat(Mathf.Sin(i*39.37f+8.2f)*4375.3f,1f);

            public void Tick(float t)
            {
                if (!wind) return;
                bool blocked = wind.TryGetRoof(out var roof);
                // Light is suspended mist. Only physics follows the leading edge exactly.
                // Keep the last underside height during retraction so the fading plume
                // never jumps to the ceiling when TryGetRoof stops reporting contact.
                if (blocked) roofY = roof.min.y;
                float cover = blocked ? Mathf.InverseLerp(area.min.x,area.max.x,roof.max.x) : 0f;
                lowerCover = Mathf.SmoothDamp(lowerCover,cover,ref lowerSpeed,.23f);
                upperCover = Mathf.SmoothDamp(upperCover,lowerCover,ref upperSpeed,.27f);
                air.SetVector("_Roof",new Vector4(roofY,lowerCover,upperCover,0));
                for (int i=0;i<seeds.Length;i++)
                {
                    var s = seeds[i];
                    float wave = Mathf.Sin(t*2.1f+i*4.2f);
                    float x = area.center.x + area.extents.x*((Noise(i+71)-.5f)*1.55f+.15f*wave);
                    float h = heights[i] + Time.deltaTime*(1.82f+.34f*Mathf.Cos(t*1.35f+i)+.29f*Mathf.Sin(t*3));
                    // Keep full-length cycles so closing the roof does not pack seeds together.
                    h = heights[i] = Mathf.Repeat(h,area.size.y);
                    float y = area.min.y+h;
                    float gap = roofY-y;
                    float contact = blocked ? Mathf.SmoothStep(0,1,Mathf.InverseLerp(-.32f,.08f,roof.max.x-x)) : 0;
                    float target = 1-contact*Mathf.Clamp01(1-gap);
                    // Tufts above the branch drift away. Approaching tufts separate
                    // and fade under the wood before they can cross the surface.
                    float duration = gap < 0 ? .42f+.18f*Noise(i+31) : .12f;
                    visibility[i] = Mathf.MoveTowards(visibility[i],target,Time.deltaTime/duration);
                    float fade = visibility[i]*Mathf.Clamp01(h/.48f)*Mathf.Clamp01((area.max.y-y-.15f)/.9f);
                    if (gap > 0)
                        x += Mathf.Sign(x-area.center.x)*.22f*lowerCover*Mathf.Clamp01(1-gap);
                    s.transform.position = new Vector3(x,y,area.center.z);
                    s.transform.localRotation = Quaternion.Euler(0,0,22*wave);
                    s.color = new Color(1,1,.93f,fade*(.66f+.29f*Noise(i+6)));
                }
            }
        }
    }
}
