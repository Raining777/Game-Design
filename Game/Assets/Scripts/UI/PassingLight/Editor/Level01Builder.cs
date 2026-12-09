using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;

namespace PassingLight.Editor
{
    /// <summary>
    /// A's Level 1 assembly: builds Assets/Scenes/Level01.unity from D's
    /// greybox layout (PR #22) using B/C's real prefabs, plus A's UI, hints,
    /// checkpoint/fall-zone glue and a provisional storybook visual layer.
    ///
    /// B/C/E files are NOT modified: overrides and added components live on
    /// prefab INSTANCES in this scene only. Provisional art lives in
    /// Assets/UI/PassingLight/Resources/WorldArt/ (A's folder) until E
    /// replaces it.
    ///
    /// Layout corrections from the design audit:
    ///   - Pits widened to 12 units (9 was single-jump clearable, so the E
    ///     lesson could be skipped); bridges grown to match.
    ///   - Pit 1 is soft (safe shelf, no hazard) so first bridge failures are
    ///     gentle, matching the story doc; pit 2 stays a real hazard.
    ///   - Ground blocks run flush to both walls (no endless-fall slots).
    ///   - Debug keys are cleared on the player instance.
    ///   - VineBridge Platform is aligned to the root (surface flush at y=0,
    ///     trigger spans -0.7..0.3, always within E range).
    ///
    /// Batch entry:  Unity.exe -batchmode -quit -projectPath Game
    ///   -executeMethod PassingLight.Editor.Level01Builder.BuildAll
    /// </summary>
    public static class Level01Builder
    {
        const string ScenePath = "Assets/Scenes/Level01.unity";
        const string LevelUIPath = "Assets/Prefabs/UI/PassingLight/PassingLightLevelUI.prefab";
        const string WorldFolder = "Assets/UI/PassingLight/World";
        const string PhysicsMatPath = WorldFolder + "/TerrainNoFriction.physicsMaterial2D";

        static readonly Color Ink = Hex("203B37");
        static readonly Color Paper = Hex("F7F4E8");
        static readonly Color Gold = Hex("F0CB72");
        static readonly Color DawnBlue = Hex("7FA6B8");
        static readonly Color DawnPeach = Hex("F5C88C");
        static readonly Color HillTeal = Hex("4E6B60");
        static readonly Color HillDeep = Hex("33524B");
        static readonly Color SlateSea = Hex("5C7C84");
        static readonly Color SleepGrey = Hex("8C9694");

        [MenuItem("Passing Light/Level 01/Rebuild Level 01 Scene...")]
        public static void RebuildMenu()
        {
            if (!EditorUtility.DisplayDialog("Rebuild Level 01 scene?",
                "This replaces Assets/Scenes/Level01.unity. Save your changes before continuing.\n" +
                "Team note: D owns Level01 normally; A registers this occupation on Issue #1.",
                "Rebuild", "Cancel")) return;
            BuildAll();
        }

        public static void BuildAll()
        {
            ProceduralSprites.BuildAll();
            PassingLightUITools.GenerateForBatch(); // Rebuilds A's UI prefabs, MainMenu, Sandbox_A
            Build();
            Debug.Log("LEVEL01_GENERATED: Level01.unity assembled with A's UI and provisional art.");
        }

        public static void Build()
        {
            AssetDatabase.Refresh();
            PhysicsMaterial2D frictionless = GetOrCreateFrictionlessMaterial();

            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // ---------------------------------------------------------------
            // Camera (B's CameraFollow with bounds tuned for this level)
            // ---------------------------------------------------------------
            Camera camera = NewCamera();
            CameraFollow follow = camera.gameObject.AddComponent<CameraFollow>();
            follow.useBounds = true;
            follow.minPosition = new Vector2(0f, -2.4f);
            follow.maxPosition = new Vector2(51.6f, 3.6f);
            follow.smoothTime = 0.18f;

            // ---------------------------------------------------------------
            // Background layers (parallax, no colliders)
            // ---------------------------------------------------------------
            GameObject background = Root("Background");

            // Sky gradient + dawn sun (nearly screen-locked)
            AddParallax(SpriteObject("Dawn Sky", background.transform, new Vector3(26f, 2.6f, 25f), new Vector3(95f, 22f, 1f), Color.white, ProceduralSprites.SkyGradient(), -31, false), 0.05f, new Vector3(26f, 2.6f, 0f));
            SpriteObject("Dawn Sun", background.transform, new Vector3(12f, -0.8f, 24f), new Vector3(17f, 8f, 1f), new Color(DawnPeach.r, DawnPeach.g, DawnPeach.b, 0.55f), ProceduralSprites.SunGlow(), -30, true);
            SpriteObject("Horizon Peach", background.transform, new Vector3(26f, -2.2f, 23f), new Vector3(60f, 3.5f, 1f), new Color(DawnPeach.r, DawnPeach.g, DawnPeach.b, 0.22f), ProceduralSprites.MistBand(), -29, true);

            // Far hills + mist (parallax 0.15)
            Sprite farHillA = ProceduralSprites.HillBlob();
            AddParallax(SpriteObject("Far Hill A", background.transform, new Vector3(2f, -3.2f, 22f), new Vector3(34f, 9f, 1f), new Color(HillTeal.r, HillTeal.g, HillTeal.b, 0.42f), farHillA, -28, false), 0.15f, new Vector3(2f, -3.2f, 0f));
            AddParallax(SpriteObject("Far Hill B", background.transform, new Vector3(40f, -3.6f, 22f), new Vector3(40f, 10f, 1f), new Color(HillTeal.r, HillTeal.g, HillTeal.b, 0.36f), farHillA, -28, false), 0.15f, new Vector3(40f, -3.6f, 0f));
            AddParallax(SpriteObject("Mist Band A", background.transform, new Vector3(26f, -1.8f, 21.5f), new Vector3(95f, 3.4f, 1f), new Color(Paper.r, Paper.g, Paper.b, 0.32f), ProceduralSprites.MistBand(), -27, false), 0.2f, new Vector3(26f, -1.8f, 0f));

            // Mid hills (parallax 0.3)
            AddParallax(SpriteObject("Mid Hill A", background.transform, new Vector3(-2f, -2.7f, 21f), new Vector3(30f, 8f, 1f), new Color(HillDeep.r, HillDeep.g, HillDeep.b, 0.55f), farHillA, -26, false), 0.3f, new Vector3(-2f, -2.7f, 0f));
            AddParallax(SpriteObject("Mid Hill B", background.transform, new Vector3(46f, -3f, 21f), new Vector3(38f, 9f, 1f), new Color(HillDeep.r, HillDeep.g, HillDeep.b, 0.5f), farHillA, -26, false), 0.3f, new Vector3(46f, -3f, 0f));
            AddParallax(SpriteObject("Mist Band B", background.transform, new Vector3(26f, -0.9f, 20.5f), new Vector3(95f, 2.6f, 1f), new Color(Paper.r, Paper.g, Paper.b, 0.2f), ProceduralSprites.MistBand(), -25, false), 0.35f, new Vector3(26f, -0.9f, 0f));

            // Ancient tree + sleeping sea far beyond the exit (story foreshadowing)
            SpriteObject("Ancient Tree", background.transform, new Vector3(67.5f, 2.6f, 22.5f), new Vector3(11f, 14f, 1f), new Color(Ink.r, Ink.g, Ink.b, 0.55f), ProceduralSprites.AncientTree(), -28, false);
            SpriteObject("Sleeping Sea", background.transform, new Vector3(70f, -4.6f, 23f), new Vector3(30f, 3f, 1f), new Color(SlateSea.r, SlateSea.g, SlateSea.b, 0.6f), ProceduralSprites.MistBand(), -29, false);

            // Pine silhouettes (parallax 0.55, behind terrain)
            float[] pineX = { -5.6f, 6.5f, 27f, 33.5f, 45f, 56f };
            Sprite pine = ProceduralSprites.Pine();
            foreach (float x in pineX)
            {
                AddParallax(SpriteObject("Pine", background.transform, new Vector3(x, 0.5f, 19f), new Vector3(2.6f, 4.4f, 1f), new Color(Ink.r, Ink.g, Ink.b, 0.6f), pine, -24, false), 0.55f, new Vector3(x, 0.5f, 0f));
            }

            // Sunbeams over the spawn valley
            float[] beamX = { -7f, -3f, 1f };
            Sprite beam = ProceduralSprites.Sunbeam();
            foreach (float x in beamX)
            {
                GameObject sunbeam = SpriteObject("Sunbeam", background.transform, new Vector3(x, 5.6f, 20f), new Vector3(2.4f, 15f, 1f), new Color(1f, 0.97f, 0.9f, 0.10f), beam, -23, true);
                sunbeam.transform.localRotation = Quaternion.Euler(0f, 0f, 12f);
            }

            // ---------------------------------------------------------------
            // Terrain (corrected greybox layout, layer 3 = Ground)
            // ---------------------------------------------------------------
            GameObject terrainRoot = Root("Terrain");
            Sprite groundTile = ProceduralSprites.GroundTile();

            TerrainBlock("Ground_Start", terrainRoot.transform, new Vector2(0.75f, -2.5f), new Vector2(18.5f, 5f), frictionless, groundTile, Color.white);
            TerrainBlock("Ground_Middle", terrainRoot.transform, new Vector2(28f, -2.5f), new Vector2(12f, 5f), frictionless, groundTile, Color.white);
            TerrainBlock("Ground_End", terrainRoot.transform, new Vector2(53.25f, -2.5f), new Vector2(14.5f, 5f), frictionless, groundTile, Color.white);
            TerrainBlock("Pit1_Floor", terrainRoot.transform, new Vector2(16f, -4.5f), new Vector2(12f, 1f), frictionless, groundTile, new Color(0.72f, 0.75f, 0.69f, 1f));
            TerrainBlock("Pit1_Shelf", terrainRoot.transform, new Vector2(16f, -2.5f), new Vector2(12f, 1f), frictionless, groundTile, new Color(0.85f, 0.86f, 0.82f, 1f));
            TerrainBlock("Pit2_Floor", terrainRoot.transform, new Vector2(40f, -4.5f), new Vector2(12f, 1f), frictionless, groundTile, new Color(0.72f, 0.75f, 0.69f, 1f));
            TerrainBlock("Pit2_StepBack", terrainRoot.transform, new Vector2(35.5f, -2.75f), new Vector2(1.5f, 2.5f), frictionless, groundTile, new Color(0.8f, 0.82f, 0.77f, 1f));
            TerrainBlock("Ledge_Seed1", terrainRoot.transform, new Vector2(4f, 0.6f), new Vector2(2f, 1.2f), frictionless, groundTile, new Color(0.85f, 0.86f, 0.82f, 1f));
            TerrainBlock("HighLedge_Seed2", terrainRoot.transform, new Vector2(28.5f, 4.3f), new Vector2(5f, 1f), frictionless, groundTile, new Color(0.8f, 0.83f, 0.78f, 1f));
            TerrainBlock("HighLedge_Seed3", terrainRoot.transform, new Vector2(51.5f, 4.3f), new Vector2(5f, 1f), frictionless, groundTile, new Color(0.8f, 0.83f, 0.78f, 1f));

            // Boundary walls: invisible colliders so the dawn vista stays open
            InvisibleWall("Wall_LeftBound", terrainRoot.transform, new Vector2(-8.5f, 2.5f), new Vector2(1f, 15f), frictionless);
            InvisibleWall("Wall_RightBound", terrainRoot.transform, new Vector2(60.5f, 2.5f), new Vector2(1f, 15f), frictionless);

            // Stream water in pit 2 (decoration only; the fall zone is beneath)
            GameObject waterB = SpriteObject("Stream Pit 2", terrainRoot.transform, new Vector3(40f, -3.55f, -0.3f), new Vector3(12.4f, 1.1f, 1f), Color.white, ProceduralSprites.WaterTile(), 2, false);
            waterB.AddComponent<WaterSurfaceAnim>();

            // Soft dark patches on the ground so the terrain reads less flat
            Sprite mottle = ProceduralSprites.SoftCircle();
            float[][] mottleSpots = {
                new[] { -4.5f, -0.7f, 2.4f, 0.9f }, new[] { 2.5f, -1.9f, 3.4f, 1.1f },
                new[] { 7.5f, -0.5f, 2.6f, 0.8f }, new[] { 12.5f, -1.2f, 2.0f, 0.8f },
                new[] { 16f, -2.5f, 2.6f, 0.5f }, new[] { 26.5f, -1.3f, 2.8f, 1.0f },
                new[] { 31.5f, -0.4f, 2.4f, 0.7f }, new[] { 40f, -4.3f, 2.2f, 0.5f },
                new[] { 50.5f, -1.5f, 3.2f, 1.0f }, new[] { 56.5f, -0.6f, 2.8f, 0.8f },
                new[] { 14.5f, -4.3f, 2.2f, 0.5f },
            };
            foreach (float[] spot in mottleSpots)
            {
                SpriteObject("Ground Mottle", terrainRoot.transform, new Vector3(spot[0], spot[1], -0.2f), new Vector3(spot[2], spot[3], 1f), new Color(HillDeep.r, HillDeep.g, HillDeep.b, 0.16f), mottle, 1, false);
            }

            // ---------------------------------------------------------------
            // Dressing: grass, boulders, reeds, broken bridge, hint stones
            // ---------------------------------------------------------------
            GameObject dressing = Root("Dressing");

            float[] tuftX = { -6.5f, -1.2f, 7.8f, 13.5f, 19f, 24f, 31.5f, 41.5f, 46.8f, 49.5f, 54f, 58.5f };
            Sprite grassTuft = ProceduralSprites.GrassTuft();
            foreach (float x in tuftX)
            {
                SpriteObject("Grass", dressing.transform, new Vector3(x, 0.12f, -0.1f), new Vector3(1.1f, 0.75f, 1f), new Color(1f, 1f, 1f, 0.9f), grassTuft, 1, false);
            }

            // Boulders: 2-3 overlapping soft circles each
            float[][] boulderSpots = { new[] { 9.4f, 0f }, new[] { 22.6f, 0f }, new[] { 33.4f, 0f }, new[] { 46.4f, 0f }, new[] { 58.9f, 0f } };
            Sprite softCircle = ProceduralSprites.SoftCircle();
            foreach (float[] spot in boulderSpots)
            {
                BuildBoulder(dressing.transform, spot[0], softCircle);
            }

            // Reeds at the pit edges (sway via AmbientFloat)
            float[] reedSpots = { 10.3f, 21.7f, 34.3f, 45.7f };
            foreach (float x in reedSpots)
            {
                GameObject reed = SpriteObject("Reeds", dressing.transform, new Vector3(x, -0.3f, -0.15f), new Vector3(1.6f, 1.8f, 1f), new Color(1f, 1f, 1f, 0.9f), grassTuft, 1, false);
                reed.AddComponent<AmbientFloat>();
            }

            // Broken bridge remnant at pit 1's left edge: silent story
            GameObject remnant = new GameObject("Broken Bridge Remnant");
            remnant.transform.SetParent(dressing.transform, false);
            remnant.transform.position = new Vector3(10.6f, -0.35f, -0.2f);
            for (int i = 0; i < 3; i++)
            {
                GameObject plank = SpriteObject("Plank " + i, remnant.transform, new Vector3(0.25f * i, -0.3f * i, 0f), new Vector3(0.85f, 0.16f, 1f), new Color(Ink.r, Ink.g, Ink.b, 0.55f), ProceduralSprites.VinePlank(), 2, false);
                plank.transform.localRotation = Quaternion.Euler(0f, 0f, 18f + i * 12f);
            }

            // Hint stones with pictograms before each pit
            SpriteObject("Hint Stone 1", dressing.transform, new Vector3(8.9f, 0.32f, -0.15f), new Vector3(1.3f, 0.95f, 1f), new Color(1f, 1f, 1f, 0.95f), ProceduralSprites.HintStone1(), 1, false);
            SpriteObject("Hint Stone 2", dressing.transform, new Vector3(32.9f, 0.32f, -0.15f), new Vector3(1.3f, 0.95f, 1f), new Color(1f, 1f, 1f, 0.95f), ProceduralSprites.HintStone2(), 1, false);

            // ---------------------------------------------------------------
            // Gameplay: player, seeds, bridges, flowers, exit, progress
            // ---------------------------------------------------------------
            GameObject gameplay = Root("Gameplay");

            // Player (B's prefab). Scene overrides: firefly visual, light orb, no debug key.
            GameObject player = Instantiate("Assets/Prefabs/Player/Player.prefab", gameplay.transform);
            player.name = "Player";
            player.transform.position = new Vector3(-5f, 0.55f, -1f);

            SetPrivateRef(player.GetComponent<PlayerLight>(), "orbPrefab", AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Interaction/LightOrb.prefab"));
            SetEnum(player.GetComponent<PlayerLight>(), "debugResetKey", (int)KeyCode.None);

            GameObject playerVisual = SpriteObject("Visual", player.transform, new Vector3(0f, 0.2f, 0f), new Vector3(0.85f, 0.85f, 1f), Gold, softCircle, 5, true);
            PlayerVisualGlow visualGlow = playerVisual.AddComponent<PlayerVisualGlow>();
            visualGlow.playerLight = player.GetComponent<PlayerLight>();

            // E's firefly character (from E's branch, unmodified): shows the real
            // character when the art is present; falls back to the glow dot.
            // Provisional wiring by A until E02 lands the official animation rig.
            RuntimeAnimatorController fireflyController = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(
                "Assets/Scenes/Sandbox/FireflyWalk/RightWalk.controller");
            if (fireflyController != null)
            {
                Sprite fireflyIdle = null;
                foreach (Object asset in AssetDatabase.LoadAllAssetsAtPath("Assets/Scenes/Sandbox/FireflyWalk/FireflyWalk.png"))
                {
                    Sprite sub = asset as Sprite;
                    if (sub != null && sub.name == "Right_1") { fireflyIdle = sub; break; }
                }
                if (fireflyIdle != null)
                {
                    GameObject character = SpriteObject("Character (E's firefly, provisional)", player.transform, new Vector3(0f, 0.1f, 0f), new Vector3(0.85f, 0.85f, 1f), Color.white, fireflyIdle, 6, false);
                    Animator animator = character.AddComponent<Animator>();
                    animator.runtimeAnimatorController = fireflyController;
                    visualGlow.characterSprite = character.GetComponent<SpriteRenderer>();
                    visualGlow.characterAnimator = animator;
                    visualGlow.characterParent = character.transform;
                    playerVisual.transform.localScale = new Vector3(0.55f, 0.55f, 1f);
                }
            }

            follow.target = player.transform;

            // Seeds (C's prefabs) at the corrected positions, with halo + pillar
            Sprite seedSprite = ProceduralSprites.SeedSprite();
            BuildSeed(gameplay.transform, "Seed_1 (ledge, teaches jump)", new Vector3(4f, 2f, -0.5f), seedSprite, softCircle);
            BuildSeed(gameplay.transform, "Seed_2 (high ledge, needs BounceFlower_1)", new Vector3(28.5f, 5.5f, -0.5f), seedSprite, softCircle);
            BuildSeed(gameplay.transform, "Seed_3 (high ledge, needs BounceFlower_2)", new Vector3(51f, 5.5f, -0.5f), seedSprite, softCircle);

            // Vine bridges over the pits (12 wide, platform surface flush at y=0)
            BuildVineBridge(gameplay.transform, "VineBridge_1 (over Pit1)", new Vector3(16f, -0.2f, -0.6f), 12f);
            BuildVineBridge(gameplay.transform, "VineBridge_2 (over Pit2)", new Vector3(40f, -0.2f, -0.6f), 12f);

            // Bounce flowers (touch-activated, no light needed)
            Sprite flowerSprite = ProceduralSprites.BounceFlowerSprite();
            GameObject flower1 = Instantiate("Assets/Prefabs/Interaction/BounceFlower.prefab", gameplay.transform);
            flower1.name = "BounceFlower_1 (to Seed2 ledge)";
            flower1.transform.position = new Vector3(24.5f, 0.44f, -0.6f);
            OverrideSprite(flower1, flowerSprite);

            GameObject flower2 = Instantiate("Assets/Prefabs/Interaction/BounceFlower.prefab", gameplay.transform);
            flower2.name = "BounceFlower_2 (to Seed3 ledge)";
            flower2.transform.position = new Vector3(48.5f, 0.44f, -0.6f);
            OverrideSprite(flower2, flowerSprite);

            // Exit door flower with glow + socket dots
            GameObject exit = Instantiate("Assets/Prefabs/Interaction/ExitFlower.prefab", gameplay.transform);
            exit.name = "ExitFlower (door flower)";
            exit.transform.position = new Vector3(57f, 1f, -0.5f);
            OverrideSprite(exit, ProceduralSprites.DoorFlowerSprite());
            BuildDoorDecoration(exit, softCircle);

            // Level progress (C's prefab)
            GameObject progress = Instantiate("Assets/Prefabs/Interaction/LevelProgress.prefab", gameplay.transform);
            progress.transform.position = new Vector3(0f, 8f, 0f);

            // Checkpoints (B's tag + A's notifier + visual)
            Sprite sprout = ProceduralSprites.Sprout();
            BuildCheckpoint(gameplay.transform, "Checkpoint_1", new Vector2(23.5f, 0.6f), "First glade", sprout, softCircle);
            BuildCheckpoint(gameplay.transform, "Checkpoint_2", new Vector2(47.5f, 0.6f), "By the old rock", sprout, softCircle);

            // Fall zone in pit 2 only (pit 1 is the gentle tutorial shelf)
            BuildFallZone(gameplay.transform, "FallZone_Pit2", new Vector2(40f, -3.2f), new Vector2(11.6f, 1.6f));

            // ---------------------------------------------------------------
            // Ambient fireflies + wisp guide + world feedback
            // ---------------------------------------------------------------
            BuildFireflies(gameplay.transform, new Vector3(6f, 3f, -2f), new Vector3(24f, 8f, 1f), 2.5f, 30);
            BuildFireflies(gameplay.transform, new Vector3(30f, 4.5f, -2f), new Vector3(22f, 8f, 1f), 2f, 26);
            BuildFireflies(gameplay.transform, new Vector3(50f, 3.5f, -2f), new Vector3(20f, 7f, 1f), 2f, 24);
            BuildFireflies(gameplay.transform, new Vector3(16f, -1.6f, -2f), new Vector3(8f, 2f, 1f), 1f, 10);

            GameObject wisp = SpriteObject("Wisp Guide", gameplay.transform, new Vector3(-5f, 2f, -3f), new Vector3(0.35f, 0.35f, 1f), new Color(1f, 0.9f, 0.6f, 0.8f), softCircle, 11, true);
            WispGuide wispGuide = wisp.AddComponent<WispGuide>();
            wispGuide.player = player.transform;
            wispGuide.waypoints = new[]
            {
                new Vector3(4f, 2.4f, -3f),    // Seed 1
                new Vector3(16f, 0.6f, -3f),   // Bridge 1
                new Vector3(28.5f, 5.9f, -3f), // Seed 2
                new Vector3(40f, 0.6f, -3f),   // Bridge 2
                new Vector3(51f, 5.9f, -3f),   // Seed 3
                new Vector3(57f, 2f, -3f),     // Gate
            };

            gameplay.AddComponent<WorldFeedback>();

            // ---------------------------------------------------------------
            // A's UI and flow
            // ---------------------------------------------------------------
            GameObject uiRoot = Instantiate(LevelUIPath, null);
            if (uiRoot == null)
            {
                Debug.LogError("Level01Builder: could not instantiate the Level UI prefab; run PassingLightUITools.GenerateForBatch first.");
                return;
            }
            uiRoot.name = "A Level UI and Flow";
            PassingLightGame flow = uiRoot.GetComponent<PassingLightGame>();
            flow.ui = uiRoot.GetComponentInChildren<PassingLightUI>(true);
            flow.isMenu = false;
            flow.playScene = "Level01";
            flow.nextScene = "Level02";
            flow.previewInPlace = false;
            flow.levelAdapter = uiRoot.AddComponent<LevelSessionAdapter>();

            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

            // ---------------------------------------------------------------
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), ScenePath);
        }

        // ==================================================================
        // Helpers
        // ==================================================================

        static Color Hex(string hex)
        {
            ColorUtility.TryParseHtmlString("#" + hex, out Color c);
            return c;
        }

        static Camera NewCamera()
        {
            GameObject go = new GameObject("Main Camera");
            go.tag = "MainCamera";
            go.transform.position = new Vector3(-1f, 1f, -10f);
            Camera camera = go.AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = 5f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = DawnBlue;
            go.AddComponent<AudioListener>();
            return camera;
        }

        static GameObject Root(string name)
        {
            GameObject root = new GameObject(name);
            root.transform.position = Vector3.zero;
            return root;
        }

        static GameObject SpriteObject(string name, Transform parent, Vector3 position, Vector3 scale, Color color, Sprite sprite, int sortingOrder, bool additive)
        {
            GameObject go = new GameObject(name);
            if (parent != null) go.transform.SetParent(parent, false);
            go.transform.position = position;
            go.transform.localScale = scale;
            SpriteRenderer renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.color = color;
            renderer.sortingOrder = sortingOrder;
            if (additive)
            {
                renderer.sharedMaterial = new Material(Shader.Find("Legacy Shaders/Particles/Additive"));
            }
            return go;
        }

        static void AddParallax(GameObject go, float factor, Vector3 anchor)
        {
            AmbientParallax parallax = go.AddComponent<AmbientParallax>();
            SerializedObject so = new SerializedObject(parallax);
            so.FindProperty("parallaxFactor").floatValue = factor;
            so.FindProperty("worldAnchor").vector3Value = anchor;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static GameObject TerrainBlock(string name, Transform parent, Vector2 center, Vector2 size, PhysicsMaterial2D material, Sprite tile, Color tint)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(center.x, center.y, 0f);
            go.layer = 3; // Ground

            SpriteRenderer renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = tile;
            renderer.drawMode = SpriteDrawMode.Tiled;
            renderer.size = size;
            renderer.color = tint;
            renderer.sortingOrder = 0;

            BoxCollider2D collider = go.AddComponent<BoxCollider2D>();
            collider.size = size;
            collider.sharedMaterial = material;
            return go;
        }

        static GameObject InvisibleWall(string name, Transform parent, Vector2 center, Vector2 size, PhysicsMaterial2D material)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(center.x, center.y, 0f);
            go.layer = 3;
            BoxCollider2D collider = go.AddComponent<BoxCollider2D>();
            collider.size = size;
            collider.sharedMaterial = material;
            return go;
        }

        static void BuildBoulder(Transform parent, float x, Sprite softCircle)
        {
            GameObject boulder = new GameObject("Boulder");
            boulder.transform.SetParent(parent, false);
            boulder.transform.position = new Vector3(x, -0.1f, -0.15f);
            float[] sizes = { 0.9f, 0.62f, 0.45f };
            Vector2[] offsets = { new Vector2(0f, 0.32f), new Vector2(0.55f, 0.16f), new Vector2(-0.5f, 0.12f) };
            for (int i = 0; i < 3; i++)
            {
                GameObject circle = SpriteObject("Stone " + i, boulder.transform, new Vector3(offsets[i].x, offsets[i].y, 0f), Vector3.one * sizes[i] * 2f, new Color(HillDeep.r, HillDeep.g, HillDeep.b, 0.92f), softCircle, 2, false);
                circle.name = "Stone " + i;
            }
            SpriteObject("Highlight", boulder.transform, new Vector3(-0.28f, 0.5f, 0f), new Vector3(0.5f, 0.5f, 1f), new Color(Paper.r, Paper.g, Paper.b, 0.14f), softCircle, 2, false);
        }

        static GameObject Instantiate(string prefabPath, Transform parent)
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            if (prefab == null)
            {
                Debug.LogError("Level01Builder: prefab not found at " + prefabPath);
                return null;
            }
            GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            if (parent != null) instance.transform.SetParent(parent, false);
            return instance;
        }

        static void SetPrivateRef(Component component, string field, object value)
        {
            SerializedObject so = new SerializedObject(component);
            SerializedProperty prop = so.FindProperty(field);
            if (prop == null)
            {
                Debug.LogWarning("Level01Builder: field not found: " + field + " on " + component);
                return;
            }
            if (value is string s) prop.stringValue = s;
            else if (value is Object o) prop.objectReferenceValue = o;
            else Debug.LogWarning("Level01Builder: unsupported value type for " + field);
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static void SetEnum(Component component, string field, int value)
        {
            SerializedObject so = new SerializedObject(component);
            SerializedProperty prop = so.FindProperty(field);
            if (prop == null) return;
            prop.enumValueIndex = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        // Replaces the first SpriteRenderer found under the instance (C's
        // committed prefabs reference sprites that were never pushed, so on a
        // fresh clone the objects are invisible without this override).
        static void OverrideSprite(GameObject instance, Sprite sprite)
        {
            foreach (SpriteRenderer renderer in instance.GetComponentsInChildren<SpriteRenderer>(true))
            {
                renderer.sprite = sprite;
                return;
            }
        }

        static void BuildSeed(Transform parent, string name, Vector3 position, Sprite seedSprite, Sprite softCircle)
        {
            GameObject seed = Instantiate("Assets/Prefabs/Interaction/Seed.prefab", parent);
            seed.name = name;
            seed.transform.position = position;
            OverrideSprite(seed, seedSprite);

            // Halo + light pillar (decoration children of the seed instance)
            GameObject glow = SpriteObject("Glow", seed.transform, new Vector3(0f, 0.1f, 0.1f), new Vector3(1.6f, 1.6f, 1f), new Color(1f, 1f, 1f, 0.4f), softCircle, 4, true);
            SoftGlowPulse pulse = glow.AddComponent<SoftGlowPulse>();
            pulse.receiver = null;
            pulse.followReceiver = false;
            pulse.awakeAlpha = 0.38f;
            pulse.pulseAmount = 0.2f;
            pulse.pulseSpeed = 2.4f;

            GameObject pillar = SpriteObject("Pillar", seed.transform, new Vector3(0f, 0.9f, 0.05f), new Vector3(0.7f, 2.4f, 1f), new Color(1f, 0.9f, 0.62f, 0.2f), ProceduralSprites.LightPillar(), 3, true);
            SeedBeamFx beam = pillar.AddComponent<SeedBeamFx>();
            beam.seed = seed.GetComponent<Seed>();
            beam.beamAlpha = 0.18f;
        }

        static void BuildDoorDecoration(GameObject exit, Sprite softCircle)
        {
            // Breathing glow that brightens when the door opens
            GameObject glow = SpriteObject("Glow", exit.transform, new Vector3(0f, 0.3f, 0.15f), new Vector3(3.4f, 3.4f, 1f), new Color(1f, 1f, 1f, 0.3f), softCircle, 3, true);
            DoorFlowerGlow doorGlow = glow.AddComponent<DoorFlowerGlow>();
            doorGlow.exitFlower = exit.GetComponent<ExitFlower>();

            // Three sockets on the bud that fill with gold as seeds are found
            doorGlow.sockets = new SpriteRenderer[3];
            for (int i = 0; i < 3; i++)
            {
                GameObject socket = SpriteObject("Socket " + i, exit.transform, new Vector3(-0.18f + i * 0.18f, 1.15f + i * 0.12f, 0.2f), new Vector3(0.16f, 0.16f, 1f), Color.white, softCircle, 4, false);
                doorGlow.sockets[i] = socket.GetComponent<SpriteRenderer>();
            }

            // Light pillar above the door (appears soft; brightens with the glow)
            SpriteObject("Pillar", exit.transform, new Vector3(0f, 1.8f, 0.1f), new Vector3(1.1f, 3.4f, 1f), new Color(1f, 0.9f, 0.62f, 0.16f), ProceduralSprites.LightPillar(), 3, true);
        }

        static void BuildVineBridge(Transform parent, string name, Vector3 position, float width)
        {
            GameObject bridge = Instantiate("Assets/Prefabs/Interaction/VineBridge.prefab", parent);
            bridge.name = name;
            bridge.transform.position = position;

            // Widen the E-detection trigger to the whole bridge
            foreach (BoxCollider2D collider in bridge.GetComponents<BoxCollider2D>())
            {
                if (collider.isTrigger)
                {
                    collider.size = new Vector2(width, 1f);
                }
            }

            // Platform: spans the pit, surface flush with the ground tops
            Transform platform = bridge.transform.Find("Platform");
            if (platform != null)
            {
                platform.localScale = new Vector3(width, platform.localScale.y, 1f);
                platform.localPosition = new Vector3(0f, 0f, -0.01f);
                SpriteRenderer platformRenderer = platform.GetComponent<SpriteRenderer>();
                if (platformRenderer != null) platformRenderer.sprite = ProceduralSprites.VinePlank();
            }
            else
            {
                Debug.LogWarning("Level01Builder: VineBridge has no Platform child: " + name);
            }
        }

        static void BuildCheckpoint(Transform parent, string name, Vector2 position, string displayName, Sprite sprout, Sprite glowSprite)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(position.x, position.y, -0.4f);
            go.tag = "Checkpoint";

            BoxCollider2D trigger = go.AddComponent<BoxCollider2D>();
            trigger.isTrigger = true;
            trigger.size = new Vector2(0.9f, 2.6f);

            CheckpointNotifier notifier = go.AddComponent<CheckpointNotifier>();
            SetPrivateRef(notifier, "displayName", displayName);

            // Dormant sprout + glow that appears once activated
            GameObject sproutGo = SpriteObject("Sprout", go.transform, new Vector3(0f, -0.05f, 0f), new Vector3(0.8f, 1.2f, 1f), SleepGrey, sprout, 3, false);
            GameObject glow = SpriteObject("Glow", go.transform, new Vector3(0f, 0.1f, 0.1f), new Vector3(1.9f, 1.9f, 1f), new Color(Gold.r, Gold.g, Gold.b, 0.5f), glowSprite, 2, true);

            SetPrivateRef(notifier, "visual", sproutGo.transform);
            SetPrivateRef(notifier, "glow", glow.GetComponent<SpriteRenderer>());

            // One-shot gold sparks on first activation
            GameObject sparksGo = new GameObject("Sparks");
            sparksGo.transform.SetParent(go.transform, false);
            sparksGo.transform.localPosition = new Vector3(0f, 0.6f, 0f);
            ParticleSystem sparks = sparksGo.AddComponent<ParticleSystem>();
            var main = sparks.main;
            main.loop = false;
            main.playOnAwake = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.6f, 0.9f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.8f, 1.6f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.05f, 0.1f);
            main.startColor = new ParticleSystem.MinMaxGradient(new Color(0.85f, 0.77f, 0.47f, 1f), new Color(1f, 0.9f, 0.6f, 0.3f));
            main.gravityModifier = -1f;
            main.maxParticles = 10;
            var emission = sparks.emission;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)10) });
            var shape = sparks.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.3f;
            ParticleSystemRenderer sparksRenderer = sparksGo.GetComponent<ParticleSystemRenderer>();
            sparksRenderer.material = new Material(Shader.Find("Legacy Shaders/Particles/Additive"));
            sparksRenderer.sortingOrder = 10;

            SetPrivateRef(notifier, "sparks", sparks);
        }

        static void BuildFallZone(Transform parent, string name, Vector2 center, Vector2 size)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(center.x, center.y, 0f);
            go.tag = "Hazard";

            BoxCollider2D trigger = go.AddComponent<BoxCollider2D>();
            trigger.isTrigger = true;
            trigger.size = size;

            go.AddComponent<HazardNotifier>();
        }

        static void BuildFireflies(Transform parent, Vector3 position, Vector3 boxSize, float rate, int maxParticles)
        {
            GameObject holder = new GameObject("Fireflies");
            holder.transform.SetParent(parent, false);
            holder.transform.position = position;

            ParticleSystem system = holder.AddComponent<ParticleSystem>();
            var main = system.main;
            main.startLifetime = new ParticleSystem.MinMaxCurve(4f, 7f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.05f, 0.25f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.05f, 0.11f);
            main.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 0.93f, 0.72f, 0.6f), new Color(1f, 0.95f, 0.75f, 0.25f));
            main.maxParticles = maxParticles;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.loop = true;

            var emission = system.emission;
            emission.rateOverTime = rate;

            var shape = system.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = boxSize;

            var velocityOverLifetime = system.velocityOverLifetime;
            velocityOverLifetime.enabled = true;
            velocityOverLifetime.x = new ParticleSystem.MinMaxCurve(-0.1f, 0.1f);
            velocityOverLifetime.y = new ParticleSystem.MinMaxCurve(0.03f, 0.15f);
            velocityOverLifetime.z = new ParticleSystem.MinMaxCurve(0f, 0f); // all three curves must share one mode

            var sizeOverLifetime = system.sizeOverLifetime;
            sizeOverLifetime.enabled = true;
            sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f,
                new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0.15f, 1f), new Keyframe(0.8f, 0.9f), new Keyframe(1f, 0f)));

            ParticleSystemRenderer renderer = holder.GetComponent<ParticleSystemRenderer>();
            renderer.material = new Material(Shader.Find("Legacy Shaders/Particles/Additive"));
            renderer.renderMode = ParticleSystemRenderMode.Billboard;
            renderer.sortingOrder = 10;
        }

        static PhysicsMaterial2D GetOrCreateFrictionlessMaterial()
        {
            PhysicsMaterial2D existing = AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>(PhysicsMatPath);
            if (existing != null) return existing;

            if (!AssetDatabase.IsValidFolder("Assets/UI/PassingLight/World"))
            {
                AssetDatabase.CreateFolder("Assets/UI/PassingLight", "World");
            }
            PhysicsMaterial2D material = new PhysicsMaterial2D("TerrainNoFriction")
            {
                friction = 0f,
                bounciness = 0f,
            };
            AssetDatabase.CreateAsset(material, PhysicsMatPath);
            AssetDatabase.SaveAssets();
            return material;
        }
    }
}
