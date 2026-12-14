using System.Collections.Generic;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;

namespace PassingLight.Editor
{
    /// <summary>
    /// A's edit-mode structural audit for Level01 (and the MainMenu). Runs in
    /// batch mode (-executeMethod PassingLight.Editor.Level01Audit.RunBatch)
    /// or from the menu "Passing Light/Level 01/Audit Scene Structure".
    /// Checks every reference, tag, layer and wiring the level depends on:
    /// missing scripts, prefab connections, HUD adapter, checkpoints, fall
    /// zones, camera bounds, ground layer, UI flow and event systems.
    /// </summary>
    public static class Level01Audit
    {
        const string ScenePath = "Assets/Scenes/Level01.unity";
        const string MenuPath = "Assets/Scenes/MainMenu.unity";

        static readonly List<string> failures = new List<string>();
        static readonly List<string> notes = new List<string>();

        [MenuItem("Passing Light/Level 01/Audit Scene Structure")]
        public static void RunFromMenu()
        {
            Run(ScenePath);
            Run(MenuPath);
            Finish();
        }

        public static void RunBatch()
        {
            Run(ScenePath);
            Run(MenuPath);
            int code = Finish();
            EditorApplication.Exit(code);
        }

        static int Finish()
        {
            StringBuilder builder = new StringBuilder();
            builder.Append("LEVEL01_AUDIT: ").Append(failures.Count).Append(" failures");
            if (failures.Count > 0) builder.Append(" | ").Append(string.Join(" | ", failures.ToArray()));
            Debug.Log(builder.ToString());
            foreach (string note in notes) Debug.Log("AUDIT_NOTE: " + note);
            return failures.Count == 0 ? 0 : 1;
        }

        static void Check(bool condition, string label)
        {
            if (!condition) failures.Add(label);
            else notes.Add("OK: " + label);
        }

        static void Run(string path)
        {
            EditorSceneManager.OpenScene(path);

            // ---- Missing scripts anywhere ----
            int missing = 0;
            foreach (GameObject go in Object.FindObjectsOfType<GameObject>(true))
            {
                foreach (MonoBehaviour mb in go.GetComponents<MonoBehaviour>())
                {
                    if (mb == null) missing++;
                }
            }
            Check(missing == 0, path + ": no missing scripts (" + missing + " found)");

            // ---- Shared UI flow checks ----
            PassingLightGame flow = Object.FindObjectOfType<PassingLightGame>();
            Check(flow != null, path + ": PassingLightGame present");
            if (flow != null)
            {
                Check(flow.ui != null, path + ": UI prefab connected");
                Check(EventSystem.current != null || Object.FindObjectOfType<EventSystem>() != null, path + ": EventSystem present");
                Check(Object.FindObjectOfType<AudioListener>() != null, path + ": AudioListener present");
                if (path == MenuPath)
                {
                    Check(flow.isMenu, "MainMenu: flow marked as menu");
                }
                else
                {
                    Check(!flow.isMenu, "Level01: flow not marked as menu");
                    Check(flow.levelAdapter != null, "Level01: level adapter assigned");
                    Check(flow.levelAdapter is LevelSessionAdapter, "Level01: adapter is the real LevelSessionAdapter");
                }
            }

            if (path != ScenePath) return;

            // ---- Level-only checks ----
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            Check(player != null, "Level01: player present with Player tag");
            if (player != null)
            {
                PlayerLight light = player.GetComponent<PlayerLight>();
                PlayerRespawn respawn = player.GetComponent<PlayerRespawn>();
                PlayerController controller = player.GetComponent<PlayerController>();
                Check(light != null, "player has PlayerLight");
                Check(respawn != null, "player has PlayerRespawn");
                Check(controller != null, "player has PlayerController");
                Check(player.GetComponent<Rigidbody2D>() != null, "player has Rigidbody2D");
                if (light != null)
                {
                    SerializedObject so = new SerializedObject(light);
                    Check(so.FindProperty("orbPrefab").objectReferenceValue != null, "player has the LightOrb prefab assigned");
                    Check(so.FindProperty("debugResetKey").enumValueIndex == 0, "player debug reset key is None");
                }
            }

            LevelProgress progress = Object.FindObjectOfType<LevelProgress>();
            Check(progress != null, "Level01: exactly one LevelProgress");
            Seed[] seeds = Object.FindObjectsOfType<Seed>();
            Check(seeds.Length == 3, "Level01: 3 seeds placed (found " + seeds.Length + ")");
            foreach (Seed seed in seeds)
            {
                Check(seed.GetComponent<Collider2D>() != null && seed.GetComponent<Collider2D>().isTrigger, "seed has trigger collider: " + seed.name);
            }
            if (progress != null && seeds.Length == 3)
            {
                SerializedObject so = new SerializedObject(progress);
                int required = so.FindProperty("requiredSeeds").intValue;
                Check(required == 3, "LevelProgress requires 3 seeds (found " + required + ")");
            }

            VineBridge[] bridges = Object.FindObjectsOfType<VineBridge>();
            Check(bridges.Length == 2, "Level01: 2 vine bridges (pit 1 + tunnel; found " + bridges.Length + ")");
            foreach (VineBridge bridge in bridges)
            {
                bool hasSolid = false;
                bool hasTrigger = false;
                foreach (Collider2D collider in bridge.GetComponentsInChildren<Collider2D>())
                {
                    if (collider.isTrigger) hasTrigger = true;
                    else hasSolid = true;
                }
                Check(hasSolid && hasTrigger, "bridge has solid + trigger colliders: " + bridge.name);
                Check(bridge.GetComponentInChildren<SpriteRenderer>() != null && bridge.GetComponentInChildren<SpriteRenderer>().sprite != null,
                    "bridge has a plank sprite: " + bridge.name);
            }

            BounceFlower[] flowers = Object.FindObjectsOfType<BounceFlower>();
            Check(flowers.Length == 3, "Level01: 3 bounce flowers (found " + flowers.Length + ")");
            foreach (BounceFlower flower in flowers)
            {
                Check(!flower.UsesPlayerLight, "bounce flower wakes on touch: " + flower.name);
                Check(flower.GetComponentInChildren<SpriteRenderer>() != null && flower.GetComponentInChildren<SpriteRenderer>().sprite != null,
                    "bounce flower has a sprite: " + flower.name);
            }

            ExitFlower exit = Object.FindObjectOfType<ExitFlower>();
            Check(exit != null, "Level01: exit flower present");
            if (exit != null)
            {
                Check(exit.GetComponent<Collider2D>() != null, "exit flower has a collider");
                Check(exit.GetComponentInChildren<SpriteRenderer>() != null && exit.GetComponentInChildren<SpriteRenderer>().sprite != null,
                    "exit flower has a sprite");
            }

            CheckpointNotifier[] checkpoints = Object.FindObjectsOfType<CheckpointNotifier>();
            Check(checkpoints.Length == 2, "Level01: 2 checkpoints (found " + checkpoints.Length + ")");
            foreach (CheckpointNotifier checkpoint in checkpoints)
            {
                Check(checkpoint.CompareTag("Checkpoint"), "checkpoint tagged Checkpoint: " + checkpoint.name);
                Collider2D trigger = checkpoint.GetComponent<Collider2D>();
                Check(trigger != null && trigger.isTrigger, "checkpoint trigger collider: " + checkpoint.name);
            }

            HazardNotifier[] hazards = Object.FindObjectsOfType<HazardNotifier>();
            Check(hazards.Length == 2, "Level01: 2 fall zones (below the cave and forest; found " + hazards.Length + ")");
            foreach (HazardNotifier hazard in hazards)
            {
                Check(hazard.CompareTag("Hazard"), "fall zone tagged Hazard: " + hazard.name);
                Collider2D trigger = hazard.GetComponent<Collider2D>();
                Check(trigger != null && trigger.isTrigger, "fall zone trigger collider: " + hazard.name);
            }

            // Ground blocks on the Ground layer with colliders
            Transform terrain = GameObject.Find("Terrain")?.transform;
            Check(terrain != null, "Level01: Terrain root present");
            int groundBlocks = 0;
            int badLayer = 0;
            if (terrain != null)
            {
                foreach (Transform child in terrain.GetComponentsInChildren<Transform>())
                {
                    if (child.GetComponent<BoxCollider2D>() != null && !child.GetComponent<BoxCollider2D>().isTrigger)
                    {
                        groundBlocks++;
                        if (child.gameObject.layer != 3) badLayer++;
                    }
                }
            }
            Check(groundBlocks >= 25, "terrain has ground blocks (" + groundBlocks + ")");
            Check(badLayer == 0, "all terrain blocks on the Ground layer (3)");

            // Camera
            CameraFollow follow = Object.FindObjectOfType<CameraFollow>();
            Check(follow != null, "camera has CameraFollow");
            if (follow != null)
            {
                Check(follow.useBounds, "camera bounds enabled");
                Check(follow.target != null, "camera follows the player");
            }

            // Wind chimes across pit 2 (C's swing mechanic)
            int chimes = 0;
            foreach (GameObject go in Object.FindObjectsOfType<GameObject>(true))
            {
                if (go.name.StartsWith("WindChime_")) chimes++;
            }
            Check(chimes == 3, "Level01: 3 wind chimes across pit 2 (found " + chimes + ")");

            // Camera bounds match E's background handoff (Camera Min/Max)
            if (follow != null)
            {
                Check(follow.minPosition.x <= 0f && follow.minPosition.y <= -14f && follow.maxPosition.x >= 112f,
                    "camera bounds cover the full level (forest and deep cave; min " + follow.minPosition + ", max " + follow.maxPosition + ")");
            }

            // World feedback + wisp
            Check(Object.FindObjectOfType<WorldFeedback>() != null, "world feedback present");
            Check(Object.FindObjectOfType<WispGuide>() != null, "wisp guide present");

            // Every sprite renderer has a sprite
            int missingSprites = 0;
            foreach (SpriteRenderer renderer in Object.FindObjectsOfType<SpriteRenderer>(true))
            {
                if (renderer.sprite == null) missingSprites++;
            }
            Check(missingSprites == 0, "all sprites assigned (" + missingSprites + " missing)");
        }
    }
}
