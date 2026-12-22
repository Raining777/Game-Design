using System.Collections.Generic;
using UnityEngine;

namespace PassingLight
{
    // Painted surfaces, fitted to the fixed Level03 layout in world units.
    // All control points use pixel coordinates measured from the top left.
    internal sealed class MoonlitTerrain
    {
        readonly Transform parent;
        readonly Material moss, bark, meadow, facade, doorPaint;
        readonly List<Mesh> meshes = new List<Mesh>();
        readonly Sprite door;

        readonly List<Renderer> innerBark = new List<Renderer>();
        Renderer outerBark;
        readonly Bounds webWall, lowerStep, upperStep, shaftWall, ceiling, entryWall;
        internal float WebHalfWidth => webWall.min.x;
        internal float WebBottom => lowerStep.max.y;
        internal float WebTop => upperStep.min.y;
        internal float Ceiling => ceiling.min.y;
        internal Material Bark => bark;

        internal MoonlitTerrain(Transform parent, Material spriteMaterial, SpriteRenderer[] surfaces)
        {
            this.parent = parent;
            // Read the actual colliders once. Both sides of this trunk are symmetric.
            // Keep the collision surfaces and the visible edges on the same coordinates.
            foreach (var surface in surfaces)
            {
                if (surface.gameObject.scene != parent.gameObject.scene ||
                    !surface.name.StartsWith("Trunk_") || !surface.TryGetComponent<BoxCollider2D>(out var box)) continue;
                switch (surface.name.Split(' ')[0])
                {
                    case "Trunk_WallRight": shaftWall = box.bounds; break;
                    case "Trunk_WallLeft_Upper": entryWall = box.bounds; break;
                    case "Trunk_WallRight_WebMaze": webWall = box.bounds; break;
                    case "Trunk_WallStep_Right": lowerStep = box.bounds; break;
                    case "Trunk_WallStep_RightTop": upperStep = box.bounds; break;
                    case "Trunk_Ceiling": ceiling = box.bounds; break;
                }
            }
            moss = new Material(spriteMaterial) { mainTexture = Resources.Load<Texture2D>("Grove/MoonMossGround") };
            bark = new Material(spriteMaterial) { mainTexture = Resources.Load<Texture2D>("Grove/MoonBarkEntrance") };
            facade = new Material(spriteMaterial) { mainTexture = Resources.Load<Texture2D>("Grove/GroveFacade") };
            doorPaint = new Material(Resources.Load<Shader>("Grove/BarkSeam"));
            doorPaint.SetTexture("_Exterior", facade.mainTexture);
            meadow = new Material(Resources.Load<Shader>("Grove/Meadow"))
                { mainTexture = Resources.Load<Texture2D>("Grove/MoonMeadowAccents") };

            // The entrance and threshold meet at y=9.6. Keep the original
            // door renderer so WebStrand still controls the fade and the collider.
            var tex = (Texture2D)bark.mainTexture;
            door = Sprite.Create(tex, new Rect(300, tex.height - 1536, 260, 592),
                new Vector2(.5f, .365f), 124, 0, SpriteMeshType.FullRect);
            door.name = "MoonBarkDoor";
            Entrance();
            Ground();
            Meadow();
        }

        internal void SetShadowBounds(Material shadow)
        {
            shadow.SetVector("_Trunk", new Vector4(shaftWall.min.x, WebHalfWidth, WebBottom, WebTop));
            shadow.SetFloat("_Ceiling", Ceiling);
        }

        internal void ShowInterior(bool inside)
        {
            doorPaint.SetFloat("_Interior", inside ? 1f : 0f);
            outerBark.forceRenderingOff = inside;
            foreach (var layer in innerBark) layer.forceRenderingOff = !inside;
        }

        internal bool Replaces(SpriteRenderer source, string key)
        {
            if (key == "BarkDoorArt" && source.transform.parent.name.StartsWith("BarkDoor_"))
            {
                source.sprite = door;
                source.sharedMaterial = doorPaint;
                source.drawMode = SpriteDrawMode.Simple;
                source.sortingOrder = -3;
                return true;
            }
            if (key.StartsWith("Trunk_Wall"))
            {
                source.forceRenderingOff = true;
                return true;
            }
            switch (key)
            {
                case "Forest_Floor": case "FallenLog": case "SapPit_Floor":
                case "RootHall_Bank": case "RootHall_Floor": case "Trunk_Floor":
                case "HighBranch": case "P2": case "Forest_WallLeft": case "Trunk_Ceiling":
                    source.forceRenderingOff = true;
                    return true;
                default: return false;
            }
        }

        // Keep the feet below the moss edge. Small groups break up long walks,
        // with space around the bounce flowers, bridge tips and the bark door.
        void Meadow()
        {
            var atlas = meadow.mainTexture;
            var plants = new[] {
                new RectInt(85, 172, 346, 185), new RectInt(558, 123, 393, 234),
                new RectInt(1118, 171, 279, 186), new RectInt(110, 635, 302, 205),
                new RectInt(600, 587, 252, 253), new RectInt(1066, 592, 385, 248)
            };
            var points = new List<Vector3>();
            var uv = new List<Vector2>();
            var triangles = new List<int>();
            void Plant(int id, float x, float y, float width)
            {
                var r = plants[id];
                float h = Mathf.Abs(width) * r.height / r.width;
                int i = points.Count;
                points.Add(new Vector3(x-width/2, y, 0));
                points.Add(new Vector3(x-width/2, y+h, 0));
                points.Add(new Vector3(x+width/2, y+h, 0));
                points.Add(new Vector3(x+width/2, y, 0));
                float left = (float)r.xMin / atlas.width, right = (float)r.xMax / atlas.width;
                float lo = 1f-(float)r.yMax / atlas.height, hi = 1f-(float)r.yMin / atlas.height;
                uv.Add(new Vector2(left, lo)); uv.Add(new Vector2(left, hi));
                uv.Add(new Vector2(right, hi)); uv.Add(new Vector2(right, lo));
                triangles.AddRange(new[] { i, i+1, i+2, i, i+2, i+3 });
            }

            Plant(5,-57.7f,-.14f,1.34f); Plant(0,-57.25f,-.14f,.66f);
            Plant(1,-54.2f,-.22f,.87f); Plant(3,-53.66f,-.21f,1.02f);
            Plant(0,-51.94f,-.13f,-.53f); Plant(1,-48.35f,-.22f,1.16f);
            Plant(2,-47.86f,-.19f,.48f); Plant(4,-45.6f,-.14f,.83f);
            Plant(0,-45.29f,-.18f,.81f); Plant(5,-41.18f,-.15f,-1.24f);
            Plant(2,-40.41f,-.08f,.77f);
            Plant(0,-38.41f,4.02f,.72f); Plant(1,-36.9f,4.03f,1.18f);
            Plant(3,-36.48f,4.06f,.75f); Plant(0,-34.3f,4.03f,-.65f);
            Plant(0,-29.7f,-3.14f,.77f); Plant(1,-25.44f,-3.22f,.92f);
            Plant(4,-24.76f,-3.18f,.77f); Plant(2,-23.68f,-2.95f,-.69f);
            Plant(5,-20.9f,4.05f,-1.1f); Plant(1,-17.24f,4,.7f);
            Plant(3,-17.77f,4.08f,-.8f);
            Plant(2,-15.16f,.04f,-.64f); Plant(1,-14.78f,-.11f,.84f);
            Plant(0,-12.38f,-.11f,.63f); Plant(4,-10.34f,-.14f,.83f);
            Plant(1,-9.9f,-.11f,-1.11f); Plant(2,-7.04f,-.23f,.65f);
            Plant(5,-5.9f,-.23f,1.05f); Plant(0,-2.52f,-.19f,.7f);
            Plant(1,.92f,-.16f,.8f); Plant(3,1.49f,-.18f,.82f);
            Plant(0,3.95f,-.24f,-.66f); Plant(1,6.38f,-.27f,-1.1f);

            var mesh = new Mesh { name = "Moonlit grass and flowers" };
            mesh.SetVertices(points);
            mesh.SetUVs(0, uv);
            mesh.SetTriangles(triangles, 0);
            Draw(mesh, meadow, -4);
        }

        void Ground()
        {
            // Extend under the full camera overscan; the spawn boundary is invisible.
            Bank("Fallen log", -39.5f, -32.5f, -55.5f, -69);
            Bank("Root bank", -16, -22, 8.5f, 21);
            Grid("Pit bed", moss, -2,
                new[] { (-35f, 58), (-20f, 1235) },
                new[] { (-2.5f, 410), (-2.97f, 454), (-5.7f, 700), (-10f, 723) });
        }

        void Bank(string name, float step, float rim, float end, float bleed)
        {
            float dir = Mathf.Sign(rim - step);
            Grid(name, moss, 0,
                new[] { (bleed, 0), (end, 172), (step - dir * 1.1f, 1250),
                        (step - dir * .16f, 1390), (step + dir * .14f, 1490),
                        (step + dir * 1.25f, 1600), (rim - dir * 1.32f, 2100) },
                new[] { (4.82f, 76), (4.26f, 126), (4.13f, 160), (3.55f, 209),
                        (.63f, 394), (.035f, 454), (-1.9f, 628), (-3.25f, 696), (-9f, 723) });

            // Turn the painted rise back down into the pit. Both ends overlap the
            // adjoining moss by a full unit, fading inside the solid ground only.
            float U(float distance) => rim + dir * distance;
            bool left = dir > 0;
            Grid(name + " inner roots", moss, 1,
                new[] { (U(-3.25f), 2050), (U(-1.48f), 1720), (U(-.54f), 1570),
                        (U(-.10f), 1480), (U(.09f), 1400), (U(left ? .68f : .46f), 1330),
                        (U(left ? 1.85f : 1.48f), 1280), (U(2.36f), 1220), (U(3.8f), 1080) },
                new[] { (4.85f, 80), (4.27f, 127), (4.18f, 156), (3.86f, 188),
                        (left ? 3.25f : 2.8f, 222), (1.55f, 275), (.2f, 326),
                        (left ? -1.24f : -.86f, 365), (-2.27f, 406), (-2.96f, 453),
                        (-4.7f, 590), (-6.2f, 708), (-9f, 723) }, rimDirection: dir);
        }

        void Entrance()
        {
            // The exterior painting already includes the branch. Its moss lip starts
            // at (280,710) and ends against the wall at x=390. Register it directly
            // to HighBranch (-12.5 to -9, y=9.6); sink the root tips into the lawn.
            Grid("Ancient bark", facade, -12,
                new[] { (-18.7f, 0), (-12.62f, 278), (-9f, 390), (-.35f, 768), (7.7f, 1122) },
                new[] { (22.45f, 0), (9.65f, 710), (.04f, 1252), (-2.61f, 1402) });

            // Only the inner face of the doorway should carry the P2 ledge.
            Grid("Mossy threshold", bark, -1,
                new[] { (-9.14f, 347), (-7.86f, 511), (-2.64f, 887) },
                new[] { (10.2f, 753), (9.65f, 810), (8.9f, 882), (8.1f, 980),
                        (1.7f, 1550), (-.24f, 1752), (-.46f, 1774) });

            Grid("Overhanging bark", bark, -1,
                new[] { (-9.62f, 280), (-7.807f, 552) }, // Without the twig hidden by P4.
                new[] { (17.95f, 0), (17.4f, 53), (12.8f, 457), (12.6f, 477) });
            Wall("Upper left", -shaftWall.center.x, 17.4f, WebBottom, false);
            Wall("Inner right", shaftWall.center.x, 0, WebBottom, true);
            for (int side = -1; side <= 1; side += 2)
            {
                Wall("Web wall", side * webWall.center.x, webWall.min.y, webWall.max.y, false);
                Wall("Heart chamber", side * shaftWall.center.x, WebTop, ceiling.max.y, false);
                // Moss faces upward on the lower ledge. Above the maze the
                // camera sees the bare underside, tucked behind the side walls.
                Grid("Web ledge", bark, -1,
                    new[] { (side * (lowerStep.min.x - .26f), 25), (side * lowerStep.center.x, 423),
                            (side * lowerStep.max.x, 862) },
                    new[] { (WebBottom + .22f, 774), (WebBottom, 810), (WebBottom - .47f, 865),
                            (WebBottom - 1.18f, 1010) });
                Grid("Web overhang", bark, -3,
                    new[] { (side * upperStep.min.x, 567), (side * upperStep.center.x, 693),
                            (side * webWall.center.x, 843) },
                    new[] { (WebTop + 1.04f, 814), (WebTop + .45f, 842),
                            (WebTop, 882), (WebTop - .36f, 931) });
            }
        }

        void Wall(string name, float x, float bottom, float top, bool rooted)
        {
            // Keep the roots wide at the ground and the shaft narrow at leaf jumps.
            if (rooted)
            {
                Grid(name + " roots", bark, -1,
                    new[] { (x-3.8f, 0), (x-.61f, 348), (x+.61f, 510), (x+3.8f, 887) },
                    new[] { (7.25f, 1010), (1.6f, 1560), (-.22f, 1752), (-.43f, 1774) });
                bottom = 7.25f;
            }
            var rows = new List<(float, int)>();
            int spans = Mathf.CeilToInt((top - bottom) / 6.5f);
            for (int i = 0; i <= spans; ++i)
            {
                float y = Mathf.Lerp(bottom, top, (float)i / spans);
                rows.Add((y, i % 2 == 0 ? 1010 : 1480));
            }
            Grid(name, bark, -2, new[] { (x-.975f, 300), (x+.975f, 560) }, rows.ToArray());
        }

        // Shared vertices keep adjacent sections seamless without tiling sprites.
        void Grid(string label, Material paint, int order, (float pos, int px)[] cols, (float pos, int px)[] rows,
            float rimDirection = 0)
        {
            var texture = paint.mainTexture;
            int w = cols.Length, h = rows.Length;
            var points = new Vector3[w*h];
            var uv = new Vector2[w*h];
            var colors = new Color[w*h];
            var tris = new int[6*(w-1)*(h-1)];
            int k = 0;
            for (int j = 0; j < h; j++)
            for (int i = 0; i < w; i++)
            {
                int v = j*w+i;
                float x = cols[i].pos, y = rows[j].pos;
                Color tint = Color.white;
                if (paint == facade && rows[j].px == 710 && cols[i].px <= 390)
                    tint = new Color(1.12f, 1.16f, 1.05f);
                if (paint == bark)
                {
                    // Preserve the luminous moss at the sill while cooling the wood.
                    tint = new Color(.57f, .63f, .72f);
                    if (rows[j].px == 810) tint = new Color(.90f, .93f, .96f);
                    if (rows[j].px == 0) tint.a = 0;
                }
                if (rimDirection != 0)
                {
                    // Keep both walkable edges fixed. Offset the intervening bark
                    // slightly to avoid straight vertical walls or paired silhouettes.
                    float inset = Mathf.InverseLerp(4.15f, 3.2f, y) * Mathf.InverseLerp(-3, -1.8f, y);
                    x += inset * (.09f * Mathf.Sin(y * 1.6f + rimDirection) - .045f * rimDirection);
                    if (i == 0 || i == w - 1) tint.a = 0;
                    if (i > 1 && i < w - 2)
                        tint *= Color.Lerp(Color.white, new Color(.64f, .77f, .83f), inset);
                }
                if (paint == moss && y < -5) tint *= new Color(.16f,.25f,.32f);
                points[v] = new Vector3(x, y, 0);
                uv[v] = new Vector2((float)cols[i].px/texture.width, 1f-(float)rows[j].px/texture.height);
                colors[v] = tint;
                if (i == 0 || j == 0) continue;
                tris[k++] = v-w-1; tris[k++] = v-w; tris[k++] = v;
                tris[k++] = v-w-1; tris[k++] = v; tris[k++] = v-1;
            }

            var mesh = new Mesh { name = label, vertices = points, uv = uv, colors = colors, triangles = tris };
            Draw(mesh, paint, order);
        }

        // Grow a moss ledge out of the shaft wall. The trunk painting already has a
        // branch flaring from its left side, so reuse those fibres: moss lip at row
        // 812, underside at 888 near the tip, trunk edge at column 350.
        // Returns the distance from the centre where the ledge painting hands over.
        internal Vector2 Shoulder(Bounds ledge, float depth, float side, float face)
        {
            float reach = Mathf.Min(depth * 2.5f, ledge.size.x * .72f);
            // Stay clear of the doorway below P4 and of the web room below P6.
            float bottom = ledge.max.y - depth;
            float drop = depth * 1.7f;
            if (bottom > WebTop) drop = Mathf.Min(drop, bottom - WebTop);
            else if (side < 0 && face == shaftWall.min.x && bottom > entryWall.min.y && bottom - drop < entryWall.min.y)
            {
                // Meet the broader bark over the entrance at its own edge.
                drop = bottom - entryWall.min.y + .12f;
                face -= .2f;
            }

            // Distance past the trunk face, column, opacity, moss climbing the bark.
            var cols = new[] {
                (-reach, 150, 0f, 0f), (-reach * .74f, 202, 1f, 0f), (-reach * .5f, 250, 1f, 0f),
                (-reach * .25f, 300, 1f, .01f), (-reach * .08f, 334, 1f, .05f), (.06f, 356, 1f, .13f),
                (.30f, 388, .82f, .27f), (.56f, 422, .38f, .36f), (.86f, 462, 0f, .42f) };
            var rows = new[] {
                (depth * .16f, 800, 1f), (0f, 812, 1f), (-depth * .45f, 846, 1f), (-depth, 888, 1f),
                (-depth - drop * .3f, 934, 1f), (-depth - drop * .66f, 989, .8f), (-depth - drop, 1040, 0f) };
            int w = cols.Length, h = rows.Length;
            var points = new Vector3[w*h];
            var uv = new Vector2[w*h];
            var colors = new Color[w*h];
            var tris = new List<int>();
            for (int j = 0; j < h; j++)
            for (int i = 0; i < w; i++)
            {
                int v = j*w+i;
                float climb = cols[i].Item4 * Mathf.Clamp01(1f - j / 4f) * Mathf.Min(1f, depth * 1.6f);
                // Stay inside the ledge painting until it has dissolved.
                float thin = Mathf.Lerp(.8f, 1f, Mathf.InverseLerp(-reach * .8f, -reach * .25f, cols[i].Item1));
                points[v] = new Vector3(side * (face + cols[i].Item1), ledge.max.y + rows[j].Item1 * thin + climb, 0);
                uv[v] = new Vector2((float)cols[i].Item2 / bark.mainTexture.width, 1f - (float)rows[j].Item2 / bark.mainTexture.height);
                // Sunlit ledge at the tip, cool trunk colours inside the wall.
                float cool = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(-reach * .8f, .3f, cols[i].Item1));
                Color tint = j < 3
                    ? Color.Lerp(new Color(1.24f, 1.27f, .82f), new Color(.66f, .72f, .74f), cool)
                    : Color.Lerp(new Color(.86f, .80f, .74f), new Color(.57f, .63f, .72f), cool);
                tint.a = cols[i].Item3 * rows[j].Item3;
                colors[v] = tint;
                if (i == 0 || j == 0) continue;
                tris.AddRange(new[] { v-w-1, v-w, v, v-w-1, v, v-1 });
            }
            var mesh = new Mesh { name = "Ledge shoulder", vertices = points, uv = uv, colors = colors, triangles = tris.ToArray() };
            Draw(mesh, bark, -1);
            return new Vector2(face - reach * .7f, face - .04f);
        }

        // Extra interior artwork. It is hidden with the bark while the hero is outside.
        internal Renderer Attach(Mesh mesh, Material paint, int order, Vector3 position, Transform holder = null)
        {
            var renderer = Draw(mesh, paint, order);
            if (holder) renderer.transform.SetParent(holder, false);
            renderer.transform.localPosition = position;
            if (paint != bark) innerBark.Add(renderer);
            return renderer;
        }

        Renderer Draw(Mesh mesh, Material paint, int order)
        {
            meshes.Add(mesh);
            var go = new GameObject(mesh.name);
            go.transform.SetParent(parent, false);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = go.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = paint;
            renderer.sortingOrder = order;
            if (paint == bark) innerBark.Add(renderer);
            if (paint == facade) outerBark = renderer;
            return renderer;
        }

        internal void Release()
        {
            foreach (var mesh in meshes) Object.Destroy(mesh);
            Object.Destroy(door);
            Object.Destroy(doorPaint);
            Object.Destroy(facade);
            Object.Destroy(meadow);
            Object.Destroy(bark);
            Object.Destroy(moss);
        }
    }
}
