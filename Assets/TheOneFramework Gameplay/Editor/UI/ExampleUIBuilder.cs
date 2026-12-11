using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Unity.Scripting.LifecycleManagement;

namespace TheOneFramework.Gameplay.EditorTools
{
    /// <summary>
    /// Builds "GameplayKit UI (example)": a plain, unstyled Canvas that uses every GameplayKit UI item,
    /// so students can see how each one is set up – and then restyle, move or replace every piece.
    /// Used by Build Demo Level Around Third Person Character, and by
    /// GameObject > GameplayKit > UI > Example Canvas.
    /// </summary>
    [NoAutoStaticsCleanup]
    public static class ExampleUIBuilder
    {
        public const string CanvasName = "GameplayKit UI (example)";
        const string MarkerPrefabPath = "Assets/GameplayKitDemo/UI Enemy Marker.prefab";

        static Sprite sprite;
        static readonly Color Panel = new Color(0f, 0f, 0f, 0.55f);
        static readonly Color Yellow = new Color(1f, 0.85f, 0.2f);
        static readonly Color Red = new Color(1f, 0.25f, 0.2f);
        static readonly Color Green = new Color(0.45f, 0.9f, 0.45f);

        [MenuItem("GameObject/TheOneFramework Gameplay/UI/Example Canvas", false, 30)]
        static void BuildFromMenu()
        {
            var existing = GameObject.Find(CanvasName);
            if (existing && !EditorUtility.DisplayDialog("GameplayKit UI",
                    "There's already a '" + CanvasName + "' in this scene. Build another one?", "Build another", "Cancel"))
                return;
            Selection.activeGameObject = Build(null);
        }

        /// <summary>Builds the example Canvas. arena = optional group for the "enemies left" counter.</summary>
        public static GameObject Build(GroupDefeatedEvent arena, string controlsText = null)
        {
            sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");

            // ---------- canvas ----------
            var canvasGo = new GameObject(CanvasName, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            Undo.RegisterCreatedObjectUndo(canvasGo, "Build GameplayKit UI");
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            Transform root = canvasGo.transform;
            EnsureEventSystem();

            // ---------- damage flash (behind everything) ----------
            var flash = Stretch("Damage Flash (DamageFlashUI)", root);
            Img(flash, new Color(1f, 0.1f, 0.05f, 0.8f), false);
            flash.gameObject.AddComponent<CanvasGroup>().alpha = 0f; // invisible until the player gets hit
            flash.gameObject.AddComponent<DamageFlashUI>();

            // ---------- markers above enemies ----------
            var markers = Stretch("Enemy Markers (EnemyMarkersUI)", root);
            markers.gameObject.AddComponent<EnemyMarkersUI>().markerPrefab = MarkerPrefab();

            // ---------- top left: health, rocks, ammo ----------
            var health = Rect("Health (HealthUI)", root, TopLeft, new Vector2(40f, -40f), new Vector2(320f, 56f));
            Place(Txt(health, "Label", "HEALTH", 18, TextAlignmentOptions.TopLeft, Color.white).rectTransform, Vector2.zero, new Vector2(320f, 24f));
            var healthFill = Bar(health, "Bar", new Vector2(0f, -26f), new Vector2(320f, 26f), Red);
            var healthText = Txt(healthFill.transform.parent, "Value", "5 / 5", 18, TextAlignmentOptions.Center, Color.white);
            Fill(healthText.rectTransform);
            var healthUI = health.gameObject.AddComponent<HealthUI>();
            healthUI.text = healthText;
            healthUI.format = "{0} / {1}";
            healthUI.fill = healthFill;

            var rocks = Rect("Rocks (RocksUI)", root, TopLeft, new Vector2(40f, -112f), new Vector2(320f, 32f));
            var rocksText = Txt(rocks, "Value", "Rocks  5", 24, TextAlignmentOptions.Left, Color.white);
            Fill(rocksText.rectTransform);
            var rocksUI = rocks.gameObject.AddComponent<RocksUI>();
            rocksUI.text = rocksText;
            rocksUI.format = "Rocks  {0}";

            var ammo = Rect("Ammo (AmmoUI)", root, TopLeft, new Vector2(40f, -150f), new Vector2(320f, 32f));
            var ammoText = Txt(ammo, "Magazine", "12 / 12", 24, TextAlignmentOptions.Left, Color.white);
            Place(ammoText.rectTransform, Vector2.zero, new Vector2(110f, 32f));
            var reserveText = Txt(ammo, "Reserve", "48", 18, TextAlignmentOptions.Left, new Color(1f, 1f, 1f, 0.7f));
            Place(reserveText.rectTransform, new Vector2(115f, 0f), new Vector2(100f, 32f));
            var reloading = Txt(ammo, "Reloading", "Reloading…", 18, TextAlignmentOptions.Left, Yellow);
            Place(reloading.rectTransform, new Vector2(200f, 0f), new Vector2(140f, 32f));
            var ammoUI = ammo.gameObject.AddComponent<AmmoUI>();
            ammoUI.text = ammoText;
            ammoUI.format = "{0} / {1}";
            ammoUI.reserveText = reserveText;
            ammoUI.reserveFormat = "| {0}";
            ammoUI.reloading = reloading.gameObject;

            // ---------- top middle: objective ----------
            var objective = Rect("Objective (ObjectiveUI)", root, TopCenter, new Vector2(0f, -40f), new Vector2(900f, 70f), new Vector2(0.5f, 1f));
            var newLabel = Txt(objective, "New Objective", "NEW OBJECTIVE", 16, TextAlignmentOptions.Top, Yellow);
            Fill(newLabel.rectTransform);
            var objectiveText = Txt(objective, "Text", "Objective", 28, TextAlignmentOptions.Bottom, Color.white);
            Fill(objectiveText.rectTransform);
            var objectiveUI = objective.gameObject.AddComponent<ObjectiveUI>();
            objectiveUI.text = objectiveText;
            objectiveUI.newObjective = newLabel.gameObject;

            // ---------- top right: enemies left, alert status, detection ----------
            var enemies = Rect("Enemies Left (EnemiesRemainingUI)", root, TopRight, new Vector2(-40f, -40f), new Vector2(320f, 32f), new Vector2(1f, 1f));
            var enemiesText = Txt(enemies, "Value", "Enemies left: 4", 22, TextAlignmentOptions.Right, Color.white);
            Fill(enemiesText.rectTransform);
            var enemiesUI = enemies.gameObject.AddComponent<EnemiesRemainingUI>();
            enemiesUI.text = enemiesText;
            enemiesUI.format = "Enemies left: {0}";
            enemiesUI.group = arena;
            enemiesUI.hideWhenZero = true;

            var alert = Rect("Alert Status (AlertStatusUI)", root, TopRight, new Vector2(-40f, -80f), new Vector2(320f, 40f), new Vector2(1f, 1f));
            var alertText = Txt(alert, "Text", "Unseen", 30, TextAlignmentOptions.Right, Color.white);
            alertText.fontStyle = FontStyles.Bold;
            Fill(alertText.rectTransform);
            alert.gameObject.AddComponent<AlertStatusUI>().text = alertText;

            var detection = Rect("Detection Meter (DetectionMeterUI)", root, TopRight, new Vector2(-40f, -126f), new Vector2(240f, 14f), new Vector2(1f, 1f));
            var detectionFill = Bar(detection, "Bar", Vector2.zero, new Vector2(240f, 14f), Color.white);
            var detectionUI = detection.gameObject.AddComponent<DetectionMeterUI>();
            detectionUI.fill = detectionFill;
            detectionUI.fillSpeed = 0f;
            detectionUI.hideWhenZero = true;
            detectionUI.colorByValue = true;
            var g = new Gradient();
            g.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Yellow, 0.5f), new GradientColorKey(Red, 1f) },
                      new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 1f) });
            detectionUI.fillColors = g;

            // ---------- centre: crosshair ----------
            var cross = Rect("Crosshair (CrosshairUI)", root, Center, Vector2.zero, new Vector2(40f, 40f), new Vector2(0.5f, 0.5f));
            Line(cross, "Horizontal", new Vector2(26f, 3f), 0f, Color.white);
            Line(cross, "Vertical", new Vector2(3f, 26f), 0f, Color.white);
            var hit = Rect("Hit Marker", cross, Center, Vector2.zero, new Vector2(40f, 40f), new Vector2(0.5f, 0.5f));
            Line(hit, "A", new Vector2(20f, 3f), 45f, Red);
            Line(hit, "B", new Vector2(20f, 3f), -45f, Red);
            cross.gameObject.AddComponent<CrosshairUI>().hitMarker = hit.gameObject;

            // ---------- checkpoint popup ----------
            var checkpoint = Rect("Checkpoint Popup (CheckpointPopupUI)", root, TopCenter, new Vector2(0f, -150f), new Vector2(420f, 56f), new Vector2(0.5f, 1f));
            Img(checkpoint, Panel, false);
            var checkpointText = Txt(checkpoint, "Text", "Checkpoint reached", 26, TextAlignmentOptions.Center, Green);
            Fill(checkpointText.rectTransform);
            checkpoint.gameObject.AddComponent<CheckpointPopupUI>().text = checkpointText;

            // ---------- bottom: interaction prompt ----------
            var prompt = Rect("Interaction Prompt (InteractionPromptUI)", root, BottomCenter, new Vector2(0f, 150f), new Vector2(640f, 52f), new Vector2(0.5f, 0f));
            Img(prompt, Panel, false);
            var promptText = Txt(prompt, "Text", "Space: climb up", 24, TextAlignmentOptions.Center, Color.white);
            Fill(promptText.rectTransform);
            prompt.gameObject.AddComponent<InteractionPromptUI>().text = promptText;

            // ---------- bottom left: controls ----------
            var controls = Rect("Controls (ControlsPanelUI)", root, BottomLeft, new Vector2(40f, 40f), new Vector2(620f, 200f), Vector2.zero);
            Img(controls, Panel, false);
            var controlsLabel = Txt(controls, "Text", controlsText ?? "H: show / hide this help", 18, TextAlignmentOptions.TopLeft, Color.white);
            Fill(controlsLabel.rectTransform, 14f);
            controls.gameObject.AddComponent<ControlsPanelUI>();

            // ---------- full screen: death ----------
            var deathRoot = Stretch("Death Screen (DeathScreenUI)", root);
            var death = Stretch("Content (switch on to design it)", deathRoot);
            Img(death, new Color(0f, 0f, 0f, 0.6f), true);
            var died = Txt(death, "Title", "You died", 80, TextAlignmentOptions.Center, Red);
            died.fontStyle = FontStyles.Bold;
            died.rectTransform.anchoredPosition = new Vector2(0f, 40f);
            died.rectTransform.sizeDelta = new Vector2(900f, 120f);
            var countdown = Txt(death, "Countdown", "Respawning in 1", 30, TextAlignmentOptions.Center, Color.white);
            countdown.rectTransform.anchoredPosition = new Vector2(0f, -50f);
            countdown.rectTransform.sizeDelta = new Vector2(900f, 50f);
            var deathUI = deathRoot.gameObject.AddComponent<DeathScreenUI>();
            deathUI.countdownText = countdown;
            deathUI.content = death.gameObject;
            death.gameObject.SetActive(false);

            // ---------- full screen: level complete ----------
            var completeRoot = Stretch("Level Complete (LevelCompleteUI)", root);
            var complete = Stretch("Content (switch on to design it)", completeRoot);
            Img(complete, new Color(0f, 0f, 0f, 0.7f), true);
            var title = Txt(complete, "Title", "Level complete!", 80, TextAlignmentOptions.Center, Yellow);
            title.fontStyle = FontStyles.Bold;
            title.rectTransform.anchoredPosition = new Vector2(0f, 90f);
            title.rectTransform.sizeDelta = new Vector2(1200f, 120f);
            var time = Txt(complete, "Time", "Time: 0.0 s", 32, TextAlignmentOptions.Center, Color.white);
            time.rectTransform.anchoredPosition = new Vector2(0f, 0f);
            time.rectTransform.sizeDelta = new Vector2(900f, 50f);
            var levelComplete = completeRoot.gameObject.AddComponent<LevelCompleteUI>();
            levelComplete.titleText = title;
            levelComplete.timeText = time;
            levelComplete.content = complete.gameObject;
            var restart = MakeButton(complete, "Restart Button", "Play again", new Vector2(0f, -100f));
            UnityEventTools.AddPersistentListener(restart.onClick, levelComplete.Restart);
            complete.gameObject.SetActive(false);

            return canvasGo;
        }

        // ================================================================== enemy marker prefab

        static EnemyMarkerUI MarkerPrefab()
        {
            var existing = AssetDatabase.LoadAssetAtPath<EnemyMarkerUI>(MarkerPrefabPath);
            if (existing) return existing; // keep a marker the students already redesigned

            if (!AssetDatabase.IsValidFolder("Assets/GameplayKitDemo")) AssetDatabase.CreateFolder("Assets", "GameplayKitDemo");
            var go = new GameObject("UI Enemy Marker", typeof(RectTransform));
            var rt = (RectTransform)go.transform;
            rt.sizeDelta = new Vector2(80f, 60f);
            rt.pivot = new Vector2(0.5f, 0f); // sits on top of the enemy's head

            var question = Txt(rt, "Suspicious ?", "?", 44, TextAlignmentOptions.Center, Yellow);
            question.fontStyle = FontStyles.Bold;
            question.rectTransform.anchoredPosition = new Vector2(0f, 18f);
            question.rectTransform.sizeDelta = new Vector2(60f, 50f);
            var exclaim = Txt(rt, "Alert !", "!", 44, TextAlignmentOptions.Center, Red);
            exclaim.fontStyle = FontStyles.Bold;
            exclaim.rectTransform.anchoredPosition = new Vector2(0f, 18f);
            exclaim.rectTransform.sizeDelta = new Vector2(60f, 50f);
            var fill = Bar(rt, "Health Bar", new Vector2(0f, -22f), new Vector2(64f, 8f), Red, centered: true);

            var marker = go.AddComponent<EnemyMarkerUI>();
            marker.suspiciousIcon = question.gameObject;
            marker.alertIcon = exclaim.gameObject;
            marker.healthBar = fill.transform.parent.gameObject;
            marker.healthFill = fill;

            var prefab = PrefabUtility.SaveAsPrefabAsset(go, MarkerPrefabPath);
            Object.DestroyImmediate(go);
            return prefab.GetComponent<EnemyMarkerUI>();
        }

        // ================================================================== helpers

        static readonly Vector2 TopLeft = new Vector2(0f, 1f), TopCenter = new Vector2(0.5f, 1f), TopRight = new Vector2(1f, 1f);
        static readonly Vector2 Center = new Vector2(0.5f, 0.5f), BottomCenter = new Vector2(0.5f, 0f), BottomLeft = Vector2.zero;

        static RectTransform Rect(string name, Transform parent, Vector2 anchor, Vector2 position, Vector2 size, Vector2? pivot = null)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.layer = LayerMask.NameToLayer("UI") >= 0 ? LayerMask.NameToLayer("UI") : 0;
            var rt = (RectTransform)go.transform;
            rt.SetParent(parent, false);
            rt.anchorMin = rt.anchorMax = anchor;
            rt.pivot = pivot ?? new Vector2(0f, 1f);
            rt.anchoredPosition = position;
            rt.sizeDelta = size;
            return rt;
        }

        static RectTransform Stretch(string name, Transform parent)
        {
            var rt = Rect(name, parent, Vector2.zero, Vector2.zero, Vector2.zero, new Vector2(0.5f, 0.5f));
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = rt.offsetMax = Vector2.zero;
            return rt;
        }

        static void Fill(RectTransform rt, float padding = 0f)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.offsetMin = new Vector2(padding, padding);
            rt.offsetMax = new Vector2(-padding, -padding);
        }

        static Image Img(RectTransform rt, Color color, bool blockClicks)
        {
            var img = rt.gameObject.AddComponent<Image>();
            img.color = color;
            img.raycastTarget = blockClicks;
            return img;
        }

        static TextMeshProUGUI Txt(Transform parent, string name, string text, float size, TextAlignmentOptions align, Color color)
        {
            var rt = Rect(name, parent, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(300f, 40f), new Vector2(0.5f, 0.5f));
            var t = rt.gameObject.AddComponent<TextMeshProUGUI>();
            t.text = text;
            t.fontSize = size;
            t.alignment = align;
            t.color = color;
            t.raycastTarget = false;
            return t;
        }

        /// <summary>Put a rect at the top-left corner of its parent, at this offset and size.</summary>
        static void Place(RectTransform rt, Vector2 position, Vector2 size)
        {
            rt.anchorMin = rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 1f);
            rt.anchoredPosition = position;
            rt.sizeDelta = size;
        }

        /// <summary>A background with a Filled image on top. Returns the fill.</summary>
        static Image Bar(Transform parent, string name, Vector2 position, Vector2 size, Color color, bool centered = false)
        {
            var bg = centered
                ? Rect(name, parent, new Vector2(0.5f, 0.5f), position, size, new Vector2(0.5f, 0.5f))
                : Rect(name, parent, new Vector2(0f, 1f), position, size, new Vector2(0f, 1f));
            var back = Img(bg, new Color(0f, 0f, 0f, 0.6f), false);
            back.sprite = sprite;
            back.type = Image.Type.Sliced;

            var fillRt = Rect("Fill", bg, Vector2.zero, Vector2.zero, Vector2.zero);
            Fill(fillRt, 2f);
            var fill = Img(fillRt, color, false);
            fill.sprite = sprite;
            fill.type = Image.Type.Filled;
            fill.fillMethod = Image.FillMethod.Horizontal;
            fill.fillOrigin = (int)Image.OriginHorizontal.Left;
            return fill;
        }

        static void Line(RectTransform parent, string name, Vector2 size, float angle, Color color)
        {
            var rt = Rect(name, parent, new Vector2(0.5f, 0.5f), Vector2.zero, size, new Vector2(0.5f, 0.5f));
            rt.localRotation = Quaternion.Euler(0f, 0f, angle);
            Img(rt, color, false);
        }

        static Button MakeButton(RectTransform parent, string name, string label, Vector2 position)
        {
            var rt = Rect(name, parent, new Vector2(0.5f, 0.5f), position, new Vector2(280f, 64f), new Vector2(0.5f, 0.5f));
            var img = Img(rt, Color.white, true);
            img.sprite = sprite;
            img.type = Image.Type.Sliced;
            var button = rt.gameObject.AddComponent<Button>();
            var t = Txt(rt, "Label", label, 28, TextAlignmentOptions.Center, new Color(0.1f, 0.1f, 0.1f));
            Fill(t.rectTransform);
            return button;
        }

        static void EnsureEventSystem()
        {
            if (Object.FindAnyObjectByType<EventSystem>()) return;
            var go = new GameObject("EventSystem", typeof(EventSystem));
#if ENABLE_INPUT_SYSTEM
            go.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
#else
            go.AddComponent<StandaloneInputModule>();
#endif
            Undo.RegisterCreatedObjectUndo(go, "Build GameplayKit UI");
        }
    }
}
