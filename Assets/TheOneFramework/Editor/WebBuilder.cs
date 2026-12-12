using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using Unity.Scripting.LifecycleManagement;

namespace TheOneFramework.Editor
{
    /// <summary>
    /// Builds your game for the web (HTML5), ready to upload to itch.io or to put on a website.
    /// The game starts in the scene that is open; the other scenes of the Scene List come along, so
    /// LoadScene and &lt;&lt;load_scene&gt;&gt; keep working. The examples and demos are left out.
    /// When it is done, the game opens in your browser and a zip is ready to upload.
    /// </summary>
    [NoAutoStaticsCleanup]
    public static class WebBuilder
    {
        private const string OutputFolder = "Builds/Web";

        // Scenes that only come along when you build from them.
        private static readonly string[] ExampleFolders =
        {
            "Assets/TheOneFramework/Examples/",
            "Assets/TheOneFramework Gameplay/Demos/",
            "Assets/StarterAssets/",
        };

        [MenuItem("TheOneFramework/Build for Web", priority = 40)]
        public static void BuildOpenScene()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                return;
            }
            string startScene = EditorSceneManager.GetActiveScene().path;
            if (string.IsNullOrEmpty(startScene))
            {
                EditorUtility.DisplayDialog("Build for Web", "Save your scene first (File > Save).", "OK");
                return;
            }
            Build(ScenesStartingWith(startScene), PlayerSettings.productName);
        }

        /// <summary>Builds these scenes for the web; the first one is where the game starts.</summary>
        public static bool Build(string[] scenes, string gameName)
        {
            if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.WebGL, BuildTarget.WebGL))
            {
                EditorUtility.DisplayDialog("Build for Web",
                    "Web Build Support is not installed for this Unity version.\n\n" +
                    "Open Unity Hub > Installs, click the gear next to this version > Add modules, and add Web Build Support. " +
                    "Then try again.",
                    "OK");
                return false;
            }

            BuildTarget previousTarget = EditorUserBuildSettings.activeBuildTarget;
            BuildTargetGroup previousGroup = BuildPipeline.GetBuildTargetGroup(previousTarget);

            // Gzip with a fallback works on itch.io and on any other web server.
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
            PlayerSettings.WebGL.decompressionFallback = true;
            PlayerSettings.defaultWebScreenWidth = 1280;
            PlayerSettings.defaultWebScreenHeight = 720;

            string safeName = SafeFileName(gameName);
            string folder = OutputFolder + "/" + safeName;
            if (Directory.Exists(folder))
            {
                Directory.Delete(folder, true);
            }

            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = folder,
                target = BuildTarget.WebGL,
                targetGroup = BuildTargetGroup.WebGL,
                options = BuildOptions.AutoRunPlayer // opens the game in your browser
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);

            // Building for the web makes Web the active platform: switch back.
            if (EditorUserBuildSettings.activeBuildTarget != previousTarget)
            {
                EditorUserBuildSettings.SwitchActiveBuildTarget(previousGroup, previousTarget);
            }

            if (report.summary.result != BuildResult.Succeeded)
            {
                Debug.LogError("Build for Web failed: " + report.summary.result + ". See the Console for the errors.");
                return false;
            }

            string zip = OutputFolder + "/" + safeName + " (web).zip";
            if (File.Exists(zip))
            {
                File.Delete(zip);
            }
            ZipFile.CreateFromDirectory(folder, zip);

            Debug.Log("Built for the web in " + folder + ". To share it: upload " + zip +
                      " to itch.io as an HTML game (Kind of project: HTML), or put the folder on a website.");
            EditorUtility.RevealInFinder(zip);
            return true;
        }

        // The open scene first, then the other scenes of the Scene List, without examples and demos.
        private static string[] ScenesStartingWith(string startScene)
        {
            List<string> scenes = new List<string> { startScene };
            foreach (EditorBuildSettingsScene scene in EditorBuildSettings.scenes)
            {
                if (!scene.enabled || scene.path == startScene || IsExample(scene.path))
                {
                    continue;
                }
                scenes.Add(scene.path);
            }
            return scenes.ToArray();
        }

        private static bool IsExample(string path)
        {
            foreach (string folder in ExampleFolders)
            {
                if (path.StartsWith(folder))
                {
                    return true;
                }
            }
            return false;
        }

        private static string SafeFileName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                name = "My Game";
            }
            foreach (char c in Path.GetInvalidFileNameChars())
            {
                name = name.Replace(c, '-');
            }
            return name.Trim();
        }
    }
}
