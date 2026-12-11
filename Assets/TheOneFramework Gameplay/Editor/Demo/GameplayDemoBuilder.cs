using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using static TheOneFramework.Gameplay.EditorTools.DemoSceneBuilder;

namespace TheOneFramework.Gameplay.EditorTools
{
    /// <summary>
    /// Builds the three demo scenes of TheOneFramework Gameplay: Parkour, Stealth Library and Zombie Arena.
    /// They are already in the package (Demos/Scenes); use this to build them again after changing the code.
    /// Every scene starts as a normal framework scene, so it works like the scenes students make.
    /// </summary>
    public static class GameplayDemoBuilder
    {
        private const string DemosFolder = "Assets/TheOneFramework Gameplay/Demos";
        private const string ScenesFolder = DemosFolder + "/Scenes";
        private const string DialogueFolder = DemosFolder + "/Dialogue";
        private const string TemplateScene = "Assets/TheOneFramework/Templates/StoryScene.unity";
        private const string ArmatureModel = "Assets/StarterAssets/Runtime/ThirdPersonController/Character/Models/Armature.fbx";

        private static readonly Color ZombieGreen = new Color(0.45f, 0.70f, 0.35f);
        private static readonly Color GuardNavy = new Color(0.25f, 0.30f, 0.65f);
        private static readonly Color Wood = new Color(0.55f, 0.38f, 0.22f);
        private static readonly Color Shelf = new Color(0.35f, 0.24f, 0.15f);
        private static readonly Color Lava = new Color(1f, 0.35f, 0.05f);
        private static readonly Color WallRunBlue = new Color(0.25f, 0.6f, 1f);
        private static readonly Color Steel = new Color(0.75f, 0.78f, 0.82f);

        [MenuItem("TheOneFramework/Advanced/Gameplay/Rebuild Demo Scenes")]
        public static void BuildAll()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            BuildParkour();
            BuildStealth();
            BuildZombies();
            EditorSceneManager.OpenScene(ScenesFolder + "/Parkour.unity");
        }

        // ================================================================== parkour

        public static void BuildParkour()
        {
            Transform root = NewScene("Parkour", "ParkourStart", 1.05f, out GameObject player);
            SetUpPlayer(player, combat: false, throwing: false);

            // Lava under everything: land on it and you go back to the last checkpoint.
            GameObject lava = Box("Lava (KillZone)", new Vector3(0f, 0.05f, 60f), new Vector3(40f, 0.1f, 140f), Lava, root);
            lava.AddComponent<KillZone>();

            Box("Start", new Vector3(0f, 0.5f, 0f), new Vector3(8f, 1f, 8f), Ground, root);
            Label("Parkour", new Vector3(0f, 6.5f, 12f), 1.2f, root);
            Label("Don't touch the lava!", new Vector3(0f, 2.8f, 4f), 0.5f, root);

            // 1. Jumps
            Label("Space: jump", new Vector3(0f, 3f, 6f), 0.4f, root);
            Box("Jump 1", new Vector3(0f, 0.5f, 7f), new Vector3(3f, 1f, 3f), Platform, root);
            Box("Jump 2", new Vector3(1.5f, 1f, 11f), new Vector3(3f, 2f, 3f), Platform, root);
            Box("Jump 3", new Vector3(-1f, 1.5f, 15f), new Vector3(3f, 3f, 3f), Platform, root);

            // 2. Double jump over a wide gap
            Label("Press Space again in the air: double jump", new Vector3(0f, 5f, 19f), 0.4f, root);
            Box("Far Platform", new Vector3(0f, 1.5f, 23f), new Vector3(5f, 3f, 5f), Platform, root);
            MakeCheckpoint("Checkpoint 1", new Vector3(0f, 3.05f, 23f), root, "Double jump");

            // 3. Moving platform and crumbling platforms
            GameObject mover = Box("Moving Platform", new Vector3(0f, 2.75f, 28f), new Vector3(3f, 0.5f, 3f), Moving, root);
            MovingPlatform mp = mover.AddComponent<MovingPlatform>();
            mp.waypoints = new[] { Point("Moving Platform - End", new Vector3(0f, 2.75f, 37f), root) };
            mp.speed = 2.5f;
            mp.waitAtEachPoint = 1f;
            Label("Ride the platform", new Vector3(0f, 5f, 27f), 0.4f, root);
            for (int i = 0; i < 3; i++)
            {
                GameObject c = Box("Crumbling Platform " + (i + 1), new Vector3(0f, 2.75f, 41f + i * 3f), new Vector3(2f, 0.5f, 2f), Crumble, root);
                CrumblingPlatform cp = c.AddComponent<CrumblingPlatform>();
                cp.timeBeforeCrumble = 0.5f;
                cp.respawnTime = 2.5f;
            }
            Label("Orange falls: keep moving", new Vector3(0f, 4.8f, 41f), 0.4f, root);

            // 4. Jump pad up to a ledge
            Box("Pad Island", new Vector3(0f, 1.5f, 52f), new Vector3(6f, 3f, 6f), Platform, root);
            MakeCheckpoint("Checkpoint 2", new Vector3(-1.5f, 3.05f, 50.5f), root, "Jump pad");
            GameObject pad = Box("Jump Pad", new Vector3(0f, 3.05f, 53.5f), new Vector3(2f, 0.1f, 2f), JumpPadColor, root);
            MakeTallTrigger(pad, 1f);
            JumpPad jp = pad.AddComponent<JumpPad>();
            jp.launchHeight = 5f;
            jp.forwardBoost = 4f;
            Label("Jump pad: hold forward", new Vector3(0f, 5f, 51f), 0.4f, root);
            Box("High Ledge", new Vector3(0f, 3.5f, 60f), new Vector3(6f, 7f, 6f), Platform, root);

            // 5. Climb a wall: grab the yellow edge
            Box("Climbing Wall (Climbable)", new Vector3(0f, 6f, 64.5f), new Vector3(6f, 5f, 3f), Cover, root).AddComponent<Climbable>();
            Label("Jump at the yellow edge to grab it, Space to climb up", new Vector3(0f, 9.5f, 62f), 0.35f, root);
            MakeCheckpoint("Checkpoint 3", new Vector3(0f, 8.55f, 65f), root, "Up the wall");

            // 6. Wall run across a gap along a blue wall
            Box("Wall Run Wall (WallRunSurface)", new Vector3(3.25f, 9f, 74f), new Vector3(0.5f, 6f, 12f), WallRunBlue, root).AddComponent<WallRunSurface>();
            Label("Run, jump towards the blue wall and keep pressing W: wall run", new Vector3(0f, 12f, 66.5f), 0.35f, root);
            Label("Space while wall running: wall jump", new Vector3(0f, 11.3f, 66.5f), 0.3f, root);
            Box("After Wall Run", new Vector3(0f, 4f, 83.5f), new Vector3(6f, 8f, 9f), Platform, root);

            // 7. Ladder down and up again
            MakeCheckpoint("Checkpoint 4", new Vector3(0f, 8.05f, 84f), root, "Wall run");
            Box("Ladder Tower", new Vector3(0f, 6f, 94f), new Vector3(4f, 12f, 4f), Wall, root);
            MakeLadder("Ladder", new Vector3(0f, 8f, 91.6f), Vector3.forward, 4f, root);
            Box("Ladder Bridge", new Vector3(0f, 7.75f, 90f), new Vector3(2f, 0.5f, 4f), Platform, root);
            Label("Walk into the ladder, W / S to climb", new Vector3(0f, 11f, 88f), 0.35f, root);

            // 8. Vault over low walls and roll under a bar
            Box("Top Run", new Vector3(0f, 11.75f, 104f), new Vector3(6f, 0.5f, 16f), Platform, root);
            Box("Low Wall (Climbable)", new Vector3(0f, 12.6f, 100f), new Vector3(6f, 1.2f, 0.6f), Cover, root).AddComponent<Climbable>();
            Label("Space at a yellow low wall: vault over it", new Vector3(0f, 14.5f, 98f), 0.35f, root);
            Box("Low Bar", new Vector3(0f, 13.5f, 106f), new Vector3(6f, 0.3f, 0.6f), Hazard, root);
            Box("Low Bar Post L", new Vector3(-2.85f, 12.75f, 106f), new Vector3(0.3f, 1.5f, 0.3f), Wall, root);
            Box("Low Bar Post R", new Vector3(2.85f, 12.75f, 106f), new Vector3(0.3f, 1.5f, 0.3f), Wall, root);
            Label("V: roll under the bar (or crouch)", new Vector3(0f, 14.5f, 104f), 0.35f, root);

            // 9. Goal
            GameObject goal = Box("Goal", new Vector3(0f, 12.05f, 111f), new Vector3(3f, 0.1f, 3f), GoalGold, root);
            MakeTallTrigger(goal, 2f);
            goal.AddComponent<GoalZone>().message = "Parkour complete!";
            Label("Finish!", new Vector3(0f, 14.5f, 111f), 0.8f, root);

            FinishScene("Parkour", null);
        }

        // ================================================================== stealth

        public static void BuildStealth()
        {
            Transform root = NewScene("Stealth Library", "StealthStart", 0.15f, out GameObject player);
            SetUpPlayer(player, combat: false, throwing: true, wallRun: false);

            // The library: a closed room with an exit at the far end.
            Box("Floor", new Vector3(0f, 0.05f, 16f), new Vector3(24f, 0.1f, 36f), Wood, root);
            Box("Wall Left", new Vector3(-12.25f, 2f, 16f), new Vector3(0.5f, 4f, 36f), Wall, root);
            Box("Wall Right", new Vector3(12.25f, 2f, 16f), new Vector3(0.5f, 4f, 36f), Wall, root);
            Box("Wall Back", new Vector3(0f, 2f, -2.25f), new Vector3(24f, 4f, 0.5f), Wall, root);
            Box("Wall Front L", new Vector3(-7f, 2f, 34.25f), new Vector3(10f, 4f, 0.5f), Wall, root);
            Box("Wall Front R", new Vector3(7f, 2f, 34.25f), new Vector3(10f, 4f, 0.5f), Wall, root);
            Label("Stealth Library", new Vector3(0f, 3.6f, 5f), 0.7f, root);
            Label("Ctrl: crouch and sneak. Crouch under a table to crawl: nobody sees you there.", new Vector3(0f, 2.4f, 3f), 0.3f, root);

            // Bookshelves: tall blocks that hide you from view.
            for (int row = 0; row < 3; row++)
            {
                float z = 9f + row * 8f;
                Box("Bookshelf " + (row + 1) + "A", new Vector3(-7f, 1.5f, z), new Vector3(6f, 3f, 1f), Shelf, root);
                Box("Bookshelf " + (row + 1) + "B", new Vector3(7f, 1.5f, z), new Vector3(6f, 3f, 1f), Shelf, root);
            }

            // Reading tables: too low to crouch under, so you crawl. Guards can't see you underneath.
            MakeTable("Table 1", new Vector3(0f, 0f, 9f), root);
            MakeTable("Table 2", new Vector3(-7f, 0f, 13f), root);
            MakeTable("Table 3", new Vector3(7f, 0f, 21f), root);
            MakeTable("Table 4", new Vector3(0f, 0f, 25f), root);
            MakeTable("Table 5", new Vector3(-4f, 0f, 29.5f), root);

            // The librarian: patrols the middle aisle and looks around.
            GameObject librarian = MakeGuard("Librarian", new Vector3(0f, 1f, 17f), root,
                new Vector3(-9.5f, 1f, 17f), new Vector3(9.5f, 1f, 17f));
            GuardAI ai = librarian.GetComponent<GuardAI>();
            ai.viewDistance = 9f;
            ai.viewAngle = 70f;
            GameObject guard2 = MakeGuard("Second Librarian", new Vector3(9.5f, 1f, 29f), root,
                new Vector3(9.5f, 1f, 29f), new Vector3(-9.5f, 1f, 31f), new Vector3(0f, 1f, 30f));
            guard2.GetComponent<GuardAI>().viewDistance = 7f;
            Label("Q: throw a rock to distract the librarian", new Vector3(0f, 3f, 12.5f), 0.3f, root);

            MakeCheckpoint("Checkpoint - Middle", new Vector3(-10.5f, 0.1f, 21f), root, "Halfway");

            // The way out.
            GameObject goal = Box("Exit", new Vector3(0f, 0.1f, 35f), new Vector3(4f, 0.1f, 1.5f), GoalGold, root);
            MakeTallTrigger(goal, 3f);
            goal.AddComponent<GoalZone>().message = "You sneaked out of the library!";
            Label("Exit", new Vector3(0f, 3.4f, 34f), 0.6f, root);

            FinishScene("Stealth Library", null);
        }

        // ================================================================== zombies

        public static void BuildZombies()
        {
            Transform root = NewScene("Zombie Arena", "ZombieStart", 0.15f, out GameObject player);
            SetUpPlayer(player, combat: false, throwing: false, wallRun: false);

            Box("Arena Floor", new Vector3(0f, 0.05f, 14f), new Vector3(30f, 0.1f, 34f), Ground, root);
            Box("Wall Left", new Vector3(-15.25f, 1.5f, 14f), new Vector3(0.5f, 3f, 34f), Wall, root);
            Box("Wall Right", new Vector3(15.25f, 1.5f, 14f), new Vector3(0.5f, 3f, 34f), Wall, root);
            Box("Wall Back", new Vector3(0f, 1.5f, -3.25f), new Vector3(30f, 3f, 0.5f), Wall, root);
            Box("Wall Front L", new Vector3(-8.5f, 1.5f, 31.25f), new Vector3(13f, 3f, 0.5f), Wall, root);
            Box("Wall Front R", new Vector3(8.5f, 1.5f, 31.25f), new Vector3(13f, 3f, 0.5f), Wall, root);
            Box("Crate 1", new Vector3(-6f, 0.75f, 14f), new Vector3(1.5f, 1.5f, 1.5f), CrateBrown, root);
            Box("Crate 2", new Vector3(5f, 0.75f, 19f), new Vector3(3f, 1.5f, 1.5f), CrateBrown, root);
            Box("Crate 3", new Vector3(7f, 0.75f, 8f), new Vector3(1.5f, 1.5f, 1.5f), CrateBrown, root);
            Label("Zombie Arena", new Vector3(0f, 4.5f, 12f), 0.9f, root);

            // The sword on a stand: hold E to pick it up.
            Box("Sword Stand", new Vector3(0f, 0.5f, 4f), new Vector3(1f, 1f, 1f), Wall, root);
            GameObject sword = MakeSword(new Vector3(0f, 1.6f, 4f), root);
            Label("Hold E: pick up the sword. Left mouse: attack", new Vector3(0f, 2.8f, 4f), 0.3f, root);

            // Zombies: they wander, smell you from a distance and come for you.
            GroupDefeatedEvent group = new GameObject("All Zombies Defeated").AddComponent<GroupDefeatedEvent>();
            group.transform.SetParent(root, true);
            Vector3[] spots = { new Vector3(-8f, 1f, 18f), new Vector3(8f, 1f, 22f), new Vector3(0f, 1f, 24f), new Vector3(-10f, 1f, 26f), new Vector3(10f, 1f, 12f) };
            Health[] zombies = new Health[spots.Length];
            for (int i = 0; i < spots.Length; i++) zombies[i] = MakeZombie("Zombie " + (i + 1), spots[i], root);
            group.targets = new System.Collections.Generic.List<Health>(zombies);

            // Health pickups
            GameObject heart = AssetDatabase.LoadAssetAtPath<GameObject>(Folder + "/Health Pickup.prefab");
            if (heart)
            {
                PlaceCopy(heart, new Vector3(-12f, 0.6f, 6f), root);
                PlaceCopy(heart, new Vector3(12f, 0.6f, 28f), root);
            }

            // The gate opens when every zombie is down.
            GameObject gate = Box("Gate", new Vector3(0f, 1.5f, 31.25f), new Vector3(4f, 3f, 0.5f), Hazard, root);
            MovingPlatform gateMove = gate.AddComponent<MovingPlatform>();
            gateMove.waypoints = new[] { Point("Gate - Open", new Vector3(0f, -1.6f, 31.25f), root) };
            gateMove.mode = MovingPlatform.LoopMode.Once;
            gateMove.startActive = false;
            UnityEditor.Events.UnityEventTools.AddPersistentListener(group.onAllDefeated, gateMove.Activate);
            GameObject goal = Box("Goal", new Vector3(0f, 0.1f, 33f), new Vector3(4f, 0.1f, 2f), GoalGold, root);
            MakeTallTrigger(goal, 3f);
            goal.AddComponent<GoalZone>().message = "You survived the zombies!";
            Label("The gate opens when all zombies are down", new Vector3(0f, 3.6f, 30.5f), 0.35f, root);

            FinishScene("Zombie Arena", group, bakeNavMesh: true);
        }

        // ================================================================== pieces

        private static void MakeTable(string name, Vector3 position, Transform root)
        {
            Transform table = new GameObject(name).transform;
            table.position = position;
            table.SetParent(root, true);
            Box("Top", position + new Vector3(0f, 0.85f, 0f), new Vector3(3f, 0.1f, 1.6f), Wood, table);
            foreach (Vector2 c in new[] { new Vector2(-1.35f, -0.65f), new Vector2(1.35f, -0.65f), new Vector2(-1.35f, 0.65f), new Vector2(1.35f, 0.65f) })
            {
                Box("Leg", position + new Vector3(c.x, 0.4f, c.y), new Vector3(0.12f, 0.8f, 0.12f), Wood, table);
            }
        }

        private static void MakeLadder(string name, Vector3 foot, Vector3 facing, float height, Transform root)
        {
            GameObject ladderGo = new GameObject(name);
            ladderGo.transform.SetPositionAndRotation(foot, Quaternion.LookRotation(facing));
            ladderGo.transform.SetParent(root, true);
            Ladder ladder = ladderGo.AddComponent<Ladder>();
            ladder.height = height;
            BoxCollider grab = ladderGo.AddComponent<BoxCollider>();
            grab.isTrigger = true;
            grab.center = new Vector3(0f, height * 0.5f, 0.2f);
            grab.size = new Vector3(1f, height, 1f);
            GameObject rails = Primitive(PrimitiveType.Cube, "Ladder Rails", Vector3.zero, Vector3.one, CrateBrown, ladderGo.transform, keepCollider: false);
            rails.transform.localPosition = new Vector3(0f, height * 0.5f, 0.35f);
            rails.transform.localRotation = Quaternion.identity;
            rails.transform.localScale = new Vector3(0.8f, height, 0.1f);
        }

        private static GameObject MakeSword(Vector3 position, Transform root)
        {
            GameObject sword = new GameObject("Sword");
            sword.transform.position = position;
            sword.transform.SetParent(root, true);
            GameObject blade = Primitive(PrimitiveType.Cube, "Blade", Vector3.zero, Vector3.one, Steel, sword.transform, keepCollider: false);
            blade.transform.localPosition = new Vector3(0f, 0.45f, 0f);
            blade.transform.localScale = new Vector3(0.08f, 0.8f, 0.02f);
            GameObject guard = Primitive(PrimitiveType.Cube, "Guard", Vector3.zero, Vector3.one, GoalGold, sword.transform, keepCollider: false);
            guard.transform.localPosition = new Vector3(0f, 0.05f, 0f);
            guard.transform.localScale = new Vector3(0.3f, 0.05f, 0.06f);
            GameObject grip = Primitive(PrimitiveType.Cube, "Grip", Vector3.zero, Vector3.one, Dark, sword.transform, keepCollider: false);
            grip.transform.localPosition = new Vector3(0f, -0.1f, 0f);
            grip.transform.localScale = new Vector3(0.05f, 0.25f, 0.05f);
            BoxCollider touch = sword.AddComponent<BoxCollider>();
            touch.isTrigger = true;
            touch.size = new Vector3(1f, 1.2f, 1f);
            touch.center = new Vector3(0f, 0.2f, 0f);

            // Picking it up works like every framework object: hold E near it.
            sword.AddComponent<SwordPickup>();
            sword.AddComponent<ProximityTrigger>();
            return sword;
        }

        private static GameObject MakeGuard(string name, Vector3 position, Transform root, params Vector3[] patrol)
        {
            GameObject g = MakeHumanoid(name, position, GuardNavy, GameplayAnimatorBuilder.GuardControllerPath, root);
            GuardAI ai = g.AddComponent<GuardAI>();
            Transform[] points = new Transform[patrol.Length];
            for (int i = 0; i < patrol.Length; i++) points[i] = Point(name + " - Patrol " + (i + 1), patrol[i], root);
            ai.patrolPoints = points;
            ai.catchAction = GuardAI.CatchAction.KillPlayer;
            ai.eyeHeight = 0.7f;
            g.AddComponent<VisionCone>();
            Health health = g.AddComponent<Health>();
            health.faction = Faction.Enemy;
            health.maxHealth = 3;
            g.AddComponent<CharacterAnimator>();
            return g;
        }

        private static Health MakeZombie(string name, Vector3 position, Transform root)
        {
            GameObject z = MakeHumanoid(name, position, ZombieGreen, GameplayAnimatorBuilder.ZombieControllerPath, root);
            MeleeEnemy enemy = z.AddComponent<MeleeEnemy>(); // also adds AgentMover, MeleeAttack and Health
            MeleeAttack attack = z.GetComponent<MeleeAttack>();
            Health health = z.GetComponent<Health>();
            attack.readPlayerInput = false;
            attack.comboLength = 1;
            attack.damage = 1;
            attack.knockback = 6f;
            attack.windup = 0.5f;
            attack.recovery = 0.5f;
            enemy.aggroRange = 9f;
            enemy.chaseSpeed = 2.2f;
            enemy.wanderSpeed = 0.8f;
            health.faction = Faction.Enemy;
            health.maxHealth = 4;
            health.destroyOnDeath = true;
            health.destroyDelay = 2.5f; // time for the death animation
            z.AddComponent<DamageFlash>();
            z.AddComponent<CharacterAnimator>();
            return health;
        }

        /// <summary>An enemy body: a capsule collider (pivot in the middle) with the Starter Assets character inside.</summary>
        private static GameObject MakeHumanoid(string name, Vector3 position, Color tint, string controllerPath, Transform root)
        {
            GameObject body = new GameObject(name);
            body.transform.position = position;
            body.transform.SetParent(root, true);
            CapsuleCollider capsule = body.AddComponent<CapsuleCollider>();
            capsule.height = 1.8f;
            capsule.radius = 0.35f;
            capsule.center = new Vector3(0f, -0.1f, 0f);
            UnityEngine.AI.NavMeshAgent agent = body.AddComponent<UnityEngine.AI.NavMeshAgent>();
            agent.baseOffset = 1f;
            agent.radius = 0.35f;
            agent.height = 1.8f;

            GameObject modelAsset = AssetDatabase.LoadAssetAtPath<GameObject>(ArmatureModel);
            if (modelAsset)
            {
                GameObject model = (GameObject)PrefabUtility.InstantiatePrefab(modelAsset);
                PrefabUtility.UnpackPrefabInstance(model, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
                model.name = "Model";
                model.transform.SetParent(body.transform, false);
                model.transform.localPosition = new Vector3(0f, -1f, 0f);
                Animator animator = model.GetComponent<Animator>();
                if (!animator) animator = model.AddComponent<Animator>();
                animator.runtimeAnimatorController = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(controllerPath);
                animator.applyRootMotion = false;
                foreach (Renderer r in model.GetComponentsInChildren<Renderer>())
                {
                    Material[] mats = r.sharedMaterials;
                    for (int i = 0; i < mats.Length; i++) mats[i] = Tinted(mats[i], tint);
                    r.sharedMaterials = mats;
                }
            }
            return body;
        }

        private static Material Tinted(Material source, Color tint)
        {
            if (!source) return source;
            string path = Folder + "/Materials/" + source.name + " " + ColorUtility.ToHtmlStringRGB(tint) + ".mat";
            Material m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m) return m;
            m = new Material(source);
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", m.GetColor("_BaseColor") * tint);
            if (m.HasProperty("_Color")) m.SetColor("_Color", m.GetColor("_Color") * tint);
            AssetDatabase.CreateAsset(m, path);
            return m;
        }

        private static void PlaceCopy(GameObject prefab, Vector3 position, Transform root)
        {
            GameObject copy = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            copy.transform.position = position;
            copy.transform.SetParent(root, true);
        }

        // ================================================================== scene setup

        private static Transform NewScene(string sceneName, string startNode, float startHeight, out GameObject player)
        {
            EnsureFolder("Assets/TheOneFramework Gameplay", "Demos");
            EnsureFolder(DemosFolder, "Scenes");
            PrepareAssets();
            MakeRockPrefab("Rock", -1);
            MakeHeartPrefab("Health Pickup", -1);
            CreateDialogue();

            string path = ScenesFolder + "/" + sceneName + ".unity";
            if (File.Exists(path))
            {
                // Overwrite the file but keep its .meta, so the scene keeps its GUID (Build Settings, links).
                File.Copy(TemplateScene, path, true);
                AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            }
            else
            {
                AssetDatabase.CopyAsset(TemplateScene, path);
            }
            Scene scene = EditorSceneManager.OpenScene(path);

            // Our own dialogue: a short introduction for each demo.
            Object yarnProject = AssetDatabase.LoadMainAssetAtPath(DialogueFolder + "/GameplayDemos.yarnproject");
            System.Type runnerType = System.Type.GetType("Yarn.Unity.DialogueRunner, YarnSpinner.Unity");
            foreach (Object runner in Object.FindObjectsByType(runnerType, FindObjectsInactive.Include))
            {
                SerializedObject so = new SerializedObject(runner);
                so.FindProperty("yarnProject").objectReferenceValue = yarnProject;
                SerializedProperty start = so.FindProperty("startNode");
                if (start != null) start.stringValue = startNode;
                SerializedProperty auto = so.FindProperty("autoStart") ?? so.FindProperty("startAutomatically");
                if (auto != null) auto.boolValue = true;
                so.ApplyModifiedPropertiesWithoutUndo();
            }

            // The template's ground is in the way of the level: our levels bring their own floors.
            GameObject environment = GameObject.Find("Environment");
            Transform terrain = environment ? environment.transform.Find("Terrain") : null;
            if (terrain) terrain.position += Vector3.down * 0.5f;

            SpawnPoint spawn = Object.FindAnyObjectByType<SpawnPoint>();
            if (spawn) spawn.transform.SetPositionAndRotation(new Vector3(0f, startHeight, 0f), Quaternion.identity);
            player = StarterAssetsTools.FindCharacter();
            if (player) player.transform.SetPositionAndRotation(new Vector3(0f, startHeight, 0f), Quaternion.identity);

            GameObject interactables = GameObject.Find("Interactables");
            Transform root = new GameObject("Level").transform;
            if (interactables) root.SetParent(interactables.transform, false);
            levelRoot = null;
            return root;
        }

        private static void SetUpPlayer(GameObject player, bool combat, bool throwing, bool wallRun = true)
        {
            if (!player) return;
            Rigidbody rock = AssetDatabase.LoadAssetAtPath<Rigidbody>(Folder + "/Rock.prefab");
            StarterAssetsTools.SetUpCharacter(player, rock);
            PlayerAbilities abilities = player.GetComponent<PlayerAbilities>();
            abilities.combat = combat;
            abilities.throwing = throwing;
            abilities.wallRun = wallRun;
            EditorUtility.SetDirty(abilities);
        }

        private static void FinishScene(string sceneName, GroupDefeatedEvent group, bool bakeNavMesh = false)
        {
            ExampleUIBuilder.Build(group);

            if (bakeNavMesh)
            {
                GameObject level = GameObject.Find("Level");
                Unity.AI.Navigation.NavMeshSurface surface = level.AddComponent<Unity.AI.Navigation.NavMeshSurface>();
                surface.collectObjects = Unity.AI.Navigation.CollectObjects.Children;
                surface.useGeometry = UnityEngine.AI.NavMeshCollectGeometry.PhysicsColliders;
                surface.BuildNavMesh();
                string navPath = ScenesFolder + "/" + sceneName + " NavMesh.asset";
                UnityEngine.AI.NavMeshData existing = AssetDatabase.LoadAssetAtPath<UnityEngine.AI.NavMeshData>(navPath);
                if (existing)
                {
                    // Keep the asset (and its GUID): copy the new NavMesh into it.
                    EditorUtility.CopySerialized(surface.navMeshData, existing);
                    surface.navMeshData = existing;
                    EditorUtility.SetDirty(existing);
                }
                else
                {
                    AssetDatabase.CreateAsset(surface.navMeshData, navPath);
                }
            }

            Scene scene = SceneManager.GetActiveScene();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
        }

        private static void CreateDialogue()
        {
            EnsureFolder(DemosFolder, "Dialogue");
            string projectPath = DialogueFolder + "/GameplayDemos.yarnproject";
            string scriptPath = DialogueFolder + "/GameplayDemos.yarn";
            if (File.Exists(projectPath)) return;
            File.WriteAllText(projectPath,
                "{\n  \"projectFileVersion\": 2,\n  \"sourceFiles\": [\"*.yarn\"],\n  \"excludeFiles\": [],\n" +
                "  \"localisation\": {},\n  \"baseLanguage\": \"en\",\n  \"compilerOptions\": {}\n}\n");
            File.WriteAllText(scriptPath,
                "title: ParkourStart\n---\n" +
                "Welcome to the parkour course!\n" +
                "Jump, climb and run along the walls to reach the finish. Don't touch the lava.\n" +
                "<<objective \"Reach the finish\">>\n===\n\n" +
                "title: StealthStart\n---\n" +
                "The library is closed, but you are still inside.\n" +
                "Sneak past the librarians to the exit. If they see you, you have to start again.\n" +
                "<<objective \"Sneak out of the library\">>\n===\n\n" +
                "title: ZombieStart\n---\n" +
                "Zombies! Take the sword and defeat them all to open the gate.\n" +
                "<<objective \"Take the sword\">>\n===\n");
            AssetDatabase.ImportAsset(scriptPath, ImportAssetOptions.ForceSynchronousImport);
            AssetDatabase.ImportAsset(projectPath, ImportAssetOptions.ForceSynchronousImport);
        }
    }
}
