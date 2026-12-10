using UnityEngine;
using UnityEngine.Serialization;

namespace TheOneFramework
{
    /// <summary>
    /// Loads another scene. The inventory and all Yarn variables are kept.
    /// New scenes are added to the Scene List automatically.
    /// </summary>
    public class LoadScene : PlayerActivatable
    {
        [Tooltip("The name of the scene to load.")]
        [FormerlySerializedAs("sceneToLoad")]
        public string sceneName;

        [Tooltip("Optional: the name of the SpawnPoint in the new scene where the player starts.")]
        public string spawnPointName;

        protected override void OnActivate()
        {
            FrameworkManager.Instance.LoadScene(sceneName, spawnPointName);
        }
    }
}
