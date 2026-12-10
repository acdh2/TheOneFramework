using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace TheOneFramework.Editor
{
    /// <summary>
    /// Keeps the Scene List (File > Build Profiles) up to date automatically:
    /// new scenes are added and deleted scenes are removed.
    /// That way LoadScene and &lt;&lt;load_scene&gt;&gt; always work.
    /// </summary>
    public class SceneListUpdater : AssetPostprocessor
    {
        // Scenes that are never part of the game: the template for new scenes and the Starter Assets samples.
        private static readonly string[] IgnoredFolders =
        {
            "Assets/TheOneFramework/Templates/",
            "Assets/StarterAssets/",
        };

        private static void OnPostprocessAllAssets(string[] imported, string[] deleted, string[] moved, string[] movedFrom)
        {
            bool scenesChanged = imported.Concat(deleted).Concat(moved).Any(IsScene);
            if (scenesChanged)
            {
                EditorApplication.delayCall += UpdateSceneList;
            }
        }

        private static bool IsScene(string path)
        {
            return path.EndsWith(".unity");
        }

        private static bool IsIgnored(string path)
        {
            return IgnoredFolders.Any(folder => path.StartsWith(folder));
        }

        [MenuItem("TheOneFramework/Advanced/Update Scene List", priority = 202)]
        public static void UpdateSceneList()
        {
            List<EditorBuildSettingsScene> sceneList = EditorBuildSettings.scenes.ToList();
            bool changed = false;

            // Remove scenes that no longer exist, or that are never part of the game.
            int removed = sceneList.RemoveAll(scene => AssetDatabase.LoadAssetAtPath<SceneAsset>(scene.path) == null || IsIgnored(scene.path));
            changed |= removed > 0;

            // Add new scenes at the end of the list.
            foreach (string guid in AssetDatabase.FindAssets("t:Scene", new[] { "Assets" }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                bool isInList = sceneList.Any(scene => scene.path == path);

                if (!IsIgnored(path) && !isInList)
                {
                    sceneList.Add(new EditorBuildSettingsScene(path, true));
                    Debug.Log($"Added '{path}' to the Scene List, so it can be loaded with LoadScene.");
                    changed = true;
                }
            }

            if (changed)
            {
                EditorBuildSettings.scenes = sceneList.ToArray();
            }
        }
    }
}
