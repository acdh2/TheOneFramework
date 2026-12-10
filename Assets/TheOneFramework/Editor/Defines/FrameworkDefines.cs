using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;

namespace TheOneFramework.Editor
{
    /// <summary>
    /// Turns optional parts of the framework on or off, depending on what is installed:
    /// - FMOD_INSTALLED                 when FMOD for Unity is in the project;
    /// - THEONEFRAMEWORK_STARTERASSETS  when Unity's Starter Assets are in the project.
    ///
    /// This script is in its own assembly, so it still works when the rest of the project
    /// has compile errors (for example right after FMOD was removed).
    /// </summary>
    [InitializeOnLoad]
    public static class FrameworkDefines
    {
        private const string FmodDefine = "FMOD_INSTALLED";
        private const string StarterAssetsDefine = "THEONEFRAMEWORK_STARTERASSETS";

        static FrameworkDefines()
        {
            // Wait until Unity has finished loading, then check.
            EditorApplication.delayCall += UpdateDefines;
        }

        [MenuItem("TheOneFramework/Advanced/Refresh Optional Features", priority = 200)]
        public static void UpdateDefines()
        {
            bool hasFmod = TypeExists("FMODUnity.RuntimeManager");
            bool hasStarterAssets = TypeExists("StarterAssets.StarterAssetsInputs");

            // The platform you build for now, plus the usual ones (desktop and web, for itch.io).
            List<NamedBuildTarget> targets = new List<NamedBuildTarget>
            {
                NamedBuildTarget.FromBuildTargetGroup(EditorUserBuildSettings.selectedBuildTargetGroup),
                NamedBuildTarget.Standalone,
                NamedBuildTarget.WebGL,
            };

            foreach (NamedBuildTarget target in targets.Distinct())
            {
                List<string> defines = PlayerSettings.GetScriptingDefineSymbols(target)
                    .Split(';')
                    .Where(define => define.Length > 0)
                    .ToList();

                bool changed = SetDefine(defines, FmodDefine, hasFmod);
                changed |= SetDefine(defines, StarterAssetsDefine, hasStarterAssets);

                if (changed)
                {
                    PlayerSettings.SetScriptingDefineSymbols(target, string.Join(";", defines));
                }
            }
        }

        private static bool SetDefine(List<string> defines, string define, bool shouldBeOn)
        {
            bool isOn = defines.Contains(define);
            if (isOn == shouldBeOn)
            {
                return false;
            }

            if (shouldBeOn)
            {
                defines.Add(define);
            }
            else
            {
                defines.Remove(define);
            }
            return true;
        }

        private static bool TypeExists(string fullTypeName)
        {
            foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                if (assembly.GetType(fullTypeName, false) != null)
                {
                    return true;
                }
            }
            return false;
        }
    }
}
