using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace TheOneFramework.Editor
{
    /// <summary>
    /// Creates the settings file when it doesn't exist yet,
    /// and keeps its list of InventoryItems up to date.
    /// </summary>
    public class FrameworkSettingsEditor : AssetPostprocessor
    {
        public const string SettingsFolder = "Assets/Resources";
        public const string SettingsPath = SettingsFolder + "/" + FrameworkSettings.ResourceName + ".asset";

        [MenuItem("TheOneFramework/Settings", priority = 1)]
        public static void SelectSettings()
        {
            Selection.activeObject = GetOrCreateSettings();
            EditorGUIUtility.PingObject(Selection.activeObject);
        }

        public static FrameworkSettings GetOrCreateSettings()
        {
            FrameworkSettings settings = AssetDatabase.LoadAssetAtPath<FrameworkSettings>(SettingsPath);
            if (settings == null)
            {
                Directory.CreateDirectory(SettingsFolder);
                settings = ScriptableObject.CreateInstance<FrameworkSettings>();
                AssetDatabase.CreateAsset(settings, SettingsPath);
                RefreshInventoryItems(settings);
                AssetDatabase.SaveAssets();
            }
            return settings;
        }

        // Called by Unity after assets were imported, deleted or moved.
        private static void OnPostprocessAllAssets(string[] imported, string[] deleted, string[] moved, string[] movedFrom)
        {
            bool assetsChanged = imported.Concat(deleted).Concat(moved).Any(path => path.EndsWith(".asset"));
            if (!assetsChanged)
            {
                return;
            }

            // Wait until Unity is done importing before we look at the assets.
            EditorApplication.delayCall += () =>
            {
                FrameworkSettings settings = GetOrCreateSettings();
                RefreshInventoryItems(settings);
            };
        }

        private static void RefreshInventoryItems(FrameworkSettings settings)
        {
            List<InventoryItem> foundItems = AssetDatabase.FindAssets("t:" + nameof(InventoryItem))
                .Select(AssetDatabase.GUIDToAssetPath)
                .Select(AssetDatabase.LoadAssetAtPath<InventoryItem>)
                .Where(item => item != null)
                .OrderBy(item => item.name)
                .ToList();

            if (foundItems.SequenceEqual(settings.inventoryItems))
            {
                return;
            }

            settings.inventoryItems = foundItems;
            EditorUtility.SetDirty(settings);
            AssetDatabase.SaveAssetIfDirty(settings);

            WarnAboutDuplicateNames(foundItems);
        }

        private static void WarnAboutDuplicateNames(List<InventoryItem> items)
        {
            IEnumerable<string> duplicateNames = items
                .GroupBy(item => item.name)
                .Where(group => group.Count() > 1)
                .Select(group => group.Key);

            foreach (string duplicateName in duplicateNames)
            {
                Debug.LogWarning($"There is more than one InventoryItem called '{duplicateName}'. Give each item a unique name, otherwise Yarn can't tell them apart.");
            }
        }
    }
}
