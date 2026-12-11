using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using Unity.Scripting.LifecycleManagement;

namespace TheOneFramework.Editor
{
    /// <summary>
    /// Shows the names of all interactable objects in the Scene view.
    /// Turn it on or off via TheOneFramework > Show Interactable Names.
    /// </summary>
    [InitializeOnLoad]
    [NoAutoStaticsCleanup]
    public static class InteractableLabels
    {
        private const string MenuPath = "TheOneFramework/Show Interactable Names";
        private const string PreferenceKey = "TheOneFramework.ShowInteractableNames";

        private static GUIStyle labelStyle;

        static InteractableLabels()
        {
            SceneView.duringSceneGui += DrawLabels;
        }

        private static bool IsOn
        {
            get { return EditorPrefs.GetBool(PreferenceKey, true); }
            set { EditorPrefs.SetBool(PreferenceKey, value); }
        }

        [MenuItem(MenuPath, priority = 20)]
        private static void Toggle()
        {
            IsOn = !IsOn;
            SceneView.RepaintAll();
        }

        [MenuItem(MenuPath, true)]
        private static bool ToggleValidate()
        {
            Menu.SetChecked(MenuPath, IsOn);
            return true;
        }

        private static void DrawLabels(SceneView sceneView)
        {
            if (!IsOn || Application.isPlaying)
            {
                return;
            }

            if (labelStyle == null)
            {
                labelStyle = new GUIStyle(EditorStyles.boldLabel);
                labelStyle.normal.textColor = Color.white;
                labelStyle.alignment = TextAnchor.MiddleCenter;
            }

            // An object can have more than one PlayerActivatable, but should get only one label.
            List<GameObject> labelledObjects = new List<GameObject>();

            foreach (PlayerActivatable activatable in Object.FindObjectsByType<PlayerActivatable>())
            {
                if (labelledObjects.Contains(activatable.gameObject))
                {
                    continue;
                }
                labelledObjects.Add(activatable.gameObject);

                Vector3 position = activatable.transform.position;
                if (activatable.TryGetComponent(out Renderer renderer))
                {
                    position = renderer.bounds.center + Vector3.up * renderer.bounds.extents.y;
                }
                Handles.Label(position, activatable.name, labelStyle);
            }
        }
    }
}
