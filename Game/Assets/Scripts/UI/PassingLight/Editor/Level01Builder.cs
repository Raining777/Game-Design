using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;

namespace PassingLight.Editor
{
    /// <summary>
    /// A's Level 1 assembly: builds Assets/Scenes/Sandbox/Level01_LegacyPreview.unity from D's
    /// latest greybox layout (Sandbox_D_WillowTest.unity on main adb69ff,
    /// pit 2 is 31 wide, tunnel + shaft + house at the east end) using B/C's
    /// real prefabs and E's art prefabs, plus A's UI, hints, checkpoint/
    /// fall-zone glue and a provisional storybook visual layer.
    ///
    /// B/C/E files are NOT modified: overrides and added components live on
    /// prefab INSTANCES in this scene only. When E's art prefabs are present
    /// (BG_Level01_Forest, Level01_TerrainArt, Level01_MidTrees) they are
    /// instantiated per E's handoff and the greybox SpriteRenderers are
    /// hidden (colliders stay); otherwise A's procedural art is the fallback.
    ///
    /// Layout notes (D's design):
    ///   - Pit 1 (10..19) and pit 2 (34..65, 31 wide) both have step-backs
    ///     at their west lips; pit 2 is crossed by three wind chimes
    ///     (give light with E; the light comes back by itself).
    ///   - Tunnel mouth at x 84..86, tunnel pit (82..91, floor -10) crossed
    ///     by VineBridge_Tunnel, shaft ledges climb to the house, exit door
    ///     flower on the balcony at x 119.
    ///   - Debug keys are cleared on the player instance.
    ///   - VineBridge Platform is aligned to the root (surface flush with the
    ///     surrounding floors, trigger within E range).
    ///
    /// Batch entry:  Unity.exe -batchmode -quit -projectPath Game
    ///   -executeMethod PassingLight.Editor.Level01Builder.BuildAll
    /// </summary>
    public static class Level01Builder
    {
        const string ScenePath = "Assets/Scenes/Sandbox/Level01_LegacyPreview.unity";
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

        [MenuItem("Passing Light/Level 01/Generate Legacy Layout Preview...")]
        public static void RebuildMenu()
        {
            if (!EditorUtility.DisplayDialog("Generate the old layout in Sandbox?",
                "This replaces Assets/Scenes/Sandbox/Level01_LegacyPreview.unity. Save your changes before continuing.\n" +
                "Team note: D owns Level01 normally; A registers this occupation on Issue #1.",
                "Rebuild", "Cancel")) return;
            Build();
        }

        public static void BuildAll()
        {
            ProceduralSprites.BuildAll();
            PassingLightUITools.GenerateForBatch(); // Rebuilds A's UI prefabs, MainMenu, Sandbox_A
            Build();
            Debug.Log("LEVEL01_GENERATED: legacy preview assembled with A's UI and provisional art.");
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
            follow.minPosition = new Vector2(-9f, -3f);
            follow.maxPosition = new Vector2(112f, 9f);
            follow.smoothTime = 0.18f;

            // ---------------------------------------------------------------
            // Background layers (parallax, no colliders)
            // ---------------------------------------------------------------
            GameObject background = Root("Background");

            // E's forest background (per E's handoff: order -3, parallax auto-finds
            // the camera, Camera Min (-9,-3) / Max (112,9) baked into the prefab).
            // A's procedural backdrop below is the fallback when the art is absent.
            GameObject eBackground = Instantiate("Assets/Art/Backgrounds/Level01/BG_Level01_Forest.prefab", null);
            bool eArtPresent = eBackground != null;

            if (!eArtPresent)
            {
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
            }

            // ---------------------------------------------------------------
            // Terrain (corrected greybox layout, layer 3 = Ground)
            // ---------------------------------------------------------------
            GameObject terrainRoot = Root("Terrain");
            Sprite groundTile = ProceduralSprites.GroundTile();

            TerrainBlock("Ground_Start", terrainRoot.transform, new Vector2(1f, -2.5f), new Vector2(18f, 5f), frictionless, groundTile, Color.white);
            TerrainBlock("Ground_Middle", terrainRoot.transform, new Vector2(26.5f, -2.5f), new Vector2(15f, 5f), frictionless, groundTile, Color.white);
            TerrainBlock("Ground_End", terrainRoot.transform, new Vector2(74.5f, -4f), new Vector2(19f, 8f), frictionless, groundTile, Color.white);
            TerrainBlock("Pit1_StepBack", terrainRoot.transform, new Vector2(10.75f, -2.75f), new Vector2(1.5f, 2.5f), frictionless, groundTile, new Color(0.8f, 0.82f, 0.77f, 1f));
            TerrainBlock("Pit1_Floor", terrainRoot.transform, new Vector2(14.5f, -4.5f), new Vector2(9f, 1f), frictionless, groundTile, new Color(0.72f, 0.75f, 0.69f, 1f));
            TerrainBlock("Pit2_StepBack", terrainRoot.transform, new Vector2(34.75f, -2.75f), new Vector2(1.5f, 2.5f), frictionless, groundTile, new Color(0.8f, 0.82f, 0.77f, 1f));
            TerrainBlock("Pit2_Floor", terrainRoot.transform, new Vector2(49.5f, -4.5f), new Vector2(31f, 1f), frictionless, groundTile, new Color(0.72f, 0.75f, 0.69f, 1f));
            TerrainBlock("Ledge_Seed1", terrainRoot.transform, new Vector2(4f, 0.6f), new Vector2(2f, 1.2f), frictionless, groundTile, new Color(0.85f, 0.86f, 0.82f, 1f));
            TerrainBlock("HighLedge_Seed2", terrainRoot.transform, new Vector2(28.5f, 4.3f), new Vector2(5f, 1f), frictionless, groundTile, new Color(0.8f, 0.83f, 0.78f, 1f));
            TerrainBlock("HighLedge_Seed3", terrainRoot.transform, new Vector2(73.5f, 4.3f), new Vector2(5f, 1f), frictionless, groundTile, new Color(0.8f, 0.83f, 0.78f, 1f));

            // Tunnel + shaft + house (D's prototype geometry, east of the cliff)
            Color tunnelTint = new Color(0.36f, 0.45f, 0.32f, 1f);
            TerrainBlock("TunnelFloor_A", terrainRoot.transform, new Vector2(79f, -7f), new Vector2(6f, 2f), frictionless, groundTile, tunnelTint);
            TerrainBlock("TunnelFill_under_A", terrainRoot.transform, new Vector2(79f, -9.5f), new Vector2(6f, 3f), frictionless, groundTile, tunnelTint);
            TerrainBlock("TunnelCeiling", terrainRoot.transform, new Vector2(82f, -1.5f), new Vector2(8f, 3f), frictionless, groundTile, tunnelTint);
            TerrainBlock("TunnelPit_StepBack", terrainRoot.transform, new Vector2(82.75f, -9f), new Vector2(1.5f, 2f), frictionless, groundTile, new Color(0.8f, 0.82f, 0.77f, 1f));
            TerrainBlock("TunnelPit_Floor", terrainRoot.transform, new Vector2(86.5f, -10.5f), new Vector2(9f, 1f), frictionless, groundTile, new Color(0.72f, 0.75f, 0.69f, 1f));
            TerrainBlock("TunnelFloor_B", terrainRoot.transform, new Vector2(94.5f, -8.5f), new Vector2(7f, 5f), frictionless, groundTile, tunnelTint);
            TerrainBlock("Bedrock", terrainRoot.transform, new Vector2(87f, -11.5f), new Vector2(60f, 1f), frictionless, groundTile, tunnelTint);
            TerrainBlock("Shaft_Ledge1", terrainRoot.transform, new Vector2(94.5f, -3.3f), new Vector2(3f, 0.6f), frictionless, groundTile, new Color(0.8f, 0.83f, 0.78f, 1f));
            TerrainBlock("Shaft_Ledge2", terrainRoot.transform, new Vector2(91.25f, -0.3f), new Vector2(2.5f, 0.6f), frictionless, groundTile, new Color(0.8f, 0.83f, 0.78f, 1f));
            TerrainBlock("Shaft_Ledge3", terrainRoot.transform, new Vector2(94.5f, 2.7f), new Vector2(3f, 0.6f), frictionless, groundTile, new Color(0.8f, 0.83f, 0.78f, 1f));
            TerrainBlock("Cliff", terrainRoot.transform, new Vector2(88f, 4.5f), new Vector2(4f, 15f), frictionless, groundTile, tunnelTint);
            TerrainBlock("House_Ceiling", terrainRoot.transform, new Vector2(95f, 9.5f), new Vector2(18f, 1f), frictionless, groundTile, tunnelTint);
            TerrainBlock("HouseBase", terrainRoot.transform, new Vector2(106f, -2.7f), new Vector2(20f, 16.6f), frictionless, groundTile, tunnelTint);
            TerrainBlock("Balcony_Wall_R", terrainRoot.transform, new Vector2(116.5f, 10.8f), new Vector2(1f, 10.4f), frictionless, groundTile, tunnelTint);

            // Boundary walls: invisible colliders so the dawn vista stays open
            InvisibleWall("Wall_LeftBound", terrainRoot.transform, new Vector2(-8.5f, 2.5f), new Vector2(1f, 15f), frictionless);
            InvisibleWall("Wall_RightBound", terrainRoot.transform, new Vector2(82.5f, 2.5f), new Vector2(1f, 15f), frictionless);

            // Tunnel darkness prototype (D): near-black covers over the tunnel
            SpriteObject("DarkCover_0", terrainRoot.transform, new Vector3(83f, -6f, 0.3f), new Vector3(14f, 12f, 1f), new Color(0.03f, 0.03f, 0.06f, 1f), groundTile, 50, false);
            SpriteObject("DarkCover_1", terrainRoot.transform, new Vector3(94f, -3.25f, 0.3f), new Vector3(8f, 17.5f, 1f), new Color(0.03f, 0.03f, 0.06f, 1f), groundTile, 50, false);

            // Tunnel backdrops (decoration, no colliders)
            SpriteObject("TunnelBackground_0", terrainRoot.transform, new Vector3(83f, -6.5f, 0.5f), new Vector3(14f, 7f, 1f), new Color(0.32f, 0.24f, 0.18f, 1f), groundTile, -10, false);
            SpriteObject("TunnelBackground_1", terrainRoot.transform, new Vector3(93f, -0.2f, 0.5f), new Vector3(6f, 11.6f, 1f), new Color(0.32f, 0.24f, 0.18f, 1f), groundTile, -10, false);
            SpriteObject("TunnelBackground_2", terrainRoot.transform, new Vector3(97f, 7.3f, 0.5f), new Vector3(14f, 3.4f, 1f), new Color(0.55f, 0.42f, 0.3f, 1f), groundTile, -10, false);

            // Stream water in pit 2 (decoration only; the fall zone is beneath)
            GameObject waterB = SpriteObject("Stream Pit 2", terrainRoot.transform, new Vector3(49.5f, -3.55f, -0.3f), new Vector3(31f, 1.1f, 1f), Color.white, ProceduralSprites.WaterTile(), 2, false);
            waterB.AddComponent<WaterSurfaceAnim>();

            // E's terrain art + mid trees (handoff: place at (0,0,0), hide the
            // greybox sprites but keep their colliders)
            GameObject terrainArt = Instantiate("Assets/Art/Terrain/Level01/Level01_TerrainArt.prefab", null);
            GameObject midTrees = Instantiate("Assets/Art/Trees/Level01/Level01_MidTrees.prefab", null);
            if (terrainArt != null)
            {
                terrainArt.transform.position = Vector3.zero;
                foreach (Transform child in terrainRoot.transform)
                {
                    SpriteRenderer greyboxRenderer = child.GetComponent<SpriteRenderer>();
                    if (greyboxRenderer != null && child.GetComponent<BoxCollider2D>() != null)
                    {
                        greyboxRenderer.enabled = false;
                    }
                }
            }
            if (midTrees != null) midTrees.transform.position = Vector3.zero;

            // Soft dark patches on the ground so the terrain reads less flat
            Sprite mottle = ProceduralSprites.SoftCircle();
            float[][] mottleSpots = {
                new[] { -4.5f, -0.7f, 2.4f, 0.9f }, new[] { 2.5f, -1.9f, 3.4f, 1.1f },
                new[] { 7.5f, -0.5f, 2.6f, 0.8f }, new[] { 14.5f, -4.3f, 2.2f, 0.5f },
                new[] { 26.5f, -1.3f, 2.8f, 1.0f }, new[] { 31.5f, -0.4f, 2.4f, 0.7f },
                new[] { 40f, -4.3f, 3.2f, 0.5f }, new[] { 50f, -4.3f, 3.6f, 0.5f },
                new[] { 60f, -4.3f, 3.2f, 0.5f }, new[] { 70f, -0.6f, 2.8f, 0.8f },
                new[] { 76f, -1.4f, 3.0f, 1.0f }, new[] { 80.5f, -0.5f, 2.6f, 0.8f },
            };
            foreach (float[] spot in mottleSpots)
            {
                SpriteObject("Ground Mottle", terrainRoot.transform, new Vector3(spot[0], spot[1], -0.2f), new Vector3(spot[2], spot[3], 1f), new Color(HillDeep.r, HillDeep.g, HillDeep.b, 0.16f), mottle, 1, false);
            }

            // ---------------------------------------------------------------
            // Dressing: grass, boulders, reeds, broken bridge, hint stones
            // ---------------------------------------------------------------
            GameObject dressing = Root("Dressing");

            float[] tuftX = { -6.5f, -1.2f, 7.8f, 13.5f, 19f, 24f, 31.5f, 41.5f, 46.8f, 56f, 63f, 70f, 76.5f, 80.5f, 98f, 104f, 112f };
            Sprite grassTuft = ProceduralSprites.GrassTuft();
            foreach (float x in tuftX)
            {
                SpriteObject("Grass", dressing.transform, new Vector3(x, 0.12f, -0.1f), new Vector3(1.1f, 0.75f, 1f), new Color(1f, 1f, 1f, 0.9f), grassTuft, 1, false);
            }

            // Boulders: 2-3 overlapping soft circles each
            float[][] boulderSpots = { new[] { 9.4f, 0f }, new[] { 22.6f, 0f }, new[] { 33.4f, 0f }, new[] { 60f, 0f }, new[] { 68f, 0f }, new[] { 80f, 0f }, new[] { 100f, 5.6f }, new[] { 110f, 5.6f } };
            Sprite softCircle = ProceduralSprites.SoftCircle();
            foreach (float[] spot in boulderSpots)
            {
                BuildBoulder(dressing.transform, spot[0], softCircle);
            }

            // Reeds at the pit edges (sway via AmbientFloat)
            float[] reedSpots = { 10.3f, 18.9f, 34.3f, 64.7f };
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
            SpriteObject("Hint Stone 2", dressing.transform, new Vector3(31.5f, 0.32f, -0.15f), new Vector3(1.3f, 0.95f, 1f), new Color(1f, 1f, 1f, 0.95f), ProceduralSprites.HintStone2(), 1, false);

            // ---------------------------------------------------------------
            // Gameplay: player, seeds, bridges, flowers, exit, progress
            // ---------------------------------------------------------------
            GameObject gameplay = Root("Gameplay");

            // Player (B's prefab). Scene overrides: firefly visual, light orb, no debug key.
            GameObject player = Instantiate("Assets/Prefabs/Player/Player.prefab", gameplay.transform);
            player.name = "Player";
            player.transform.position = new Vector3(-5f, 0.55f, -1f);

            // B's Player prefab root renderer references a sprite that was
            // never committed (guid 311925a0...). On machines with a stale
            // Library it resolves to a white 1x1 "Square" drawn over the
            // character, so disable it here; the glow dot + firefly are the
            // player visuals in this scene. (B should fix the prefab itself.)
            SpriteRenderer playerRootRenderer = player.GetComponent<SpriteRenderer>();
            if (playerRootRenderer != null && SpriteIsMissing(playerRootRenderer.sprite))
            {
                playerRootRenderer.enabled = false;
            }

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
                    // E's frames are anchored at the feet (pivot y=0.1); the player
                    // collider is 1x1 centred on the root, so feet sit at local
                    // y=-0.5. Scale 0.72 -> character ~1.9 world units tall.
                    GameObject character = SpriteObject("Character (E's firefly, provisional)", player.transform, new Vector3(0f, -0.5f, 0f), new Vector3(0.72f, 0.72f, 1f), Color.white, fireflyIdle, 6, false);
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
            BuildSeed(gameplay.transform, "Seed_3 (high ledge, needs BounceFlower_2)", new Vector3(73f, 5.5f, -0.5f), seedSprite, softCircle);

            // Vine bridges over the pits (12 wide, platform surface flush at y=0)
            BuildVineBridge(gameplay.transform, "VineBridge_1 (over Pit1, 9 wide)", new Vector3(14.5f, -0.2f, -0.6f), 9f);
            BuildVineBridge(gameplay.transform, "VineBridge_Tunnel (9 wide)", new Vector3(94.5f, -6.2f, -0.6f), 9f);

            // Wind chimes across the 31-wide pit 2 (D's design: give light
            // with E; the light comes back by itself). C's prefab; the rope,
            // triangles and bell sprites were never committed, so A wires
            // matching placeholder art per renderer.
            GameObject chime1 = Instantiate("Assets/Prefabs/Interaction/WindChime.prefab", gameplay.transform);
            chime1.name = "WindChime_1 (give light with E, comes back by itself)";
            chime1.transform.position = new Vector3(34.8f, 6.5f, -0.6f);
            WireChimeVisual(chime1);
            GameObject chimeMid = Instantiate("Assets/Prefabs/Interaction/WindChime.prefab", gameplay.transform);
            chimeMid.name = "WindChime_Mid (give light with E, comes back by itself)";
            chimeMid.transform.position = new Vector3(45f, 8.5f, -0.6f);
            WireChimeVisual(chimeMid);
            GameObject chime3 = Instantiate("Assets/Prefabs/Interaction/WindChime.prefab", gameplay.transform);
            chime3.name = "WindChime_3 (give light with E, comes back by itself)";
            chime3.transform.position = new Vector3(54.8f, 9.5f, -0.6f);
            WireChimeVisual(chime3);

            // Bounce flowers (touch-activated, no light needed)
            Sprite flowerSprite = ProceduralSprites.BounceFlowerSprite();
            GameObject flower1 = Instantiate("Assets/Prefabs/Interaction/BounceFlower.prefab", gameplay.transform);
            flower1.name = "BounceFlower_1 (to Seed2 ledge)";
            flower1.transform.position = new Vector3(22f, 0.44f, -0.6f);
            OverrideSprite(flower1, flowerSprite);

            GameObject flower2 = Instantiate("Assets/Prefabs/Interaction/BounceFlower.prefab", gameplay.transform);
            flower2.name = "BounceFlower_2 (to Seed3 ledge)";
            flower2.transform.position = new Vector3(67f, 0.44f, -0.6f);
            OverrideSprite(flower2, flowerSprite);

            // Exit door flower with glow + socket dots
            GameObject exit = Instantiate("Assets/Prefabs/Interaction/ExitFlower.prefab", gameplay.transform);
            exit.name = "ExitFlower (door flower)";
            exit.transform.position = new Vector3(119f, 6.6f, -0.5f);
            OverrideSprite(exit, ProceduralSprites.DoorFlowerSprite());
            BuildDoorDecoration(exit, softCircle);

            // Level progress (C's prefab)
            GameObject progress = Instantiate("Assets/Prefabs/Interaction/LevelProgress.prefab", gameplay.transform);
            progress.transform.position = new Vector3(0f, 8f, 0f);

            // Checkpoints (B's tag + A's notifier + visual)
            Sprite sprout = ProceduralSprites.Sprout();
            BuildCheckpoint(gameplay.transform, "Checkpoint_1", new Vector2(20.5f, 0.6f), "First glade", sprout, softCircle);
            BuildCheckpoint(gameplay.transform, "Checkpoint_2", new Vector2(66.5f, 0.6f), "By the old rock", sprout, softCircle);

            // Fall zone in pit 2 only (pit 1 is the gentle tutorial shelf)
            BuildFallZone(gameplay.transform, "FallZone_Pit2", new Vector2(49.5f, -3.2f), new Vector2(31f, 1.6f));
            BuildFallZone(gameplay.transform, "FallZone_TunnelPit", new Vector2(86.5f, -9.2f), new Vector2(9f, 1.6f));

            // ---------------------------------------------------------------
            // Ambient fireflies + wisp guide + world feedback
            // ---------------------------------------------------------------
            BuildFireflies(gameplay.transform, new Vector3(6f, 3f, -2f), new Vector3(24f, 8f, 1f), 2.5f, 30);
            BuildFireflies(gameplay.transform, new Vector3(30f, 4.5f, -2f), new Vector3(22f, 8f, 1f), 2f, 26);
            BuildFireflies(gameplay.transform, new Vector3(50f, 5f, -2f), new Vector3(22f, 8f, 1f), 2f, 24);
            BuildFireflies(gameplay.transform, new Vector3(16f, -1.6f, -2f), new Vector3(8f, 2f, 1f), 1f, 10);
            BuildFireflies(gameplay.transform, new Vector3(72f, 4f, -2f), new Vector3(16f, 7f, 1f), 2f, 22);
            BuildFireflies(gameplay.transform, new Vector3(102f, 7f, -2f), new Vector3(20f, 8f, 1f), 2f, 22);

            GameObject wisp = SpriteObject("Wisp Guide", gameplay.transform, new Vector3(-5f, 2f, -3f), new Vector3(0.35f, 0.35f, 1f), new Color(1f, 0.9f, 0.6f, 0.8f), softCircle, 11, true);
            WispGuide wispGuide = wisp.AddComponent<WispGuide>();
            wispGuide.player = player.transform;
            wispGuide.waypoints = new[]
            {
                new Vector3(4f, 2.4f, -3f),     // Seed 1
                new Vector3(14.5f, 0.6f, -3f),  // Bridge 1
                new Vector3(28.5f, 5.9f, -3f),  // Seed 2
                new Vector3(34.8f, 7.4f, -3f),  // Wind chime 1
                new Vector3(45f, 9.4f, -3f),    // Wind chime mid
                new Vector3(54.8f, 10.4f, -3f), // Wind chime 3
                new Vector3(67f, 0.9f, -3f),    // Bounce flower 2
                new Vector3(73f, 5.9f, -3f),    // Seed 3
                new Vector3(88f, 1.5f, -3f),    // Tunnel mouth
                new Vector3(94.5f, -5f, -3f),   // Tunnel bridge
                new Vector3(94.5f, 3.2f, -3f),  // Shaft top
                new Vector3(119f, 7.5f, -3f),   // Gate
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
            // Local, not world: children must follow their parent (e.g. the
            // character under the player). Previously world position was set
            // after parenting, pinning the child at a fixed world spot.
            go.transform.localPosition = position;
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

        // Sprites referenced by committed prefabs whose art was never pushed
        // to the repo. With a stale Library these still resolve (drawing the
        // old placeholder/white art); on a clean clone they are null. Either
        // way they must be replaced or disabled in the scene.
        static readonly string[] MissingSpriteGuids =
        {
            "311925a002f4447b3a28927169b83ea6", // shared "Square" (Player root, WindChime rope, ...)
            "75f5f34dc1b5347e0b8351032682f224", // WindChime Triangle
            "a86470a3",                          // WindChime Bell (prefix; full guid unknown)
        };

        static bool SpriteIsMissing(Sprite sprite)
        {
            if (sprite == null) return true;
            if (!AssetDatabase.TryGetGUIDAndLocalFileIdentifier(sprite, out string guid, out long _))
                return false;
            foreach (string bad in MissingSpriteGuids)
                if (guid.StartsWith(bad)) return true;
            return false;
        }

        // Fills every missing-sprite renderer under the instance with a
        // fallback (prefabs can reference several uncommitted sprites, e.g.
        // WindChime's Triangle + Rope).
        static void OverrideMissingSprites(GameObject instance, Sprite fallback)
        {
            foreach (SpriteRenderer renderer in instance.GetComponentsInChildren<SpriteRenderer>(true))
            {
                if (SpriteIsMissing(renderer.sprite)) renderer.sprite = fallback;
            }
        }

        // C's WindChime prefab references rope/triangle/bell sprites that were
        // never committed. A wires matching placeholder art per renderer so the
        // chime reads as a chime instead of stretched blocks. E/C real art
        // replaces these later.
        static void WireChimeVisual(GameObject chime)
        {
            Sprite rope = ProceduralSprites.ChimeRope();
            Sprite triangle = ProceduralSprites.ChimeTriangle();
            Sprite bell = ProceduralSprites.ChimeBell();
            foreach (SpriteRenderer renderer in chime.GetComponentsInChildren<SpriteRenderer>(true))
            {
                if (!SpriteIsMissing(renderer.sprite)) continue;
                string n = renderer.gameObject.name;
                if (n.StartsWith("Triangle")) renderer.sprite = triangle;
                else if (n.StartsWith("Rope")) renderer.sprite = rope;
                else if (n.StartsWith("Bell")) renderer.sprite = bell;
                else renderer.sprite = triangle;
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
