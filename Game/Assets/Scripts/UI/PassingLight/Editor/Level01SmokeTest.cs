using System.Collections;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;

namespace PassingLight.Editor
{
    /// <summary>
    /// A's Level 01 smoke test: enters Play Mode in Level01.unity and walks the
    /// full UI/gameplay flow with real state, asserting each step. Results are
    /// written to the console; teammates can run it from the menu
    /// "Passing Light/Level 01/Run Smoke Test" for testing evidence.
    ///
    /// Batch entry: -executeMethod PassingLight.Editor.Level01SmokeTest.RunBatchSmoke
    /// (the batch invocation exits Unity when finished).
    /// </summary>
    public static class Level01SmokeTest
    {
        const string ScenePath = "Assets/Scenes/Level01.unity";

        [MenuItem("Passing Light/Level 01/Run Smoke Test (Play Mode)")]
        public static void RunFromMenu()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            if (EditorApplication.isPlaying) return;
            EditorSceneManager.OpenScene(ScenePath);
            EditorApplication.isPlaying = true;
            EditorApplication.delayCall += () =>
            {
                SmokeDriver driver = Object.FindObjectOfType<SmokeDriver>();
                if (driver == null)
                {
                    GameObject go = new GameObject("SmokeDriver");
                    go.AddComponent<SmokeDriver>().autoExitPlayMode = true;
                }
            };
        }

        // Batch entry: enters play mode from a delayed call so the editor loop
        // is fully running first (entering play mode during -executeMethod
        // startup can hang). The driver exits the editor when it finishes.
        public static void RunBatchSmoke()
        {
            EditorApplication.delayCall += () =>
            {
                EditorSceneManager.OpenScene(ScenePath);
                EditorApplication.delayCall += () =>
                {
                    EditorApplication.isPlaying = true;
                    EditorApplication.delayCall += () =>
                    {
                        SmokeDriver driver = Object.FindObjectOfType<SmokeDriver>();
                        if (driver == null)
                        {
                            GameObject go = new GameObject("SmokeDriver");
                            SmokeDriver d = go.AddComponent<SmokeDriver>();
                            d.autoExitPlayMode = false;
                            d.ExitEditorWhenDone = true;
                        }
                    };
                };
            };
        }

    }
}
