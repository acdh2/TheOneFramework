using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Yarn.Unity;
using Unity.Scripting.LifecycleManagement;

namespace TheOneFramework
{
    /// <summary>
    /// The heart of the framework. Put the "Framework" prefab in every scene.
    ///
    /// The first Framework that is loaded stays alive when you switch scenes.
    /// That way the inventory and all Yarn variables are kept.
    /// A Framework in a scene that is loaded later removes itself.
    /// </summary>
    [DefaultExecutionOrder(-1000)]
    [NoAutoStaticsCleanup]
    public class FrameworkManager : MonoBehaviour
    {
        public static FrameworkManager Instance { get; private set; }

        [Tooltip("The dialogue system that runs your Yarn scripts.")]
        public DialogueRunner dialogueRunner;

        [Tooltip("The 'E' icon that appears above objects the player can interact with.")]
        public ProximityIcon proximityIconPrefab;

        private string spawnPointForNextScene;

        // The scene we already set up, so we never do it twice for the same scene.
        private Scene setUpScene;

        public VariableStorageBehaviour VariableStorage
        {
            get { return dialogueRunner != null ? dialogueRunner.VariableStorage : null; }
        }

        private void Awake()
        {
            if (Instance != null)
            {
                // A Framework from an earlier scene already exists.
                // We keep that one, so no progress is lost.
                gameObject.SetActive(false);
                Destroy(gameObject);
                return;
            }

            Instance = this;
            transform.SetParent(null);
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        // Unity can be set up to skip reloading scripts when you press Play
        // (Project Settings > Editor > Enter Play Mode Settings). Then static variables keep
        // their old values, so we clear them ourselves when the game starts.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStaticValues()
        {
            Instance = null;
        }

        private void Start()
        {
            // The first scene: Unity doesn't always send "sceneLoaded" for it.
            SetUpScene(SceneManager.GetActiveScene());
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                SceneManager.sceneLoaded -= OnSceneLoaded;
                Instance = null;
            }
        }

        // Called by Unity every time a scene has been loaded.
        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (mode == LoadSceneMode.Single)
            {
                SetUpScene(scene);
            }
        }

        private void SetUpScene(Scene scene)
        {
            if (scene == setUpScene)
            {
                return;
            }
            setUpScene = scene;

            Player.SetUp(spawnPointForNextScene);
            spawnPointForNextScene = null;

            StartCoroutine(ActivateOnStartObjects());
        }

        // Activates every PlayerActivatable that has "Activate On Start" checked.
        // We wait one frame, so all objects in the scene have run their Start() first.
        private IEnumerator ActivateOnStartObjects()
        {
            yield return null;

            PlayerActivatable[] activatables = FindObjectsByType<PlayerActivatable>();
            foreach (PlayerActivatable activatable in activatables)
            {
                if (activatable.activateOnStart)
                {
                    activatable.Activate();
                }
            }
        }

        /// <summary>
        /// Loads another scene. The inventory and Yarn variables are kept.
        /// The player starts at the SpawnPoint with the given name,
        /// or at the start SpawnPoint of the new scene if no name is given.
        /// </summary>
        public void LoadScene(string sceneName, string spawnPointName = "")
        {
            if (!Application.CanStreamedLevelBeLoaded(sceneName))
            {
                Debug.LogError($"The scene '{sceneName}' can't be loaded. Check the spelling, and make sure the scene is in the Scene List (File > Build Profiles).");
                return;
            }

            spawnPointForNextScene = spawnPointName;
            SceneManager.LoadScene(sceneName);
        }

        /// <summary>
        /// Starts a node in your Yarn script. If a dialogue is already running, it is stopped first.
        /// </summary>
        public async void StartDialogue(string nodeName)
        {
            if (dialogueRunner == null)
            {
                Debug.LogError("The Framework has no Dialogue Runner assigned.");
                return;
            }

            if (dialogueRunner.YarnProject == null)
            {
                Debug.LogError("The Dialogue Runner has no Yarn Project assigned.", dialogueRunner);
                return;
            }

            if (!dialogueRunner.Dialogue.NodeExists(nodeName))
            {
                Debug.LogError($"There is no node called '{nodeName}' in your Yarn scripts.");
                return;
            }

            if (dialogueRunner.IsDialogueRunning)
            {
                CancelRunningDialogue();
                await dialogueRunner.Stop();

                // Stopping can take a moment to finish. Wait until it has.
                await YarnTask.WaitUntil(() => !dialogueRunner.IsDialogueRunning, destroyCancellationToken);
            }

            dialogueRunner.RunDialogue(nodeName).Forget();
        }

        /// <summary>
        /// Yarn Spinner 3.3 does not cancel the running dialogue when you stop it.
        /// While options are on screen, Stop() would then wait forever for the player to choose.
        /// Cancelling the dialogue first closes the options, like in earlier versions of Yarn Spinner.
        /// </summary>
        private void CancelRunningDialogue()
        {
            const System.Reflection.BindingFlags flags = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
            System.Reflection.FieldInfo dialogueField = typeof(DialogueRunner).GetField("dialogueCancellationSource", flags);
            System.Reflection.FieldInfo contentField = typeof(DialogueRunner).GetField("currentContentCancellationSource", flags);
            if (dialogueField == null || contentField == null)
            {
                return;
            }

            try
            {
                System.Threading.CancellationTokenSource dialogueSource = dialogueField.GetValue(dialogueRunner) as System.Threading.CancellationTokenSource;
                if (dialogueSource == null)
                {
                    dialogueSource = new System.Threading.CancellationTokenSource();
                    dialogueField.SetValue(dialogueRunner, dialogueSource);
                }
                dialogueSource.Cancel();

                System.Threading.CancellationTokenSource contentSource = contentField.GetValue(dialogueRunner) as System.Threading.CancellationTokenSource;
                contentSource?.Cancel();
            }
            catch (System.ObjectDisposedException)
            {
                // The dialogue was already finishing. Nothing to cancel.
            }
        }

        public bool IsDialogueRunning
        {
            get { return dialogueRunner != null && dialogueRunner.IsDialogueRunning; }
        }

        /// <summary>
        /// Finds a GameObject by name, also when it is inactive (hidden).
        /// Searches all loaded scenes and the Framework itself.
        /// </summary>
        public static GameObject FindIncludingInactive(string objectName)
        {
            List<GameObject> roots = new List<GameObject>();

            for (int i = 0; i < SceneManager.sceneCount; i++)
            {
                Scene scene = SceneManager.GetSceneAt(i);
                if (scene.isLoaded)
                {
                    roots.AddRange(scene.GetRootGameObjects());
                }
            }

            if (Instance != null)
            {
                roots.Add(Instance.gameObject);
            }

            foreach (GameObject root in roots)
            {
                foreach (Transform child in root.GetComponentsInChildren<Transform>(true))
                {
                    if (child.name == objectName)
                    {
                        return child.gameObject;
                    }
                }
            }

            return null;
        }
    }
}
