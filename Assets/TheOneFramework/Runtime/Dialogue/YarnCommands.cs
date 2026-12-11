using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using Yarn.Unity;
using TheOneFramework;

// This class is not inside the TheOneFramework namespace on purpose:
// Yarn Spinner 3.3 generates code that refers to it without a namespace.
    /// <summary>
    /// All commands and functions the framework adds to Yarn Spinner.
    /// See the "Function guide" in the manual for examples.
    ///
    /// Commands are used like this:   &lt;&lt;give_item "key"&gt;&gt;
    /// Functions are used like this:  &lt;&lt;if has_item("key")&gt;&gt;
    /// </summary>
    public static class YarnCommands
    {
        // ---------- Finding objects ----------

        /// <summary>
        /// Finds an active GameObject by name. "Player" always finds the player,
        /// even if the player object has another name (like "PlayerArmature").
        /// </summary>
        private static GameObject FindObject(string objectName)
        {
            GameObject result = GameObject.Find(objectName);

            if (result == null && objectName == "Player" && Player.Instance != null)
            {
                result = Player.Instance.gameObject;
            }

            if (result == null)
            {
                Debug.LogError($"Yarn: there is no (active) GameObject called '{objectName}'.");
            }
            return result;
        }

        private static T FindComponent<T>(string objectName) where T : Component
        {
            GameObject gameObject = FindObject(objectName);
            if (gameObject == null)
            {
                return null;
            }

            T component = gameObject.GetComponent<T>();
            if (component == null)
            {
                Debug.LogError($"Yarn: the GameObject '{objectName}' has no {typeof(T).Name} component.");
            }
            return component;
        }

        private static bool PlayerExists()
        {
            if (Player.Instance == null)
            {
                Debug.LogError("Yarn: there is no player in this scene.");
                return false;
            }
            return true;
        }

        // ---------- Activating objects ----------

        [YarnCommand("activate")]
        public static void Activate(string objectName)
        {
            GameObject gameObject = FindObject(objectName);
            if (gameObject == null)
            {
                return;
            }

            foreach (PlayerActivatable activatable in gameObject.GetComponents<PlayerActivatable>())
            {
                activatable.Activate();
            }
        }

        [YarnCommand("set_enabled")]
        public static void SetEnabled(string objectName, bool enabled = true)
        {
            GameObject gameObject = FindObject(objectName);
            if (gameObject == null)
            {
                return;
            }

            // An object that still waits for an inventory item stays locked:
            // we only switch the UseInventoryItem itself on or off.
            bool waitsForItem = gameObject.GetComponent<UseInventoryItem>() != null;

            foreach (PlayerActivatable activatable in gameObject.GetComponents<PlayerActivatable>())
            {
                if (!waitsForItem || activatable is UseInventoryItem)
                {
                    activatable.canBeActivated = enabled;
                }
            }
        }

        [YarnCommand("set_enabled_in_unity")]
        public static void SetEnabledInUnity(string objectName, bool enabled = true)
        {
            // Also finds objects that are turned off.
            GameObject gameObject = FrameworkManager.FindIncludingInactive(objectName);
            if (gameObject == null)
            {
                Debug.LogError($"Yarn: there is no GameObject called '{objectName}'.");
                return;
            }
            gameObject.SetActive(enabled);
        }

        // ---------- Animation ----------

        [YarnCommand("play_animation")]
        public static IEnumerator PlayAnimation(string objectName, string stateName, bool wait = true)
        {
            Animator animator = FindComponent<Animator>(objectName);
            if (animator == null)
            {
                yield break;
            }

            animator.Play(stateName);
            if (wait)
            {
                yield return AnimationHelper.WaitForAnimationToEnd(animator);
            }
        }

        [YarnCommand("animate")]
        public static void Animate(string objectName)
        {
            SimpleAnimationTrigger animationTrigger = FindComponent<SimpleAnimationTrigger>(objectName);
            if (animationTrigger != null)
            {
                animationTrigger.Animate();
            }
        }

        [YarnCommand("toggle_animation")]
        public static void ToggleAnimation(string objectName)
        {
            AnimationToggle animationToggle = FindComponent<AnimationToggle>(objectName);
            if (animationToggle != null)
            {
                animationToggle.PlayNextAnimation();
            }
        }

        // ---------- Player ----------

        [YarnCommand("disable_controls")]
        public static void DisableControls()
        {
            if (PlayerExists())
            {
                Player.Instance.DisableControls(typeof(YarnCommands));
            }
        }

        [YarnCommand("enable_controls")]
        public static void EnableControls()
        {
            if (PlayerExists())
            {
                Player.Instance.EnableControls(typeof(YarnCommands));
            }
        }

        [YarnCommand("teleport")]
        public static void Teleport(string destinationName)
        {
            GameObject destination = FindObject(destinationName);
            if (destination != null && PlayerExists())
            {
                Player.Instance.TeleportTo(destination.transform);
            }
        }

        [YarnCommand("set_spawn")]
        public static void SetSpawn(string spawnPointName)
        {
            GameObject spawnPoint = FindObject(spawnPointName);
            if (spawnPoint != null && PlayerExists())
            {
                Player.Instance.SetRespawnPoint(spawnPoint.transform);
            }
        }

        [YarnCommand("respawn")]
        public static void Respawn()
        {
            if (PlayerExists())
            {
                Player.Instance.Respawn();
            }
        }

        // ---------- Inventory ----------

        [YarnCommand("give_item")]
        public static void GiveItem(string itemName)
        {
            Inventory.Instance.Add(itemName);
        }

        [YarnCommand("take_item")]
        public static void TakeItem(string itemName)
        {
            Inventory.Instance.Remove(itemName);
        }

        [YarnFunction("has_item")]
        public static bool HasItem(string itemName)
        {
            return Inventory.Instance.Has(itemName);
        }

        // ---------- Speech bubbles and NPCs ----------

        [YarnCommand("say")]
        public static IEnumerator Say(string objectName, string message, float offsetY = 0f, bool wait = true)
        {
            GameObject speaker = FindObject(objectName);
            if (speaker == null || SpeechBubbleManager.Instance == null)
            {
                yield break;
            }

            IEnumerator showBubble = SpeechBubbleManager.Instance.Say(speaker, message, new Vector3(0f, offsetY, 0f));
            if (wait)
            {
                yield return showBubble;
            }
            else
            {
                SpeechBubbleManager.Instance.StartCoroutine(showBubble);
            }
        }

        [YarnCommand("walk_to")]
        public static IEnumerator WalkTo(string walkerName, string destinationName, float stopDistance = 0f, bool wait = true)
        {
            WalkToBehaviour walker = FindComponent<WalkToBehaviour>(walkerName);
            GameObject destination = FindObject(destinationName);
            if (walker == null || destination == null)
            {
                yield break;
            }

            walker.WalkTo(destination, stopDistance);
            if (wait)
            {
                yield return walker.WaitUntilArrived();
            }
        }

        // ---------- Locations and paths ----------

        [YarnFunction("get_distance")]
        public static float GetDistance(string fromName, string toName)
        {
            GameObject from = FindObject(fromName);
            GameObject to = FindObject(toName);
            if (from == null || to == null)
            {
                return float.MaxValue;
            }
            return Vector3.Distance(from.transform.position, to.transform.position);
        }

        [YarnCommand("wait_for_location")]
        public static IEnumerator WaitForLocation(string objectName, string targetName, float distance = 1.5f)
        {
            GameObject gameObject = FindObject(objectName);
            GameObject target = FindObject(targetName);
            if (gameObject == null || target == null)
            {
                yield break;
            }

            while (gameObject != null && target != null
                   && Vector3.Distance(gameObject.transform.position, target.transform.position) > distance)
            {
                yield return null;
            }
        }

        [YarnCommand("show_path")]
        public static IEnumerator ShowPath(string targetName, bool wait = true, float arriveDistance = 2f)
        {
            GameObject target = FindObject(targetName);
            if (target == null || !PlayerExists() || PathVisualizer.Instance == null)
            {
                yield break;
            }

            Transform player = Player.Instance.transform;
            PathVisualizer.Instance.ShowPath(player, target.transform);

            if (wait)
            {
                while (player != null && target != null
                       && Vector3.Distance(player.position, target.transform.position) > arriveDistance)
                {
                    yield return null;
                }
                PathVisualizer.Instance.HidePath();
            }
        }

        [YarnCommand("hide_path")]
        public static void HidePath()
        {
            if (PathVisualizer.Instance != null)
            {
                PathVisualizer.Instance.HidePath();
            }
        }

        [YarnCommand("move_to")]
        public static void MoveTo(string objectName, string destinationName)
        {
            GameObject gameObject = FindObject(objectName);
            GameObject destination = FindObject(destinationName);
            if (gameObject != null && destination != null)
            {
                gameObject.transform.SetPositionAndRotation(destination.transform.position, destination.transform.rotation);
            }
        }

        [YarnCommand("set_position")]
        public static void SetPosition(string objectName, float x, float y, float z)
        {
            GameObject gameObject = FindObject(objectName);
            if (gameObject != null)
            {
                gameObject.transform.position = new Vector3(x, y, z);
            }
        }

        [YarnCommand("set_rotation")]
        public static void SetRotation(string objectName, float x, float y, float z)
        {
            GameObject gameObject = FindObject(objectName);
            if (gameObject != null)
            {
                gameObject.transform.eulerAngles = new Vector3(x, y, z);
            }
        }

        // ---------- UI ----------

        [YarnCommand("show_menu")]
        public static void ShowMenu(string menuName)
        {
            GameObject menu = FrameworkManager.FindIncludingInactive(menuName);
            if (menu == null)
            {
                Debug.LogError($"Yarn: there is no UI object called '{menuName}'.");
                return;
            }
            Menus.Show(menu);
        }

        [YarnCommand("hide_menu")]
        public static void HideMenu(string menuName)
        {
            GameObject menu = FrameworkManager.FindIncludingInactive(menuName);
            if (menu != null)
            {
                Menus.Hide(menu);
            }
        }

        [YarnCommand("wait_until_closed")]
        public static IEnumerator WaitUntilClosed(string menuName)
        {
            GameObject menu = FrameworkManager.FindIncludingInactive(menuName);
            if (menu == null)
            {
                Debug.LogError($"Yarn: there is no UI object called '{menuName}'.");
                yield break;
            }

            // First wait until the menu is shown, then until it is closed again.
            while (menu != null && !menu.activeInHierarchy)
            {
                yield return null;
            }
            yield return Menus.WaitUntilClosed(menu);
        }

        // ---------- Scenes ----------

        [YarnCommand("load_scene")]
        public static void LoadScene(string sceneName, string spawnPointName = "")
        {
            FrameworkManager.Instance.LoadScene(sceneName, spawnPointName);
        }

        [YarnFunction("get_scene")]
        public static string GetScene()
        {
            return SceneManager.GetActiveScene().name;
        }

        // ---------- Saving between play sessions (PlayerPrefs) ----------

        [YarnCommand("playerpref_save_string")]
        public static void SaveString(string key, string value)
        {
            PlayerPrefs.SetString(key, value);
            PlayerPrefs.Save();
        }

        [YarnCommand("playerpref_save_int")]
        public static void SaveInt(string key, int value)
        {
            PlayerPrefs.SetInt(key, value);
            PlayerPrefs.Save();
        }

        [YarnCommand("playerpref_save_bool")]
        public static void SaveBool(string key, bool value)
        {
            PlayerPrefs.SetInt(key, value ? 1 : 0);
            PlayerPrefs.Save();
        }

        [YarnFunction("playerpref_load_string")]
        public static string LoadString(string key)
        {
            return PlayerPrefs.GetString(key, "");
        }

        [YarnFunction("playerpref_load_int")]
        public static int LoadInt(string key)
        {
            return PlayerPrefs.GetInt(key, 0);
        }

        [YarnFunction("playerpref_load_bool")]
        public static bool LoadBool(string key)
        {
            return PlayerPrefs.GetInt(key, 0) == 1;
        }

        [YarnFunction("playerpref_exists")]
        public static bool PlayerPrefExists(string key)
        {
            return PlayerPrefs.HasKey(key);
        }

        // ---------- Other ----------

        [YarnCommand("log")]
        public static void Log(string message)
        {
            Debug.Log(message);
        }

        [YarnCommand("run_command")]
        public static void RunCommand(string objectName, string scriptName, string methodName)
        {
            GameObject gameObject = FindObject(objectName);
            if (gameObject == null)
            {
                return;
            }

            Component script = gameObject.GetComponent(scriptName);
            if (script == null)
            {
                Debug.LogError($"Yarn: the GameObject '{objectName}' has no script called '{scriptName}'.");
                return;
            }

            System.Reflection.MethodInfo method = script.GetType().GetMethod(methodName);
            if (method == null || method.GetParameters().Length > 0)
            {
                Debug.LogError($"Yarn: the script '{scriptName}' has no public method '{methodName}' without parameters.");
                return;
            }

            method.Invoke(script, null);
        }
    }
