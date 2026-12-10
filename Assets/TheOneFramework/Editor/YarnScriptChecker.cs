using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

namespace TheOneFramework.Editor
{
    /// <summary>
    /// Checks Yarn scripts for commands written for the old version of the framework,
    /// like &lt;&lt;give_item "Player" "key"&gt;&gt;, and shows a warning with the new way to write them.
    /// </summary>
    public class YarnScriptChecker : AssetPostprocessor
    {
        // Commands and functions that no longer take "Player" as their first value.
        private static readonly Regex OldPlayerArgument = new Regex(
            "\\b(give_item|take_item|has_item|show_path|disable_controls|enable_controls|respawn|set_spawn|teleport)" +
            "(\\s*\\(\\s*|\\s+)\"Player\"\\s*,?\\s*");

        private static void OnPostprocessAllAssets(string[] imported, string[] deleted, string[] moved, string[] movedFrom)
        {
            foreach (string path in imported)
            {
                if (path.EndsWith(".yarn"))
                {
                    CheckScript(path);
                }
            }
        }

        [MenuItem("TheOneFramework/Advanced/Check All Yarn Scripts", priority = 201)]
        public static void CheckAllScripts()
        {
            foreach (string path in Directory.GetFiles("Assets", "*.yarn", SearchOption.AllDirectories))
            {
                CheckScript(path.Replace('\\', '/'));
            }
        }

        private static void CheckScript(string path)
        {
            string[] lines = File.ReadAllLines(path);
            for (int i = 0; i < lines.Length; i++)
            {
                Match match = OldPlayerArgument.Match(lines[i]);
                if (!match.Success)
                {
                    continue;
                }

                string newLine = OldPlayerArgument.Replace(lines[i].Trim(), "$1$2");
                newLine = newLine.Replace(" >>", ">>");
                Object script = AssetDatabase.LoadMainAssetAtPath(path);

                Debug.LogWarning(
                    $"{Path.GetFileName(path)} line {i + 1}: \"Player\" is no longer needed here, the framework finds the player itself.\n" +
                    $"Old: {lines[i].Trim()}\n" +
                    $"New: {newLine}",
                    script);
            }
        }
    }
}
