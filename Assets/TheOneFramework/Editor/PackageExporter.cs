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
        private const string OutputFolder = "Builds";

        // Keep this the same as SetupWindow.Version.
        private const string Version = "2.0.0";

        [MenuItem("TheOneFramework/Advanced/Export Unity Package...", priority = 300)]
        public static void Export()
        {
            List<string> folders = new List<string> { FrameworkFolder };
            if (AssetDatabase.IsValidFolder(StarterAssetsFolder))
            {
                folders.Add(StarterAssetsFolder);
            }

            WarnAboutOutsideDependencies(folders);

            Directory.CreateDirectory(OutputFolder);
            string defaultName = $"TheOneFramework-{Version}.unitypackage";
            string path = EditorUtility.SaveFilePanel("Export TheOneFramework", OutputFolder, defaultName, "unitypackage");
            if (string.IsNullOrEmpty(path))
            {
                return;
            }

            AssetDatabase.ExportPackage(folders.ToArray(), path, ExportPackageOptions.Recurse);
            EditorUtility.RevealInFinder(path);
            Debug.Log($"Exported TheOneFramework to {path}");
        }

        // Shows a warning for assets that the framework uses, but that are not in the package.
        private static void WarnAboutOutsideDependencies(List<string> folders)
        {
            string[] assetsInPackage = AssetDatabase.FindAssets("", folders.ToArray())
                .Select(AssetDatabase.GUIDToAssetPath)
                .ToArray();

            IEnumerable<string> outsideDependencies = AssetDatabase.GetDependencies(assetsInPackage, true)
                .Where(path => path.StartsWith("Assets/"))
                .Where(path => !folders.Any(folder => path.StartsWith(folder + "/")))
                .Distinct();

            foreach (string dependency in outsideDependencies)
            {
                Debug.LogWarning($"The framework uses '{dependency}', but it is not in the package.");
            }
        }
    }
}
