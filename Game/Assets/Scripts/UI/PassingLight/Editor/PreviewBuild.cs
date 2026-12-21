using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace PassingLight.Editor
{
    /// <summary>
    /// A's one-click preview build: packages MainMenu and all three chapters into a
    /// Windows standalone player under Game/Builds/JourneyPreview so anyone
    /// (teammates, playtesters) can run the game outside the Editor.
    /// Batch entry: -executeMethod PassingLight.Editor.PreviewBuild.RunBatch
    /// </summary>
    public static class PreviewBuild
    {
        const string OutFolder = "Builds/JourneyPreview";

        [MenuItem("Passing Light/Build/Full Journey (Windows)")]
        public static void RunFromMenu()
        {
            Build();
        }

        public static void RunBatch()
        {
            BuildResult result = Build();
            if (result != BuildResult.Succeeded)
            {
                EditorApplication.Exit(1);
            }
        }

        // Debug helper: builds Level01 as the only scene so the game boots
        // straight into the level (title auto-advances) - used to inspect
        // what a fresh player sees without navigating the menu.
        public static void RunDirectLevelBatch()
        {
            var options = new BuildPlayerOptions
            {
                scenes = new[] { "Assets/Scenes/Level01.unity" },
                locationPathName = "Builds/Level01Direct/Passing Light.exe",
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None,
            };
            BuildReport report = BuildPipeline.BuildPlayer(options);
            Debug.Log("PREVIEWBUILD: direct-level result=" + report.summary.result);
            if (report.summary.result != BuildResult.Succeeded) EditorApplication.Exit(1);
        }

        static BuildResult Build()
        {
            string[] scenes =
            {
                "Assets/Scenes/MainMenu.unity",
                "Assets/Scenes/Level01.unity",
                "Assets/Scenes/Level02.unity",
                "Assets/Scenes/Level03.unity",
            };

            var options = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = OutFolder + "/Passing Light.exe",
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None,
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            Debug.Log("PREVIEWBUILD: result=" + report.summary.result +
                      " size=" + (report.summary.totalSize / (1024 * 1024)) + " MB" +
                      " output=" + report.summary.outputPath);
            if (report.summary.result == BuildResult.Succeeded)
            {
                var credits = Path.GetFullPath(Path.Combine(Application.dataPath, "../../docs"));
                foreach (var file in new[] { "Scene-Replacements.md", "Chapter-Art-Credits.md", "Story-Art-Credits.md" })
                    File.Copy(Path.Combine(credits, file), Path.Combine(OutFolder, file), true);
                Debug.Log("PREVIEWBUILD_DONE");
            }
            return report.summary.result;
        }
    }
}
