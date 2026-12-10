using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PassingLight.Editor
{
    public static class PassingLightUITools
    {
        public const string MenuPath = "Assets/Scenes/MainMenu.unity";
        public const string ReviewPath = "Assets/Scenes/Sandbox/Sandbox_A.unity";
        public const string UIPath = "Assets/Prefabs/UI/PassingLight/PassingLightUI.prefab";
        public const string LevelUIPath = "Assets/Prefabs/UI/PassingLight/PassingLightLevelUI.prefab";

        [MenuItem("Passing Light/UI/Open A UI Review")]
        public static void OpenReview()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            EditorSceneManager.OpenScene(ReviewPath);
            UIReviewWindow.Open();
        }

        [MenuItem("Passing Light/UI/Rebuild A UI Assets...")]
        public static void Rebuild()
        {
            if (!EditorUtility.DisplayDialog("Rebuild A UI assets?",
                "This replaces MainMenu, Sandbox_A and the two A UI prefabs. Save your changes before continuing.",
                "Rebuild", "Cancel")) return;
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            GenerateForBatch();
        }

        // Does not edit any Level scene, gameplay system, dependency or setting.
        public static void GenerateForBatch()
        {
            AssetDatabase.Refresh();

            // Delete existing prefabs first: SaveAsPrefabAsset over an existing
            // path can preserve stale serialized component GUIDs from another
            // machine's build (they then show as missing scripts). A fresh
            // write bakes this machine's GUIDs. The scenes are regenerated in
            // the same run, so the new prefab GUIDs stay consistent.
            if (AssetDatabase.LoadAssetAtPath<GameObject>(UIPath) != null)
            {
                AssetDatabase.DeleteAsset(UIPath);
                AssetDatabase.Refresh();
            }
            if (AssetDatabase.LoadAssetAtPath<GameObject>(LevelUIPath) != null)
            {
                AssetDatabase.DeleteAsset(LevelUIPath);
                AssetDatabase.Refresh();
            }

            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var uiObject = new GameObject("Passing Light UI");
            uiObject.AddComponent<PassingLightUI>().Build();
            PrefabUtility.SaveAsPrefabAsset(uiObject, UIPath);
            AssetDatabase.ImportAsset(UIPath); // make the fresh write visible to the rest of the batch run
            UnityEngine.Object.DestroyImmediate(uiObject);

            var root = new GameObject("A Level UI and Flow");
            var levelUI = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(UIPath));
            levelUI.transform.SetParent(root.transform, false);
            var flow = root.AddComponent<PassingLightGame>();
            flow.ui = levelUI.GetComponent<PassingLightUI>();
            flow.isMenu = false;
            flow.playScene = "Level01";
            flow.nextScene = "Level02";
            PrefabUtility.SaveAsPrefabAsset(root, LevelUIPath);
            AssetDatabase.ImportAsset(LevelUIPath);
            UnityEngine.Object.DestroyImmediate(root);

            MakeScene(MenuPath, false);
            MakeScene(ReviewPath, true);
            AssetDatabase.SaveAssets();
            EditorSceneManager.OpenScene(ReviewPath);
            Debug.Log("A_UI_GENERATED: MainMenu, Sandbox_A and two UI prefabs only.");
        }

        static void MakeScene(string scenePath, bool review)
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            cameraObject.transform.position = new Vector3(0, 0, -10);
            var camera = cameraObject.AddComponent<Camera>();
            camera.orthographic = true;
            camera.backgroundColor = new Color32(183, 207, 201, 255);
            camera.clearFlags = CameraClearFlags.SolidColor;
            cameraObject.AddComponent<AudioListener>();
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            var uiObject = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(UIPath));
            var flow = new GameObject("A Game Flow").AddComponent<PassingLightGame>();
            flow.ui = uiObject.GetComponent<PassingLightUI>();
            flow.isMenu = true;
            flow.playScene = "Level01";
            flow.nextScene = "Level02";
            flow.previewInPlace = review;
            if (review) flow.levelAdapter = new GameObject("UI Review Sample State - no gameplay").AddComponent<UIReviewSession>();
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), scenePath);
        }
    }

    public sealed class UIReviewWindow : EditorWindow
    {
        [MenuItem("Passing Light/UI/Review Controls")]
        public static void Open() => GetWindow<UIReviewWindow>("A UI Review");

        void OnGUI()
        {
            EditorGUILayout.HelpBox("UI preview only. Open Sandbox_A and press Play. These controls publish sample HUD state; they do not implement collection, plants or a player.", MessageType.Info);
            var session = Application.isPlaying ? UnityEngine.Object.FindObjectOfType<UIReviewSession>() : null;
            using (new EditorGUI.DisabledScope(!session))
            {
                EditorGUILayout.LabelField("Sample seeds");
                EditorGUILayout.BeginHorizontal();
                for (int i = 0; i <= 3; i++)
                {
                    int count = i;
                    if (GUILayout.Button(count.ToString())) session.SetSeeds(count);
                }
                EditorGUILayout.EndHorizontal();
                if (GUILayout.Button("Light with player")) session.SetLight(false);
                if (GUILayout.Button("Light with plant")) session.SetLight(true);
                if (GUILayout.Button("Show interaction prompt")) session.SetPrompt(true);
                if (GUILayout.Button("Hide interaction prompt")) session.SetPrompt(false);
                if (GUILayout.Button("Show checkpoint notice")) session.ShowNotice();
                if (GUILayout.Button("Simulate recovery request")) session.RequestRecovery();
                if (GUILayout.Button("Simulate exit reached")) session.RequestComplete();
            }
        }
    }
}
