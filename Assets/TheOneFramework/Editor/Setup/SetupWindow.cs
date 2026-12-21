using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.PackageManager;
using UnityEditor.PackageManager.Requests;
using UnityEditor.SceneManagement;
using UnityEngine;
using Unity.Scripting.LifecycleManagement;

namespace TheOneFramework.Editor
{
    /// <summary>
    /// The window that helps you set up the framework in a new project.
    /// Open it via TheOneFramework > Setup.
    ///
    /// This script is in its own assembly, so it also works when the framework can't compile yet
    /// (for example because Yarn Spinner isn't installed).
    /// </summary>
    [InitializeOnLoad]
    [NoAutoStaticsCleanup]
    public class SetupWindow : EditorWindow
    {
        public const string Version = "2.1.4";

        private const string TemplateScenePath = "Assets/TheOneFramework/Templates/StoryScene.unity";
        private const string ScenesFolder = "Assets/Scenes";
        private const string DialogueFolder = "Assets/Dialogue";
        private const string StoryProjectPath = DialogueFolder + "/MyStory.yarnproject";
        private const string StoryScriptPath = DialogueFolder + "/MyStory.yarn";
        // The manual comes with the package; the online version is used when the PDF is missing.
        private const string ManualPath = "Assets/TheOneFramework/Documentation/TheOneFramework Manual.pdf";
        private const string ManualUrl = "https://github.com/acdh2/TheOneFramework/blob/main/Doc/Manual.md";
        private const string TmpSettingsPath = "Assets/TextMesh Pro/Resources/TMP Settings.asset";
        private const string ShownForProjectKey = "TheOneFramework.SetupShown";

        // The packages the framework needs: package name -> what to install.
        private static readonly Dictionary<string, string> RequiredPackages = new Dictionary<string, string>
        {
            { "dev.yarnspinner.unity", "https://github.com/YarnSpinnerTool/YarnSpinner-Unity.git#v3.3.2" },
            { "com.unity.cinemachine", "com.unity.cinemachine" },
            { "com.unity.ai.navigation", "com.unity.ai.navigation" },
            { "com.unity.inputsystem", "com.unity.inputsystem" },
            { "com.unity.render-pipelines.universal", "com.unity.render-pipelines.universal" },
        };

        // Packages that must be at least this version: older versions don't fit the framework's code.
        private static readonly Dictionary<string, string> MinimumVersions = new Dictionary<string, string>
        {
            { "dev.yarnspinner.unity", "3.3.2" },
        };

        private static ListRequest listRequest;
        private static AddAndRemoveRequest installRequest;
        private static List<string> missingPackages = new List<string>();
        private static List<string> outdatedPackages = new List<string>();
        private static bool? gitInstalled;
        private static bool packagesChecked = false;

        private string newSceneName = "MyScene";
        private Vector2 scrollPosition;

        static SetupWindow()
        {
            EditorApplication.delayCall += CheckPackages;
        }

        [MenuItem("TheOneFramework/Setup", priority = 0)]
        public static void Open()
        {
            SetupWindow window = GetWindow<SetupWindow>(true, "TheOneFramework Setup");
            window.minSize = new Vector2(420, 400);
            CheckPackages();
        }

        // ---------- Checks ----------

        private static void CheckPackages()
        {
            if (listRequest != null)
            {
                return;
            }
            listRequest = Client.List(true);
            EditorApplication.update += WaitForPackageList;
        }

        private static void WaitForPackageList()
        {
            if (!listRequest.IsCompleted)
            {
                return;
            }
            EditorApplication.update -= WaitForPackageList;

            if (listRequest.Status == StatusCode.Success)
            {
                List<string> installed = listRequest.Result.Select(package => package.name).ToList();
                missingPackages = RequiredPackages.Keys.Where(name => !installed.Contains(name)).ToList();

                // An older version counts as missing: installing it again gives the right version.
                outdatedPackages.Clear();
                foreach (UnityEditor.PackageManager.PackageInfo package in listRequest.Result)
                {
                    if (MinimumVersions.TryGetValue(package.name, out string minimum) && IsOlder(package.version, minimum))
                    {
                        outdatedPackages.Add(package.displayName + " " + package.version + " (needs " + minimum + ")");
                        missingPackages.Add(package.name);
                    }
                }
                packagesChecked = true;

                // Open the window by itself the first time something is missing in this project.
                bool alreadyShown = SessionState.GetBool(ShownForProjectKey, false);
                if (!IsEverythingReady() && !alreadyShown)
                {
                    SessionState.SetBool(ShownForProjectKey, true);
                    Open();
                }
            }
            listRequest = null;

            foreach (SetupWindow window in Resources.FindObjectsOfTypeAll<SetupWindow>())
            {
                window.Repaint();
            }
        }

        private static bool IsTextMeshProReady()
        {
            return File.Exists(TmpSettingsPath) || AssetDatabase.FindAssets("t:TMP_Settings").Length > 0;
        }

        private static bool IsStarterAssetsReady()
        {
            return TypeExists("StarterAssets.StarterAssetsInputs");
        }

        private static bool IsFrameworkCompiled()
        {
            return TypeExists("TheOneFramework.FrameworkManager");
        }

        private static bool IsEverythingReady()
        {
            return packagesChecked && missingPackages.Count == 0 && IsTextMeshProReady();
        }

        // Is version (such as "3.1.0" or "3.3.2-beta") older than minimum?
        private static bool IsOlder(string version, string minimum)
        {
            if (!System.Version.TryParse(version.Split('-', '+')[0], out System.Version current) || !System.Version.TryParse(minimum, out System.Version needed))
            {
                return false;
            }
            return current < needed;
        }

        // Unity downloads Yarn Spinner with git, so check once whether git can be started.
        private static bool IsGitInstalled()
        {
            if (gitInstalled.HasValue)
            {
                return gitInstalled.Value;
            }
            try
            {
                var start = new System.Diagnostics.ProcessStartInfo("git", "--version")
                {
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                };
                using (var process = System.Diagnostics.Process.Start(start))
                {
                    process.WaitForExit(5000);
                    gitInstalled = process.HasExited && process.ExitCode == 0;
                }
            }
            catch (Exception)
            {
                gitInstalled = false;
            }
            return gitInstalled.Value;
        }

        private static bool TypeExists(string fullTypeName)
        {
            // This window runs before the packages are installed, so it cannot reference their types directly.
#pragma warning disable UAC0005
            return AppDomain.CurrentDomain.GetAssemblies().Any(assembly => assembly.GetType(fullTypeName, false) != null);
#pragma warning restore UAC0005
        }

        // ---------- Window ----------

        private void OnGUI()
        {
            scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition);

            GUILayout.Label("TheOneFramework " + Version, EditorStyles.largeLabel);
            EditorGUILayout.HelpBox("A framework for making story games with Yarn Spinner. Go through the steps below from top to bottom.", MessageType.None);
            EditorGUILayout.Space();

            DrawPackagesStep();
            DrawTextMeshProStep();
            DrawStarterAssetsStep();
            DrawNewSceneStep();
            DrawHelpStep();

            EditorGUILayout.EndScrollView();
        }

        // A finished step: a green check mark and the text.
        private static void DrawDone(string text)
        {
            GUIStyle style = new GUIStyle(EditorStyles.wordWrappedLabel);
            style.normal.textColor = new Color(0.4f, 0.85f, 0.45f);
            EditorGUILayout.LabelField("\u2714  " + text, style);
        }

        private void DrawPackagesStep()
        {
            GUILayout.Label("1. Packages", EditorStyles.boldLabel);

            if (!packagesChecked)
            {
                EditorGUILayout.HelpBox("Checking packages...", MessageType.Info);
            }
            else if (missingPackages.Count == 0)
            {
                DrawDone("All required packages are installed.");
            }
            else
            {
                string text = outdatedPackages.Count > 0
                    ? "Too old: " + string.Join(", ", outdatedPackages) + ". Click the button to update."
                    : "Missing: " + string.Join(", ", missingPackages);
                EditorGUILayout.HelpBox(text + "\nYarn Spinner is downloaded with git, so git must be installed on your computer.", MessageType.Warning);

                if (missingPackages.Contains("dev.yarnspinner.unity") && !IsGitInstalled())
                {
                    EditorGUILayout.HelpBox("Git is not installed (or Unity can't find it yet). Install git, then restart your computer and open this project again.", MessageType.Error);
                    if (GUILayout.Button("Download git"))
                    {
                        Application.OpenURL("https://git-scm.com/downloads");
                    }
                }

                bool isInstalling = installRequest != null && !installRequest.IsCompleted;
                using (new EditorGUI.DisabledScope(isInstalling))
                {
                    string label = outdatedPackages.Count > 0 ? "Install and update packages" : "Install missing packages";
                    if (GUILayout.Button(isInstalling ? "Installing..." : label))
                    {
                        InstallMissingPackages();
                    }
                }
            }
            EditorGUILayout.Space();
        }

        private void DrawTextMeshProStep()
        {
            GUILayout.Label("2. TextMeshPro", EditorStyles.boldLabel);
            if (IsTextMeshProReady())
            {
                DrawDone("TextMeshPro is ready.");
            }
            else
            {
                EditorGUILayout.HelpBox("The texts in the framework need the TextMeshPro Essential Resources.", MessageType.Warning);
                if (GUILayout.Button("Import TMP Essential Resources"))
                {
                    EditorApplication.ExecuteMenuItem("Window/TextMeshPro/Import TMP Essential Resources");
                }
            }
            EditorGUILayout.Space();
        }

        private void DrawStarterAssetsStep()
        {
            GUILayout.Label("3. Player", EditorStyles.boldLabel);
            if (IsStarterAssetsReady())
            {
                DrawDone("The Starter Assets are installed. The template scene uses their ThirdPersonController.");
            }
            else
            {
                EditorGUILayout.HelpBox("The Starter Assets are not in this project. You can use your own player: give it the tag 'Player' and a CharacterController.", MessageType.Info);
            }
            EditorGUILayout.Space();
        }

        private void DrawNewSceneStep()
        {
            GUILayout.Label("4. Make your own scene", EditorStyles.boldLabel);

            bool canCreate = File.Exists(TemplateScenePath) && IsFrameworkCompiled();
            if (!canCreate)
            {
                EditorGUILayout.HelpBox("Finish the steps above first.", MessageType.None);
            }

            using (new EditorGUI.DisabledScope(!canCreate))
            {
                newSceneName = EditorGUILayout.TextField("Scene name", newSceneName);
                if (GUILayout.Button("Create scene"))
                {
                    CreateScene(newSceneName);
                }
            }
            EditorGUILayout.Space();
        }

        private static void OpenManual()
        {
            if (System.IO.File.Exists(ManualPath))
            {
                EditorUtility.OpenWithDefaultApp(ManualPath);
            }
            else
            {
                Application.OpenURL(ManualUrl);
            }
        }

        private void DrawHelpStep()
        {
            GUILayout.Label("Help", EditorStyles.boldLabel);
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Open the manual"))
                {
                    OpenManual();
                }
                if (GUILayout.Button("Open the demo scene"))
                {
                    OpenDemoScene();
                }
            }
        }

        // ---------- Actions ----------

        private static void InstallMissingPackages()
        {
            string[] toInstall = missingPackages.Select(name => RequiredPackages[name]).ToArray();
            installRequest = Client.AddAndRemove(toInstall, null);
            EditorApplication.update += WaitForInstall;
        }

        private static void WaitForInstall()
        {
            if (!installRequest.IsCompleted)
            {
                return;
            }
            EditorApplication.update -= WaitForInstall;

            if (installRequest.Status == StatusCode.Failure)
            {
                Debug.LogError("Installing packages failed: " + installRequest.Error.message);
            }
            CheckPackages();
        }

        private static void CreateScene(string sceneName)
        {
            if (string.IsNullOrWhiteSpace(sceneName))
            {
                EditorUtility.DisplayDialog("TheOneFramework", "Please type a name for the scene.", "OK");
                return;
            }

            Directory.CreateDirectory(ScenesFolder);
            string path = AssetDatabase.GenerateUniqueAssetPath($"{ScenesFolder}/{sceneName.Trim()}.unity");

            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                return;
            }

            AssetDatabase.CopyAsset(TemplateScenePath, path);
            UnityEngine.SceneManagement.Scene scene = EditorSceneManager.OpenScene(path);

            // Use the student's own Yarn project, not the example one inside the framework folder.
            UnityEngine.Object storyProject = GetOrCreateStoryProject();
            if (storyProject != null && SetYarnProject(storyProject))
            {
                EditorSceneManager.SaveScene(scene);
            }

            Selection.activeObject = AssetDatabase.LoadAssetAtPath<SceneAsset>(path);
            EditorGUIUtility.PingObject(Selection.activeObject);
        }

        // Makes Assets/Dialogue/MyStory.yarnproject with a first script, if it doesn't exist yet.
        private static UnityEngine.Object GetOrCreateStoryProject()
        {
            if (!File.Exists(StoryProjectPath))
            {
                Directory.CreateDirectory(DialogueFolder);
                File.WriteAllText(StoryProjectPath,
                    "{\n  \"projectFileVersion\": 2,\n  \"sourceFiles\": [\"*.yarn\"],\n  \"excludeFiles\": [],\n" +
                    "  \"localisation\": {},\n  \"baseLanguage\": \"en\",\n  \"compilerOptions\": {}\n}\n");
                File.WriteAllText(StoryScriptPath,
                    "title: Start\n---\nWelcome to my story!\n" +
                    "// Write your story in Assets/Dialogue/MyStory.yarn\n===\n");
                AssetDatabase.ImportAsset(StoryScriptPath, ImportAssetOptions.ForceSynchronousImport);
                AssetDatabase.ImportAsset(StoryProjectPath, ImportAssetOptions.ForceSynchronousImport);
            }
            return AssetDatabase.LoadMainAssetAtPath(StoryProjectPath);
        }

        // Puts the Yarn project on every Dialogue Runner in the open scene.
        private static bool SetYarnProject(UnityEngine.Object yarnProject)
        {
            Type runnerType = Type.GetType("Yarn.Unity.DialogueRunner, YarnSpinner.Unity");
            if (runnerType == null)
            {
                return false;
            }

            bool changed = false;
            foreach (UnityEngine.Object runner in UnityEngine.Object.FindObjectsByType(runnerType, FindObjectsInactive.Include))
            {
                SerializedObject serializedRunner = new SerializedObject(runner);
                serializedRunner.FindProperty("yarnProject").objectReferenceValue = yarnProject;
                serializedRunner.ApplyModifiedProperties();
                changed = true;
            }
            return changed;
        }

        private static void OpenDemoScene()
        {
            string[] guids = AssetDatabase.FindAssets("Demonstration t:Scene", new[] { "Assets/TheOneFramework" });
            if (guids.Length > 0 && EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                EditorSceneManager.OpenScene(AssetDatabase.GUIDToAssetPath(guids[0]));
            }
        }
    }
}
