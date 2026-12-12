using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace TheOneFramework.Editor
{
    /// <summary>
    /// Exports the framework (and the Starter Assets) as a .unitypackage for students.
    /// Your own settings (Assets/Resources) and the project settings are not included.
    /// </summary>
    public static class PackageExporter
    {
        private const string FrameworkFolder = "Assets/TheOneFramework";
        private const string StarterAssetsFolder = "Assets/StarterAssets";
        private const string GameplayFolder = "Assets/TheOneFramework Gameplay";
        private const string OutputFolder = "Builds";

        // Keep this the same as SetupWindow.Version.
        private const string Version = "2.1.1";

        [MenuItem("TheOneFramework/Advanced/Export Unity Package", priority = 300)]
        public static void Export()
        {
            List<string> folders = new List<string> { FrameworkFolder };
            if (AssetDatabase.IsValidFolder(StarterAssetsFolder))
            {
                folders.Add(StarterAssetsFolder);
            }

            WarnAboutOutsideDependencies(folders);

            Directory.CreateDirectory(OutputFolder);
            string path = $"{OutputFolder}/TheOneFramework-{Version}.unitypackage";

            UnityEditor.AssetPackage.Package.Export(new UnityEditor.AssetPackage.ExportPackageParameters(folders.ToArray(), path, null, ExportPackageOptions.Recurse));
            EditorUtility.RevealInFinder(path);
            Debug.Log($"Exported TheOneFramework to {path}");
        }

        /// <summary>
        /// Exports the Gameplay add-on as a second package. It needs the framework package (and its Starter Assets),
        /// so those are not in it.
        /// </summary>
        [MenuItem("TheOneFramework/Advanced/Export Gameplay Package", priority = 301)]
        public static void ExportGameplay()
        {
            if (!AssetDatabase.IsValidFolder(GameplayFolder))
            {
                Debug.LogError("There is no TheOneFramework Gameplay folder in this project.");
                return;
            }

            List<string> folders = new List<string> { GameplayFolder };
            List<string> alsoAllowed = new List<string> { GameplayFolder, FrameworkFolder, StarterAssetsFolder, "Assets/TextMesh Pro" };
            WarnAboutOutsideDependencies(folders, alsoAllowed);

            Directory.CreateDirectory(OutputFolder);
            string path = $"{OutputFolder}/TheOneFramework-Gameplay-{Version}.unitypackage";

            UnityEditor.AssetPackage.Package.Export(new UnityEditor.AssetPackage.ExportPackageParameters(folders.ToArray(), path, null, ExportPackageOptions.Recurse));
            EditorUtility.RevealInFinder(path);
            Debug.Log($"Exported TheOneFramework Gameplay to {path}");
        }

        // Shows a warning for assets that the framework uses, but that are not in the package.
        private static void WarnAboutOutsideDependencies(List<string> folders, List<string> allowed = null)
        {
            allowed = allowed ?? folders;
            string[] assetsInPackage = AssetDatabase.FindAssets("", folders.ToArray())
                .Select(AssetDatabase.GUIDToAssetPath)
                .ToArray();

            IEnumerable<string> outsideDependencies = AssetDatabase.GetDependencies(assetsInPackage, true)
                .Where(path => path.StartsWith("Assets/"))
                .Where(path => !allowed.Any(folder => path.StartsWith(folder + "/")))
                .Distinct();

            foreach (string dependency in outsideDependencies)
            {
                Debug.LogWarning($"The framework uses '{dependency}', but it is not in the package.");
            }
        }
    }
}
