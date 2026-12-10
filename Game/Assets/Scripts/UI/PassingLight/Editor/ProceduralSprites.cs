using System.IO;
using UnityEditor;
using UnityEngine;

namespace PassingLight.Editor
{
    /// <summary>
    /// A's provisional placeholder art for Level 1, generated as PNG sprites
    /// into Assets/UI/PassingLight/WorldArt/.
    /// C's committed prefabs reference placeholder sprites that were never
    /// pushed to the repository, so a fresh clone shows invisible plants.
    /// These sprites give the level a coherent storybook look until E's final
    /// art replaces them (E owns Art/; the team can move these files there).
    /// Regenerating overwrites the PNGs but keeps their .meta GUIDs, so scene
    /// references survive.
    /// </summary>
    public static class ProceduralSprites
    {
        public const string Folder = "Assets/UI/PassingLight/Resources/WorldArt";

        // Storybook palette (matches the UI Paper/Ink/Gold)
        static readonly Color Ink = Hex("203B37");
        static readonly Color Paper = Hex("F7F4E8");
        static readonly Color Gold = Hex("F0CB72");
        static readonly Color GoldDeep = Hex("D9A84E");
        static readonly Color DawnBlue = Hex("7FA6B8");
        static readonly Color DawnPeach = Hex("F5C88C");
        static readonly Color HillTeal = Hex("4E6B60");
        static readonly Color HillDeep = Hex("33524B");
        static readonly Color SlateSea = Hex("5C7C84");
        static readonly Color Grass = Hex("5F7A5C");
        static readonly Color GrassDark = Hex("4A6048");
        static readonly Color Earth = Hex("6B5B48");
        static readonly Color EarthDark = Hex("57493A");
        static readonly Color Wood = Hex("8A6E4E");
        static readonly Color WoodDark = Hex("6E573C");
        static readonly Color LeafGreen = Hex("6C8F6A");
        static readonly Color SleepGrey = Hex("8C9694");

        // ------------------------------------------------------------------
        // Public entry points (called by Level01Builder)
        // ------------------------------------------------------------------

        public static Sprite SoftCircle() => GetOrBuild("SoftCircle", 128, BuildSoftCircle);
        public static Sprite SunGlow() => GetOrBuild("SunGlow", 256, BuildSunGlow);
        public static Sprite Vignette() => GetOrBuild("Vignette", 128, BuildVignette);
        public static Sprite GroundTile() => GetOrBuild("GroundTile", 32, BuildGroundTile, true);
        public static Sprite HillBlob() => GetOrBuild("HillBlob", 256, BuildHillBlob);
        public static Sprite AncientTree() => GetOrBuild("AncientTree", 160, BuildAncientTree);
        public static Sprite Pine() => GetOrBuild("Pine", 32, BuildPine);
        public static Sprite Rock() => GetOrBuild("Rock", 48, BuildRock);
        public static Sprite GrassTuft() => GetOrBuild("GrassTuft", 32, BuildGrassTuft);
        public static Sprite Sprout() => GetOrBuild("Sprout", 32, BuildSprout);
        public static Sprite BounceFlowerSprite() => GetOrBuild("BounceFlowerSprite", 48, BuildBounceFlower);
        public static Sprite VinePlank() => GetOrBuild("VinePlank", 64, BuildVinePlank, true);
        public static Sprite SeedSprite() => GetOrBuild("SeedSprite", 32, BuildSeed);
        public static Sprite DoorFlowerSprite() => GetOrBuild("DoorFlowerSprite", 96, BuildDoorFlower);
        public static Sprite WaterTile() => GetOrBuild("WaterTile", 64, BuildWaterTile, true);
        public static Sprite MistBand() => GetOrBuild("MistBand", 256, BuildMistBand);
        public static Sprite Diamond() => GetOrBuild("Diamond", 16, BuildDiamond);
        public static Sprite SkyGradient() => GetOrBuild("SkyGradient", 256, BuildSkyGradient);
        public static Sprite Sunbeam() => GetOrBuild("Sunbeam", 32, BuildSunbeam);
        public static Sprite LightPillar() => GetOrBuild("LightPillar", 32, BuildLightPillar);
        public static Sprite Ring() => GetOrBuild("Ring", 128, BuildRing);
        public static Sprite ChimeRope() => GetOrBuild("ChimeRope", 128, BuildChimeRope);
        public static Sprite ChimeTriangle() => GetOrBuild("ChimeTriangle", 64, BuildChimeTriangle);
        public static Sprite ChimeBell() => GetOrBuild("ChimeBell", 64, BuildChimeBell);
        public static Sprite HintStone1() => GetOrBuild("HintStone1", 96, (x, y) => BuildHintStone(x, y, true));
        public static Sprite HintStone2() => GetOrBuild("HintStone2", 96, (x, y) => BuildHintStone(x, y, false));

        public static void BuildAll()
        {
            SoftCircle(); SunGlow(); Vignette(); GroundTile(); HillBlob(); AncientTree();
            Pine(); Rock(); GrassTuft(); Sprout(); BounceFlowerSprite(); VinePlank();
            SeedSprite(); DoorFlowerSprite(); WaterTile(); MistBand(); Diamond();
            SkyGradient(); Sunbeam(); LightPillar(); Ring(); ChimeRope(); ChimeTriangle(); ChimeBell();
            HintStone1(); HintStone2();
            AssetDatabase.SaveAssets();
            Debug.Log("ProceduralSprites: A's WorldArt placeholder sprites are ready.");
        }

        // ------------------------------------------------------------------
        // Generation plumbing
        // ------------------------------------------------------------------

        static Sprite GetOrBuild(string name, int size, System.Func<int, int, Color> painter, bool repeat = false)
        {
            string path = Folder + "/" + name + ".png";

            // Always repaint: these are generated artifacts, so painter edits
            // take effect on the next build. The .meta (GUID) is kept, so
            // scene references survive.
            Texture2D tex = Paint(size, size, painter);
            Directory.CreateDirectory(Folder);
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);

            AssetDatabase.ImportAsset(path);
            TextureImporter ti = (TextureImporter)AssetImporter.GetAtPath(path);
            // ppu = pixel size, so every sprite is 1x1 world unit at scale 1
            // and all scales authored in the scene builder are true world units.
            Configure(ti, size, repeat);
            AssetDatabase.ImportAsset(path);
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        static void Configure(TextureImporter importer, int ppu, bool repeat)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = ppu;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.filterMode = FilterMode.Bilinear;
            importer.wrapMode = repeat ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.SaveAndReimport();
        }

        static Texture2D Paint(int w, int h, System.Func<int, int, Color> painter)
        {
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            Color[] pixels = new Color[w * h];
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                    pixels[y * w + x] = painter(x, y);
            tex.SetPixels(pixels);
            tex.Apply();
            return tex;
        }

        static Color Hex(string hex)
        {
            if (ColorUtility.TryParseHtmlString("#" + hex, out Color c)) return c;
            return Color.magenta;
        }

        // ------------------------------------------------------------------
        // SDF helpers (normalized coordinates: 0..1)
        // ------------------------------------------------------------------

        static float Circle(float px, float py, float cx, float cy, float r)
        {
            float dx = px - cx, dy = py - cy;
            return Mathf.Sqrt(dx * dx + dy * dy) - r;
        }

        static float Ellipse(float px, float py, float cx, float cy, float rx, float ry)
        {
            float dx = (px - cx) / rx, dy = (py - cy) / ry;
            return Mathf.Sqrt(dx * dx + dy * dy) - 1f;
        }

        static float RoundRect(float px, float py, float cx, float cy, float hw, float hh, float r)
        {
            float dx = Mathf.Abs(px - cx) - (hw - r);
            float dy = Mathf.Abs(py - cy) - (hh - r);
            float ax = Mathf.Max(dx, 0f), ay = Mathf.Max(dy, 0f);
            return Mathf.Sqrt(ax * ax + ay * ay) + Mathf.Min(Mathf.Max(dx, dy), 0f) - r;
        }

        static float SmoothEdge(float d, float px) => Mathf.Clamp01(0.5f - d / px);

        // Vertical gradient with a tinted top band
        static Color GroundPaint(float px, float py, Color top, Color topBand, Color body, Color bottom)
        {
            // soft top edge highlight
            float band = SmoothEdge(py - 0.12f, 0.05f);
            Color baseColor = Color.Lerp(bottom, body, Mathf.Clamp01(py * 2.2f));
            Color c = Color.Lerp(baseColor, topBand, band * 0.9f);
            // darker rim at the very top for definition
            float rim = SmoothEdge(Mathf.Abs(py - 0.5f) - 0.46f, 0.06f);
            c = Color.Lerp(c, top, rim * 0.25f);
            return c;
        }

        // ------------------------------------------------------------------
        // Shape painters (pixel x,y in the texture; use normalized coords)
        // ------------------------------------------------------------------

        static Color BuildSoftCircle(int x, int y)
        {
            float px = (x + 0.5f) / 128f, py = (y + 0.5f) / 128f;
            float d = Circle(px, py, 0.5f, 0.5f, 0.5f);
            float a = SmoothEdge(d, 0.5f);
            a = a * a * (3f - 2f * a); // smoother falloff
            return new Color(1f, 1f, 1f, a);
        }

        static Color BuildSunGlow(int x, int y)
        {
            float px = (x + 0.5f) / 256f, py = (y + 0.5f) / 256f;
            float d = Circle(px, py, 0.5f, 0.5f, 0.5f);
            float a = SmoothEdge(d, 0.5f);
            a = a * a * (3f - 2f * a);
            Color sun = Color.Lerp(DawnPeach, Paper, Mathf.Clamp01(a * 1.6f));
            return new Color(sun.r, sun.g, sun.b, a * 0.9f);
        }

        static Color BuildVignette(int x, int y)
        {
            float px = (x + 0.5f) / 128f, py = (y + 0.5f) / 128f;
            float d = Circle(px, py, 0.5f, 0.5f, 0.5f);
            float a = Mathf.Clamp01(d / 0.22f);
            a = a * a;
            return new Color(Ink.r, Ink.g, Ink.b, a * 0.55f);
        }

        static Color BuildGroundTile(int x, int y)
        {
            float px = (x + 0.5f) / 32f, py = (y + 0.5f) / 32f;
            return GroundPaint(px, py, Grass, Grass, Earth, EarthDark);
        }

        static Color BuildHillBlob(int x, int y)
        {
            float px = (x + 0.5f) / 256f, py = (y + 0.5f) / 256f;
            // wide soft hill with a gentle bump
            float d = Ellipse(px, py, 0.5f, 0.28f, 0.52f, 0.55f);
            float a = SmoothEdge(d, 0.55f);
            a = a * a * (3f - 2f * a);
            return new Color(HillTeal.r, HillTeal.g, HillTeal.b, a * 0.85f);
        }

        static Color BuildAncientTree(int x, int y)
        {
            float px = (x + 0.5f) / 160f, py = (y + 0.5f) / 160f;
            // trunk: tapered vertical capsule
            float trunk = Circle(px, py, 0.5f, 0.42f, 0.05f);
            // canopy: three overlapping circles
            float c1 = Circle(px, py, 0.5f, 0.66f, 0.26f);
            float c2 = Circle(px, py, 0.34f, 0.58f, 0.2f);
            float c3 = Circle(px, py, 0.66f, 0.58f, 0.2f);
            float d = Mathf.Min(trunk, Mathf.Min(c1, Mathf.Min(c2, c3)));
            float a = SmoothEdge(d, 0.06f);
            return new Color(Ink.r, Ink.g, Ink.b, a * 0.92f);
        }

        static Color BuildPine(int x, int y)
        {
            float px = (x + 0.5f) / 32f, py = (y + 0.5f) / 32f;
            // three stacked triangles
            float t = 1f;
            for (int i = 0; i < 3; i++)
            {
                float cx = 0.5f, cy = 0.22f + i * 0.26f, hw = 0.5f - i * 0.13f, hh = 0.17f;
                float dx = Mathf.Abs(px - cx), dy = py - cy;
                float edge = Mathf.Max(dx / hw, Mathf.Abs(dy) / hh);
                t = Mathf.Min(t, edge - 1f);
            }
            float trunk = RoundRect(px, py, 0.5f, 0.06f, 0.05f, 0.08f, 0.02f);
            float d = Mathf.Min(t, trunk);
            float a = SmoothEdge(d, 0.06f);
            return new Color(Ink.r, Ink.g, Ink.b, a * 0.85f);
        }

        static Color BuildRock(int x, int y)
        {
            float px = (x + 0.5f) / 48f, py = (y + 0.5f) / 48f;
            float d = Ellipse(px, py, 0.5f, 0.42f, 0.44f, 0.34f);
            float a = SmoothEdge(d, 0.1f);
            Color c = Color.Lerp(HillDeep, SleepGrey, Mathf.Clamp01(py));
            return new Color(c.r, c.g, c.b, a);
        }

        static Color BuildGrassTuft(int x, int y)
        {
            float px = (x + 0.5f) / 32f, py = (y + 0.5f) / 32f;
            float blades = 1f;
            for (int i = 0; i < 5; i++)
            {
                float cx = 0.18f + i * 0.16f;
                float h = 0.55f + (i % 3) * 0.18f;
                float dx = Mathf.Abs(px - cx), dy = py;
                blades = Mathf.Min(blades, Mathf.Max(dx / 0.045f, (dy - h * 0.5f) / (h * 0.5f)) - 1f);
            }
            float a = SmoothEdge(blades, 0.08f);
            Color c = Color.Lerp(Grass, GrassDark, Mathf.Clamp01(py));
            return new Color(c.r, c.g, c.b, a);
        }

        static Color BuildSprout(int x, int y)
        {
            float px = (x + 0.5f) / 32f, py = (y + 0.5f) / 32f;
            // stem
            float stem = RoundRect(px, py, 0.5f, 0.5f, 0.035f, 0.3f, 0.03f);
            // two leaves
            float l1 = Ellipse(px, py, 0.42f, 0.62f, 0.14f, 0.06f);
            float l2 = Ellipse(px, py, 0.58f, 0.62f, 0.14f, 0.06f);
            float d = Mathf.Min(stem, Mathf.Min(l1, l2));
            float a = SmoothEdge(d, 0.06f);
            Color c = Color.Lerp(Gold, LeafGreen, Mathf.Clamp01(py * 1.2f));
            return new Color(c.r, c.g, c.b, a);
        }

        static Color BuildBounceFlower(int x, int y)
        {
            float px = (x + 0.5f) / 48f, py = (y + 0.5f) / 48f;
            // stem
            float stem = RoundRect(px, py, 0.5f, 0.24f, 0.03f, 0.22f, 0.03f);
            // two side leaves
            float l1 = Ellipse(px, py, 0.4f, 0.32f, 0.1f, 0.05f);
            float l2 = Ellipse(px, py, 0.6f, 0.32f, 0.1f, 0.05f);
            // tulip head: teardrop pointing up
            float head = Ellipse(px, py, 0.5f, 0.62f, 0.16f, 0.2f);
            float tip = Mathf.Max(Mathf.Abs(px - 0.5f) / 0.16f, (py - 0.86f) / 0.1f) - 1f;
            head = Mathf.Max(head, -tip); // sharpen the top
            float d = Mathf.Min(stem, Mathf.Min(l1, Mathf.Min(l2, head)));
            float a = SmoothEdge(d, 0.05f);
            // Near-white with soft shading so C's awake/sleep colour tint reads clearly
            float shade = Mathf.Clamp01(0.82f + (py - 0.5f) * 0.22f);
            Color stemC = new Color(0.72f, 0.78f, 0.7f, 1f);
            bool isStem = stem < Mathf.Min(l1, Mathf.Min(l2, head));
            Color c = isStem ? stemC : new Color(shade, shade, shade * 0.98f, 1f);
            return new Color(c.r, c.g, c.b, a);
        }

static Color BuildVinePlank(int x, int y)
        {
            float px = (x + 0.5f) / 64f, py = (y + 0.5f) / 64f;
            // Three horizontal boards with thin gaps: seamless when stretched.
            float board = 1f;
            for (int i = 0; i < 3; i++)
            {
                float cy = 0.18f + i * 0.34f;
                board = Mathf.Min(board, Mathf.Abs(py - cy) - 0.13f);
            }
            float a = SmoothEdge(board, 0.05f);
            Color c = Color.Lerp(Wood, WoodDark, Mathf.Clamp01(py * 1.3f));
            // Top highlight line
            float top = SmoothEdge(Mathf.Abs(py - 0.03f), 0.03f);
            c = Color.Lerp(c, Paper, top * 0.35f);
            return new Color(c.r, c.g, c.b, a);
        }

static Color BuildSeed(int x, int y)
        {
            float px = (x + 0.5f) / 32f, py = (y + 0.5f) / 32f;
            // teardrop seed: circle + pointed top
            float body = Ellipse(px, py, 0.5f, 0.55f, 0.18f, 0.22f);
            float tip = Mathf.Max(Mathf.Abs(px - 0.5f) / 0.18f, (py - 0.82f) / 0.12f) - 1f;
            float d = Mathf.Max(body, -tip);
            float a = SmoothEdge(d, 0.06f);
            Color c = Color.Lerp(Gold, GoldDeep, Mathf.Clamp01((py - 0.3f) * 1.6f));
            // highlight
            float hl = Circle(px, py, 0.44f, 0.48f, 0.05f);
            float ha = SmoothEdge(hl, 0.06f);
            c = Color.Lerp(c, Paper, ha * 0.7f);
            return new Color(c.r, c.g, c.b, a);
        }

        static Color BuildDoorFlower(int x, int y)
        {
            float px = (x + 0.5f) / 96f, py = (y + 0.5f) / 96f;
            // big closed bud: circle with three petal seams
            float bud = Ellipse(px, py, 0.5f, 0.56f, 0.3f, 0.34f);
            float tip = Mathf.Max(Mathf.Abs(px - 0.5f) / 0.3f, (py - 0.94f) / 0.08f) - 1f;
            bud = Mathf.Max(bud, -tip);
            // petal seams: thin vertical darker lines
            float seam1 = RoundRect(px, py, 0.5f, 0.55f, 0.012f, 0.32f, 0.01f);
            float seam2 = RoundRect(px, py, 0.38f, 0.55f, 0.012f, 0.3f, 0.01f);
            float seam3 = RoundRect(px, py, 0.62f, 0.55f, 0.012f, 0.3f, 0.01f);
            // base leaves
            float l1 = Ellipse(px, py, 0.3f, 0.14f, 0.16f, 0.08f);
            float l2 = Ellipse(px, py, 0.7f, 0.14f, 0.16f, 0.08f);
            float body = Mathf.Min(bud, Mathf.Min(l1, l2));
            float a = SmoothEdge(body, 0.05f);
            // Near-white petals so C's Closed/Open colour tint reads clearly
            float shade = Mathf.Clamp01(0.86f + (py - 0.3f) * 0.18f);
            Color c = new Color(shade, shade, shade * 0.97f, 1f);
            // seams
            float sa = SmoothEdge(Mathf.Min(seam1, Mathf.Min(seam2, seam3)), 0.03f);
            c = Color.Lerp(c, new Color(0.75f, 0.75f, 0.72f, 1f), sa * 0.55f);
            // leaves tint
            float la = SmoothEdge(Mathf.Min(l1, l2), 0.05f);
            c = Color.Lerp(c, new Color(0.7f, 0.76f, 0.68f, 1f), la * 0.95f);
            return new Color(c.r, c.g, c.b, a);
        }

static Color BuildWaterTile(int x, int y)
        {
            float px = (x + 0.5f) / 64f, py = (y + 0.5f) / 64f;
            Color deep = new Color(SlateSea.r, SlateSea.g, SlateSea.b, 0.75f);
            Color shallow = new Color(DawnBlue.r, DawnBlue.g, DawnBlue.b, 0.55f);
            Color c = Color.Lerp(shallow, deep, Mathf.Clamp01(py * 1.8f));
            // wave highlight lines
            float w1 = Mathf.Sin((px * 2f) * Mathf.PI * 2f) * 0.06f;
            float line1 = SmoothEdge(Mathf.Abs(py - 0.35f - w1), 0.045f);
            float line2 = SmoothEdge(Mathf.Abs(py - 0.72f + w1 * 0.7f), 0.05f);
            c = Color.Lerp(c, Paper, Mathf.Max(line1 * 0.5f, line2 * 0.4f));
            return c;
        }

        static Color BuildMistBand(int x, int y)
        {
            float px = (x + 0.5f) / 256f, py = (y + 0.5f) / 256f;
            float d = Ellipse(px, py, 0.5f, 0.5f, 0.52f, 0.42f);
            float a = SmoothEdge(d, 0.42f);
            a = a * a * (3f - 2f * a);
            return new Color(Paper.r, Paper.g, Paper.b, a * 0.5f);
        }

        static Color BuildDiamond(int x, int y)
        {
            float px = (x + 0.5f) / 16f, py = (y + 0.5f) / 16f;
            float dx = Mathf.Abs(px - 0.5f) / 0.45f, dy = Mathf.Abs(py - 0.5f) / 0.45f;
            float d = (dx + dy) - 1f;
            float a = SmoothEdge(d, 0.25f);
            return new Color(Gold.r, Gold.g, Gold.b, a);
        }

        static Color BuildSkyGradient(int x, int y)
        {
            float px = (x + 0.5f) / 256f, py = (y + 0.5f) / 256f;
            Color top = DawnBlue;
            Color mid = DawnPeach;
            Color bottom = Hex("F2C98F");
            Color c = py < 0.62f
                ? Color.Lerp(top, mid, Mathf.Clamp01(py / 0.62f))
                : Color.Lerp(mid, bottom, Mathf.Clamp01((py - 0.62f) / 0.38f));
            return new Color(c.r, c.g, c.b, 1f);
        }

        // Vertical beam, bright at the TOP (sunbeams from the sky)
        static Color BuildSunbeam(int x, int y)
        {
            float px = (x + 0.5f) / 32f, py = (y + 0.5f) / 32f;
            float horizontal = 1f - Mathf.Abs(px - 0.5f) * 2f;
            float falloff = Mathf.Clamp01(1f - py);
            float a = falloff * falloff * Mathf.Clamp01(horizontal * 3f);
            return new Color(1f, 0.96f, 0.88f, a * 0.9f);
        }

        // Vertical beam, bright at the BOTTOM (light pillar above seeds and doors)
        static Color BuildLightPillar(int x, int y)
        {
            float px = (x + 0.5f) / 32f, py = (y + 0.5f) / 32f;
            float horizontal = 1f - Mathf.Abs(px - 0.5f) * 2f;
            float falloff = Mathf.Clamp01(py);
            float a = falloff * falloff * Mathf.Clamp01(horizontal * 3f);
            return new Color(1f, 0.9f, 0.62f, a * 0.9f);
        }

        // Thin ring outline for expanding burst rings
        static Color BuildRing(int x, int y)
        {
            float px = (x + 0.5f) / 128f, py = (y + 0.5f) / 128f;
            float d = Circle(px, py, 0.5f, 0.5f, 0.5f);
            float band = Mathf.Abs(d - 0.06f);
            float a = SmoothEdge(band, 0.1f);
            return new Color(1f, 1f, 1f, a);
        }

        // Flat river stone with an incised pictogram: a bridge arc, a light dot
        // travelling to it, and (stone 1 only) a gold E glyph.

        static Color BuildChimeRope(int x, int y)
        {
            // 128px: a gently waving rope line down the centre (1x1 world)
            float px = (x + 0.5f) / 128f, py = (y + 0.5f) / 128f;
            float wave = Mathf.Sin(py * Mathf.PI * 6f) * 0.05f;
            float d = Mathf.Abs(px - 0.5f - wave) / 0.075f;
            float a = Mathf.Clamp01(1f - d);
            float wave2 = Mathf.Sin(py * Mathf.PI * 6f + Mathf.PI) * 0.05f;
            float d2 = Mathf.Abs(px - 0.5f - wave2) / 0.06f;
            a = Mathf.Max(a, Mathf.Clamp01(1f - d2) * 0.45f);
            return new Color(1f, 1f, 1f, a * 0.95f);
        }

        static Color BuildChimeTriangle(int x, int y)
        {
            // 64px: hanging chime piece - ring at the top, triangle below (1x1 world)
            float px = (x + 0.5f) / 64f, py = (y + 0.5f) / 64f;
            float ring = Mathf.Clamp01(0.5f - (Mathf.Abs(Circle(px, py, 0.5f, 0.84f, 0.08f)) - 0.05f) / 0.02f);
            float t = 0f;
            if (py < 0.82f && py > 0.1f)
            {
                float halfWidth = Mathf.Lerp(0.05f, 0.36f, Mathf.Clamp01((0.8f - py) / 0.6f));
                float edge = Mathf.Abs(px - 0.5f) / halfWidth - 1f;
                t = Mathf.Clamp01(0.5f - edge / 0.05f);
            }
            float shade = Mathf.Clamp01(0.82f - (px - 0.5f) * 0.35f);
            return new Color(shade, shade, shade, Mathf.Max(ring, t) * 0.96f);
        }

        static Color BuildChimeBell(int x, int y)
        {
            // 64px: rounded bell body with a small clapper below (1x1 world)
            float px = (x + 0.5f) / 64f, py = (y + 0.5f) / 64f;
            float body = Circle(px, py, 0.5f, 0.6f, 0.24f);
            float clapper = Circle(px, py, 0.5f, 0.26f, 0.07f);
            float d = Mathf.Min(body, clapper);
            float a = SmoothEdge(d, 0.08f);
            float shade = Mathf.Clamp01(0.85f - (px - 0.5f) * 0.3f);
            return new Color(shade, shade, shade, a);
        }
        static Color BuildHintStone(int x, int y, bool withKey)
        {
            float px = (x + 0.5f) / 96f, py = (y + 0.5f) / 96f;
            // Stone body
            float stone = Ellipse(px, py, 0.5f, 0.42f, 0.44f, 0.3f);
            float a = SmoothEdge(stone, 0.08f);
            Color body = Color.Lerp(new Color(0.55f, 0.58f, 0.55f, 1f), new Color(0.42f, 0.46f, 0.43f, 1f), Mathf.Clamp01(py * 2f));

            // Pictogram lines (incised: darker than the stone)
            Color line = new Color(0.22f, 0.26f, 0.24f, 1f);
            float marks = 1f;

            // Bridge arc: half-ring band
            float arc = Mathf.Abs(Mathf.Sqrt((px - 0.5f) * (px - 0.5f) + (py - 0.42f) * (py - 0.42f)) - 0.16f);
            float arcBand = SmoothEdge(arc, 0.02f);
            if (py > 0.42f) arcBand = 0f;
            marks = Mathf.Min(marks, arcBand > 0f ? 0f : 1f);

            // Light dot above the arc
            float dot = Circle(px, py, 0.5f, 0.66f, 0.035f);
            if (dot < 0f) marks = 0f;

            // Small figure at the left (a dot + tiny arc body)
            float fig = Circle(px, py, 0.2f, 0.52f, 0.05f);
            if (fig < 0f) marks = 0f;

            if (withKey)
            {
                // Gold E glyph at the right: vertical bar + three bars
                float bar = RoundRect(px, py, 0.78f, 0.52f, 0.014f, 0.075f, 0.01f);
                for (int i = 0; i < 3; i++)
                {
                    float cy = 0.455f + i * 0.065f;
                    bar = Mathf.Min(bar, RoundRect(px, py, 0.815f, cy, 0.045f, 0.013f, 0.01f));
                }
                if (bar < 0f)
                {
                    body = Color.Lerp(body, new Color(0.85f, 0.7f, 0.35f, 1f), 0.9f);
                    marks = 0f;
                }
            }

            if (marks <= 0f) return new Color(line.r, line.g, line.b, a);
            return new Color(body.r, body.g, body.b, a);
        }
    }
}