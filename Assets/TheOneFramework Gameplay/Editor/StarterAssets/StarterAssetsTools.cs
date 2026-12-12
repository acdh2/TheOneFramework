using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using TheOneFramework.Gameplay;

namespace TheOneFramework.Gameplay.EditorTools
{
    /// <summary>
    /// Menu: Tools > GameplayKit > Starter Assets
    ///  - Set Up Third Person Character: adds Health, crouch, melee combat, stealth, respawn and rock throwing.
    ///  - Add Shooting to Third Person Character: a Shooter (gun) with a bullet prefab and a crosshair.
    ///  - Add Move Animations…: puts your crouch/attack clips into a copy of the character's Animator.
    ///  - Build Demo Level Around Third Person Character: the GameplayKit demo level, played with this character.
    /// Works by type name, so it compiles even if Starter Assets isn't in the project.
    /// </summary>
    public static class StarterAssetsTools
    {
        const string Title = "TheOneFramework Gameplay";

        const string Controls =
            "WASD move · Mouse look · Space jump (again in the air: double jump)\n" +
            "Shift sprint · Ctrl/C crouch · Ctrl/C while running slide (air: dash)\n" +
            "Jump at a yellow ledge to grab it · walk into ladders to climb\n" +
            "Left mouse / J attack (combo) · Q throw rock (aim with the camera)\n" +
            "With a Shooter: F shoot at the crosshair · R reload\n" +
            "H hide this help · Esc free the mouse";

        // ================================================================== menu items

        [MenuItem("TheOneFramework/Gameplay/Set Up Player", false, 0)]
        static void SetUpMenu()
        {
            var character = FindCharacter();
            if (!character) { NotFoundDialog(); return; }

            DemoSceneBuilder.PrepareAssets();
            Rigidbody rock = DemoSceneBuilder.MakeRockPrefab("Rock", -1);
            SetUpCharacter(character, rock);
            EditorSceneManager.MarkSceneDirty(character.scene);
            Selection.activeGameObject = character;

            EditorUtility.DisplayDialog(Title,
                "'" + character.name + "' can now:\n" +
                "• crouch (Ctrl / C) and attack (Left mouse / J)\n" +
                "• double jump, slide (Ctrl while running) and air dash (Ctrl in the air)\n" +
                "• grab and climb yellow (Climbable) ledges, and climb Ladders\n" +
                "• throw rocks (Q), and be seen and heard by guards.\n\n" +
                "• crawl under low things, and run along blue (WallRunSurface) walls.\n\n" +
                "Switch mechanics on and off with the checkboxes on Player Abilities.", "OK");
        }

        [MenuItem("TheOneFramework/Gameplay/Add Shooting to Player", false, 20)]
        static void AddShootingMenu()
        {
            var character = FindCharacter();
            if (!character) { NotFoundDialog(); return; }

            int choice = EditorUtility.DisplayDialogComplex(Title,
                "Which button should shoot?\n\n" +
                "• Left mouse: shooting replaces the melee attack (MeleeAttack gets switched off).\n" +
                "• F key: keep melee on left mouse, shoot with F.\n\n" +
                "Either way you aim with the crosshair in the middle of the screen and reload with R.",
                "Left mouse", "Cancel", "F key");
            if (choice == 1) return;
            bool leftMouse = choice == 0;

            DemoSceneBuilder.PrepareAssets();
            Projectile bullet = DemoSceneBuilder.MakeBulletPrefab("Bullet", -1);
            AddShooter(character, bullet, leftMouse);
            EditorSceneManager.MarkSceneDirty(character.scene);
            Selection.activeGameObject = character;

            EditorUtility.DisplayDialog(Title,
                "'" + character.name + "' has a Shooter now (" + (leftMouse ? "left mouse" : "F") + " to shoot, R to reload).\n\n" +
                "Try the settings on the Shooter component: Automatic + Fire Rate 10 for a machine gun, " +
                "Projectiles Per Shot 6 + Spread 6 for a shotgun, Noise 0 for a silencer.\n\n" +
                "Shoot and Reload animations: TheOneFramework > Advanced > Gameplay > Use Your Own Move Animations…", "OK");
        }

        public static Shooter AddShooter(GameObject go, Projectile bulletPrefab, bool useAttackButton)
        {
            var shooter = GetOrAdd<Shooter>(go);
            Undo.RecordObject(shooter, "Add shooting");
            shooter.readPlayerInput = true;
            shooter.useAttackButton = useAttackButton;
            if (!shooter.projectilePrefab) shooter.projectilePrefab = bulletPrefab;
            shooter.animator = go.GetComponent<Animator>();
            shooter.fromRightHand = true;
            shooter.muzzleOffset = new Vector3(0f, 1.4f, 0.5f); // used if there's no humanoid hand
            PrefabUtility.RecordPrefabInstancePropertyModifications(shooter);

            var melee = go.GetComponent<MeleeAttack>();
            if (melee && useAttackButton)
            {
                Undo.RecordObject(melee, "Add shooting");
                melee.enabled = false;
                PrefabUtility.RecordPrefabInstancePropertyModifications(melee);
            }
            return shooter;
        }

        [MenuItem("TheOneFramework/Advanced/Gameplay/Use Your Own Move Animations…")]
        static void OpenAnimationWindow()
        {
            var w = EditorWindow.GetWindow<StarterAssetsAnimationWindow>(true, "Move Animations");
            w.character = FindCharacter();
            w.minSize = new Vector2(440f, 560f);
        }

        [MenuItem("TheOneFramework/Gameplay/Demos/Build Mixed Demo Level Here", false, 40)]
        static void BuildDemo()
        {
            var character = FindCharacter();
            if (!character) { NotFoundDialog(); return; }

            // The level is always built on the ground where the player starts the game (the spawn point,
            // or the character), facing the same way. The player isn't moved.

            // Replace a demo level built earlier
            var oldLevel = GameObject.Find("Gameplay Demo Level");
            var oldHud = GameObject.Find("Demo HUD"); // from older versions of the kit
            if ((oldLevel || oldHud) && EditorUtility.DisplayDialog(Title,
                    "There's already a demo level in this scene. Remove it first?", "Remove the old one", "Keep both"))
            {
                if (oldLevel) Undo.DestroyObjectImmediate(oldLevel);
                if (oldHud) Undo.DestroyObjectImmediate(oldHud);
            }

            // Find the start spot BEFORE building, so the ground check can't hit the new level itself
            Transform start = FindStartPoint(character);
            Quaternion facing = Quaternion.Euler(0f, start.eulerAngles.y, 0f);
            Vector3 feet = GroundBelow(start.position, character);

            DemoSceneBuilder.PrepareAssets();
            Rigidbody rock = DemoSceneBuilder.MakeRockPrefab("Rock", -1);
            GameObject heart = DemoSceneBuilder.MakeHeartPrefab("Health Pickup", -1);
            Projectile bullet = DemoSceneBuilder.MakeBulletPrefab("Bullet", -1);

            Transform level = DemoSceneBuilder.BuildLevel(heart, bullet, "Crouch (Ctrl / C) to sneak", out GroupDefeatedEvent arena);
            DemoSceneBuilder.BuildAgilityCourse(level);
            Undo.RegisterCreatedObjectUndo(level.gameObject, "Build GameplayKit demo");

            // The level's start point is at (0, 0, -5) in the level, and the course runs forward (+Z) from there
            Vector3 levelStart = new Vector3(0f, 0f, -5f);
            level.SetPositionAndRotation(feet - facing * levelStart, facing);

            SetUpCharacter(character, rock);

            // UI: an example Canvas students can restyle. A Canvas built before is KEPT (it may be redesigned).
            bool keptUI = GameObject.Find(ExampleUIBuilder.CanvasName);
            if (!keptUI) ExampleUIBuilder.Build(arena, Controls);
            foreach (var counter in Object.FindObjectsByType<EnemiesRemainingUI>(FindObjectsInactive.Include))
                if (!counter.group) { Undo.RecordObject(counter, "Build GameplayKit demo"); counter.group = arena; }
            var objective = Object.FindAnyObjectByType<ObjectiveUI>(FindObjectsInactive.Include);
            if (objective)
                UnityEventTools.AddStringPersistentListener(arena.onAllDefeated, objective.Set, "Take the lift up to the goal");

            EditorSceneManager.MarkSceneDirty(character.scene);
            Selection.activeGameObject = character;
            EditorUtility.DisplayDialog(Title,
                "Done! Press Play to try it. Save the scene to keep it.\n\n" +
                (keptUI ? "Your existing '" + ExampleUIBuilder.CanvasName + "' was kept. Delete it and build again for a fresh one.\n\n"
                        : "The UI is in '" + ExampleUIBuilder.CanvasName + "': restyle, move or replace every piece.\n\n") +
                "Want a gun? TheOneFramework > Gameplay > Add Shooting to Player.", "OK");
        }

        /// <summary>
        /// Where the player really starts the game: a spawn point if the project uses one
        /// (the SpawnPoint with Start Here), otherwise the character.
        /// </summary>
        static Transform FindStartPoint(GameObject character)
        {
            SpawnPoint start = SpawnPoint.FindStartPoint(null);
            return start != null ? start.transform : character.transform;
        }

        /// <summary>The ground under a point (terrain, floor), ignoring the character and triggers.</summary>
        static Vector3 GroundBelow(Vector3 point, GameObject character)
        {
            var hits = Physics.RaycastAll(point + Vector3.up * 3f, Vector3.down, 200f, ~0, QueryTriggerInteraction.Ignore);
            float best = float.MaxValue;
            Vector3 ground = point;
            foreach (var h in hits)
            {
                if (h.collider.transform.IsChildOf(character.transform)) continue;
                if (h.distance < best) { best = h.distance; ground = h.point; }
            }
            return ground + Vector3.up * 0.02f; // just above the ground, so the floors don't flicker
        }

        // ================================================================== set up

        /// <summary>The selected object if it has a ThirdPersonController, otherwise the first one in the scene.</summary>
        public static GameObject FindCharacter()
        {
            var selected = Selection.activeGameObject;
            if (selected && HasThirdPersonController(selected)) return selected;
            foreach (var mb in Object.FindObjectsByType<MonoBehaviour>())
                if (mb && GameplayCharacter.IsThirdPersonController(mb.GetType())) return mb.gameObject;
            return null;
        }

        static bool HasThirdPersonController(GameObject go)
        {
            foreach (var mb in go.GetComponents<MonoBehaviour>())
                if (mb && GameplayCharacter.IsThirdPersonController(mb.GetType())) return true;
            return false;
        }

        // Snappier Starter Assets settings: quicker turns and speed changes, a faster jump of about the
        // same length, and jumping again right after landing.
        static void MakeControllerAgile(GameObject go)
        {
            foreach (var mb in go.GetComponents<MonoBehaviour>())
            {
                if (!mb || !GameplayCharacter.IsThirdPersonController(mb.GetType())) continue;
                var so = new SerializedObject(mb);
                SetFloat(so, "JumpTimeout", 0.05f);
                SetFloat(so, "Gravity", -20f);
                SetFloat(so, "JumpHeight", 1.4f);
                SetFloat(so, "SpeedChangeRate", 15f);
                SetFloat(so, "RotationSmoothTime", 0.08f);
                so.ApplyModifiedProperties();
            }
        }

        static void SetFloat(SerializedObject so, string name, float value)
        {
            SerializedProperty p = so.FindProperty(name);
            if (p != null && p.propertyType == SerializedPropertyType.Float) p.floatValue = value;
        }

        public static void SetUpCharacter(GameObject go, Rigidbody rockPrefab)
        {
            var health = GetOrAdd<Health>(go);
            Undo.RecordObject(health, "Set up character");
            health.faction = Faction.Player;
            health.maxHealth = 5;
            health.invulnerabilityTime = 0.8f;
            PrefabUtility.RecordPrefabInstancePropertyModifications(health);

            GetOrAdd<GameplayCharacter>(go);
            MakeControllerAgile(go);
            GetOrAdd<PlayerRespawn>(go);
            GetOrAdd<StealthPlayer>(go);


            bool newAttack = !go.GetComponent<MeleeAttack>();
            var melee = GetOrAdd<MeleeAttack>(go);
            if (newAttack)
            {
                Undo.RecordObject(melee, "Set up character");
                melee.readPlayerInput = true;
                melee.animator = go.GetComponent<Animator>();
                melee.height = 1f;      // the Starter Assets character's pivot is at its feet
                melee.range = 1f;
                melee.radius = 0.8f;
                melee.windup = 0.2f;    // tune to the moment your attack animation hits
                PrefabUtility.RecordPrefabInstancePropertyModifications(melee);
            }

            if (rockPrefab)
            {
                var thrower = GetOrAdd<Thrower>(go);
                Undo.RecordObject(thrower, "Set up character");
                if (!thrower.throwablePrefab) thrower.throwablePrefab = rockPrefab;
                thrower.ammo = 5;
                thrower.spawnOffset = new Vector3(0f, 1.3f, 0.6f);
                PrefabUtility.RecordPrefabInstancePropertyModifications(thrower);
            }

            GetOrAdd<DamageFlash>(go);

            // Agile moves – each one is optional, remove the components you don't want
            GetOrAdd<JumpAssist>(go);
            GetOrAdd<Slide>(go);
            GetOrAdd<DodgeRoll>(go);
            GetOrAdd<AirDash>(go);
            GetOrAdd<LedgeClimb>(go);
            GetOrAdd<LadderClimber>(go);
            GetOrAdd<WallRun>(go);

            // Hit and death animations
            bool newAnimator = !go.GetComponent<CharacterAnimator>();
            var characterAnimator = GetOrAdd<CharacterAnimator>(go);
            if (newAnimator)
            {
                Undo.RecordObject(characterAnimator, "Set up character");
                characterAnimator.driveSpeed = false; // the Starter Assets controller sets Speed itself
                PrefabUtility.RecordPrefabInstancePropertyModifications(characterAnimator);
            }

            // The Animator with all the gameplay animations (crouch, crawl, climb, wall run, attacks…)
            var animator = go.GetComponent<Animator>();
            var controller = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(GameplayAnimatorBuilder.PlayerControllerPath);
            if (animator && controller)
            {
                Undo.RecordObject(animator, "Set up character");
                animator.runtimeAnimatorController = controller;
                PrefabUtility.RecordPrefabInstancePropertyModifications(animator);
            }

            // One place to switch mechanics on and off, right at the top of the Inspector
            bool newAbilities = !go.GetComponent<PlayerAbilities>();
            var abilities = GetOrAdd<PlayerAbilities>(go);
            if (newAbilities)
            {
                for (int i = 0; i < 40; i++)
                {
                    if (!UnityEditorInternal.ComponentUtility.MoveComponentUp(abilities)) break;
                }
            }
        }

        static T GetOrAdd<T>(GameObject go) where T : Component
        {
            var c = go.GetComponent<T>();
            return c ? c : Undo.AddComponent<T>(go);
        }

        static void NotFoundDialog()
        {
            EditorUtility.DisplayDialog(Title,
                "No Starter Assets third person character (an object with ThirdPersonController or a modified copy of it, usually 'PlayerArmature') in the open scene.\n\n" +
                "Open the Starter Assets Playground scene, or drag the PlayerArmature prefab, PlayerFollowCamera and MainCamera prefabs into your scene.", "OK");
        }
    }
}
