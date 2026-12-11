using UnityEditor;
using UnityEngine;

namespace TheOneFramework.Gameplay.EditorTools
{
    /// <summary>GameObject > GameplayKit > Make Climbable / Make Not Climbable, for the selected objects.</summary>
    static class ClimbableMenu
    {
        [MenuItem("GameObject/TheOneFramework Gameplay/Make Climbable", false, 20)]
        static void MakeClimbable()
        {
            foreach (var go in Selection.gameObjects)
                if (!go.GetComponent<Climbable>()) Undo.AddComponent<Climbable>(go);
        }

        [MenuItem("GameObject/TheOneFramework Gameplay/Make Not Climbable", false, 21)]
        static void MakeNotClimbable()
        {
            foreach (var go in Selection.gameObjects)
            {
                var c = go.GetComponent<Climbable>();
                if (c) Undo.DestroyObjectImmediate(c);
            }
        }

        [MenuItem("GameObject/TheOneFramework Gameplay/Make Climbable", true)]
        [MenuItem("GameObject/TheOneFramework Gameplay/Make Not Climbable", true)]
        static bool HasSelection() => Selection.gameObjects.Length > 0;
    }
}
