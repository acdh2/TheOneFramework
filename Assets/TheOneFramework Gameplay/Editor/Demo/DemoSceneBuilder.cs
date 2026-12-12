using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using Unity.Scripting.LifecycleManagement;

namespace TheOneFramework.Gameplay.EditorTools
{
    /// <summary>
    /// Builds the GameplayKit demo level out of primitives:
    ///   Start  →  1. Platforming course  →  2. Stealth courtyard  →  3. Combat arena  →  Goal
    /// plus an agility course for the Starter Assets moves.
    ///
    /// Used by Tools > GameplayKit > Starter Assets > Build Demo Level Around Third Person Character.
    /// Materials and prefabs are saved in Assets/GameplayKitDemo.
    ///
    /// Reading this file is also a good way to see how to set up each component from code.
    /// </summary>
    [NoAutoStaticsCleanup]
    public static class DemoSceneBuilder
    {
        internal const string Folder = "Assets/TheOneFramework Gameplay/Demos/Assets";

        internal static Material baseMaterial;
        internal static Dictionary<string, Material> materials;
        internal static Font labelFont;

        // ------------------------------------------------------------------ colours
        internal static readonly Color Ground = new Color(0.55f, 0.57f, 0.60f);
        internal static readonly Color Platform = new Color(0.35f, 0.60f, 0.90f);
        internal static readonly Color Moving = new Color(0.30f, 0.85f, 0.85f);
        internal static readonly Color Crumble = new Color(0.90f, 0.60f, 0.25f);
        internal static readonly Color Pad = new Color(0.30f, 0.90f, 0.30f);          // activated checkpoints
        internal static readonly Color JumpPadColor = new Color(1.00f, 0.25f, 0.85f); // magenta: nothing else uses it
        internal static readonly Color Hazard = new Color(0.90f, 0.15f, 0.15f);
        internal static readonly Color CheckpointGrey = new Color(0.65f, 0.65f, 0.65f);
        internal static readonly Color Wall = new Color(0.40f, 0.42f, 0.45f);
        internal static readonly Color Cover = new Color(0.50f, 0.45f, 0.40f);
        internal static readonly Color Bush = new Color(0.20f, 0.55f, 0.20f);
        internal static readonly Color GuardBlue = new Color(0.20f, 0.25f, 0.60f);
        internal static readonly Color CameraBlack = new Color(0.15f, 0.15f, 0.15f);
        internal static readonly Color EnemyRed = new Color(0.70f, 0.20f, 0.20f);
        internal static readonly Color CrateBrown = new Color(0.60f, 0.42f, 0.20f);
        internal static readonly Color GoalGold = new Color(1.00f, 0.85f, 0.10f);
        internal static readonly Color RockGrey = new Color(0.40f, 0.40f, 0.40f);
        internal static readonly Color HeartPink = new Color(1.00f, 0.30f, 0.40f);
        internal static readonly Color Dark = new Color(0.10f, 0.10f, 0.12f);
        internal static readonly Color ShooterPurple = new Color(0.50f, 0.20f, 0.65f);
        internal static readonly Color BulletYellow = new Color(1.00f, 0.90f, 0.30f);
        internal static readonly Color AmmoGreen = new Color(0.35f, 0.75f, 0.30f);

        // ================================================================== building blocks
        // Public so the Starter Assets tools can build the level around their character.

        /// <summary>Folders, the project's default material, and the label font. Call before building.</summary>
        public static void PrepareAssets()
        {
            EnsureFolder("Assets/TheOneFramework Gameplay", "Demos");
            EnsureFolder("Assets/TheOneFramework Gameplay/Demos", "Assets");
            EnsureFolder(Folder, "Materials");

            // Use whatever default material this project uses (Built-in or URP), just recoloured
            var temp = GameObject.CreatePrimitive(PrimitiveType.Cube);
            baseMaterial = temp.GetComponent<Renderer>().sharedMaterial;
            Object.DestroyImmediate(temp);
            materials = new Dictionary<string, Material>();
            labelFont = LoadBuiltinFont();
        }

        /// <summary>Builds the whole level (no player, no camera) under one root object at the origin.</summary>
        public static Transform BuildLevel(GameObject heartPrefab, Projectile bulletPrefab, string sneakHint, out GroupDefeatedEvent arena)
        {
            levelRoot = new GameObject("Gameplay Demo Level").transform;
            sneakHintText = sneakHint;
            BuildStart();
            BuildPlatforming();
            BuildStealth();
            arena = BuildCombat(heartPrefab, bulletPrefab);
            BuildKillZone();
            Transform root = levelRoot;
            levelRoot = null;
            return root;
        }

        /// <summary>
        /// A small parkour area left of the start, for characters with the Starter Assets moves:
        /// mantle a low wall, roll under a low roof, grab a ledge, climb a ladder, double jump + air dash a gap.
        /// Build it into a level root that is still at the origin.
        /// </summary>
        public static void BuildAgilityCourse(Transform levelRootAtOrigin)
        {
            levelRoot = levelRootAtOrigin;
            var root = Group("4 - Agility Course");
            const float face = -90f; // labels readable when walking towards -X

            Box("Agility Floor", new Vector3(-27f, -0.5f, 0f), new Vector3(34f, 1f, 20f), Ground, root);
            Label("<- Agility course: try the moves", new Vector3(-8.5f, 2.4f, 0f), 0.5f, root);

            // 1. Low wall: mantle
            Box("Low Wall (mantle, Climbable)", new Vector3(-14f, 0.6f, 0f), new Vector3(1f, 1.2f, 6f), Cover, root)
                .AddComponent<Climbable>();
            Label("Jump at a yellow low wall to climb onto it", new Vector3(-12f, 2.4f, 0f), 0.35f, root, face);

            // 2. Low roof: roll or crouch under
            Box("Low Roof", new Vector3(-18.5f, 1.5f, 0f), new Vector3(3f, 0.5f, 6f), Wall, root);
            Box("Low Roof Side A", new Vector3(-18.5f, 0.6f, 3.25f), new Vector3(3f, 1.2f, 0.5f), Wall, root);
            Box("Low Roof Side B", new Vector3(-18.5f, 0.6f, -3.25f), new Vector3(3f, 1.2f, 0.5f), Wall, root);
            Label("Slide (run + Ctrl) or crouch under", new Vector3(-16.5f, 2.4f, 0f), 0.35f, root, face);

            // 3. Tall wall with a ledge, and the platform on top of it
            // half of it is climbable (yellow), the other half isn't (grey) – shimmying stops where the yellow ends
            Box("Ledge Wall (Climbable)", new Vector3(-23f, 1.25f, -1.5f), new Vector3(1f, 2.5f, 3f), Platform, root)
                .AddComponent<Climbable>();
            Box("Ledge Wall (not climbable)", new Vector3(-23f, 1.25f, 1.5f), new Vector3(1f, 2.5f, 3f), Wall, root);
            Label("Grey: can't grab", new Vector3(-22f, 3.0f, 1.5f), 0.3f, root, face);
            Box("Top Platform", new Vector3(-26f, 2.25f, 0f), new Vector3(5f, 0.5f, 6f), Platform, root);
            Box("Top Platform Support", new Vector3(-26f, 1f, 0f), new Vector3(5f, 2f, 6f), Wall, root);
            Label("Jump at the YELLOW ledge to grab it. Space: climb up", new Vector3(-21f, 3.6f, 0f), 0.35f, root, face);
            MakeCheckpoint("Checkpoint - Agility Top", new Vector3(-26f, 2.55f, -1.5f), root, "Agility course");
            Zone<ObjectiveZone>("Objective - Agility", new Vector3(-9.5f, 1.5f, 0f), new Vector3(2f, 3f, 10f), root)
                .objective = "Agility course: try every move";

            // 4. Ladder up the side of the platform (another way up)
            var ladderGo = new GameObject("Ladder");
            ladderGo.transform.SetPositionAndRotation(new Vector3(-26f, 0f, 3.6f), Quaternion.LookRotation(Vector3.back));
            ladderGo.transform.SetParent(root, true);
            var ladder = ladderGo.AddComponent<Ladder>();
            ladder.height = 2.5f;
            var grab = ladderGo.AddComponent<BoxCollider>();
            grab.isTrigger = true;
            grab.center = new Vector3(0f, 1.25f, 0.2f);
            grab.size = new Vector3(1f, 2.5f, 1f);
            Primitive(PrimitiveType.Cube, "Ladder Rails", new Vector3(-26f, 1.25f, 3.05f), new Vector3(0.8f, 2.5f, 0.1f), CrateBrown, ladderGo.transform, keepCollider: false);
            Label("Ladder: walk into it, W / S to climb", new Vector3(-26f, 3.3f, 4.5f), 0.3f, root, face);

            // 5. Wide gap: double jump + air dash
            Box("Far Platform", new Vector3(-39.5f, 2.25f, 0f), new Vector3(5f, 0.5f, 6f), Moving, root);
            Label("Gap: jump, jump again in the air, then dash (V)", new Vector3(-31f, 4.2f, 0f), 0.35f, root, face);
            Label("Made it!", new Vector3(-39.5f, 4f, 0f), 0.5f, root, face);

            levelRoot = null;
        }

        internal static Transform levelRoot;
        static string sneakHintText = "Crouch to sneak";

        // ================================================================== start area

        internal static void BuildStart()
        {
            var root = Group("0 - Start");
            Box("Start Floor", new Vector3(0f, -0.5f, 0f), new Vector3(20f, 1f, 20f), Ground, root);
            MakeCheckpoint("Checkpoint - Start", new Vector3(0f, 0.05f, -5f), root, "Start");
            Zone<ObjectiveZone>("Objective - Start", new Vector3(0f, 1.5f, -5f), new Vector3(6f, 3f, 6f), root)
                .objective = "Cross the platforming course ahead";
            Label("Gameplay demo", new Vector3(0f, 3.2f, 4f), 1.4f, root);
            Label("1. Platforming  -  jump, double jump, ride, don't fall", new Vector3(0f, 2.2f, 8f), 0.7f, root);
        }

        // ================================================================== 1. platforming

        internal static void BuildPlatforming()
        {
            var root = Group("1 - Platforming");

            // Lava under the whole course: a SOLID KillZone – land on it and you respawn at the last checkpoint.
            // The whole course is lifted 1 m at the end, so the lava ends up just ABOVE the ground
            // (a terrain or floor under the level would otherwise hide it).
            var lava = Box("Lava (KillZone)", new Vector3(0f, -1.05f, 36f), new Vector3(14f, 0.3f, 50f), Hazard, root);
            lava.AddComponent<KillZone>();
            Label("Don't fall in the lava!", new Vector3(0f, 1.6f, 11f), 0.4f, root);

            Box("Step 1", new Vector3(0f, -0.25f, 13.5f), new Vector3(3f, 0.5f, 3f), Platform, root);
            Box("Step 2 (higher)", new Vector3(0f, 0.75f, 18.5f), new Vector3(3f, 0.5f, 3f), Platform, root);

            // Moving platform across a long gap
            var mover = Box("Moving Platform", new Vector3(0f, 0.75f, 23.5f), new Vector3(3f, 0.5f, 3f), Moving, root);
            var mp = mover.AddComponent<MovingPlatform>();
            mp.waypoints = new[] { Point("Moving Platform - End", new Vector3(0f, 0.75f, 31.5f), root) };
            mp.speed = 2.5f;
            mp.waitAtEachPoint = 1f;
            Label("Ride me", new Vector3(0f, 3.4f, 22f), 0.5f, root);

            Box("Landing", new Vector3(0f, 0.75f, 35f), new Vector3(4f, 0.5f, 3f), Platform, root);

            // Crumbling bridge
            for (int i = 0; i < 3; i++)
            {
                var c = Box("Crumbling Platform " + (i + 1), new Vector3(0f, 0.75f, 39f + i * 3f), new Vector3(2f, 0.5f, 2f), Crumble, root);
                var cp = c.AddComponent<CrumblingPlatform>();
                cp.timeBeforeCrumble = 0.5f;
                cp.respawnTime = 2.5f;
            }
            Label("Don't stop on the orange ones", new Vector3(0f, 2.8f, 37f), 0.5f, root);

            Box("Jump Pad Island", new Vector3(0f, 0.75f, 50f), new Vector3(6f, 0.5f, 6f), Platform, root);
            MakeCheckpoint("Checkpoint - Island", new Vector3(-1.5f, 1.05f, 48.5f), root, "Jump pad island");

            // Jump pad up to a high ledge
            var pad = Box("Jump Pad", new Vector3(0f, 1.05f, 51.5f), new Vector3(2f, 0.1f, 2f), JumpPadColor, root);
            MakeTallTrigger(pad, 1f);
            var jp = pad.AddComponent<JumpPad>();
            Zone<PromptZone>("Prompt - Jump Pad", new Vector3(0f, 2f, 51.5f), new Vector3(2.4f, 2f, 2.4f), root)
                .prompt = "Hold forward while you fly up";
            jp.launchHeight = 6f;
            jp.forwardBoost = 4f;
            Label("Jump pad: hold forward", new Vector3(0f, 2.8f, 49f), 0.5f, root);

            Box("High Ledge", new Vector3(0f, 4.5f, 57f), new Vector3(6f, 1f, 6f), Platform, root);

            // Moving saw blade (DamageZone + MovingPlatform)
            var saw = Box("Saw (DamageZone)", new Vector3(-2.5f, 5.4f, 57.5f), new Vector3(0.8f, 0.8f, 0.8f), Hazard, root);
            saw.transform.rotation = Quaternion.Euler(0f, 45f, 0f);
            saw.GetComponent<Collider>().isTrigger = true;
            var sawMove = saw.AddComponent<MovingPlatform>();
            sawMove.waypoints = new[] { Point("Saw - End", new Vector3(2.5f, 5.4f, 57.5f), root) };
            sawMove.speed = 2.5f;
            sawMove.waitAtEachPoint = 0.2f;
            var dz = saw.AddComponent<DamageZone>();
            dz.damage = 1;
            dz.knockback = 8f;
            Label("Time it right", new Vector3(0f, 7.2f, 56f), 0.5f, root);

            // Lift the course 1 m: the first step is a small jump up from the start floor,
            // and there's room for the lava between the ground and the platforms
            root.position += Vector3.up * 1f;
        }

        // ================================================================== 2. stealth

        internal static void BuildStealth()
        {
            var root = Group("2 - Stealth");

            Box("Courtyard Floor", new Vector3(0f, -0.5f, 78f), new Vector3(30f, 1f, 36f), Ground, root);
            Box("Wall - Front", new Vector3(0f, 1.5f, 60.25f), new Vector3(30f, 3f, 0.5f), Wall, root);
            Box("Wall - Left", new Vector3(-15.25f, 1.5f, 78f), new Vector3(0.5f, 3f, 36f), Wall, root);
            Box("Wall - Right", new Vector3(15.25f, 1.5f, 78f), new Vector3(0.5f, 3f, 36f), Wall, root);
            Box("Wall - Back Left", new Vector3(-8.5f, 1.5f, 96.25f), new Vector3(13f, 3f, 0.5f), Wall, root);
            Box("Wall - Back Right", new Vector3(8.5f, 1.5f, 96.25f), new Vector3(13f, 3f, 0.5f), Wall, root);

            MakeCheckpoint("Checkpoint - Courtyard", new Vector3(0f, 0.05f, 63f), root, "Courtyard");
            Zone<ObjectiveZone>("Objective - Stealth", new Vector3(0f, 1.5f, 62f), new Vector3(28f, 3f, 2f), root)
                .objective = "Reach the gate at the far end without being seen";
            Label("2. Stealth  -  reach the gate unseen", new Vector3(0f, 3.4f, 66f), 0.7f, root);
            Label(sneakHintText + " & hide in bushes. Q throws a rock to distract. Hit guards from behind for a takedown.",
                  new Vector3(0f, 2.6f, 66f), 0.35f, root);

            // Cover
            Box("Cover 1", new Vector3(-6f, 1f, 68f), new Vector3(4f, 2f, 1f), Cover, root);
            Box("Cover 2", new Vector3(6f, 1f, 75.5f), new Vector3(4f, 2f, 1f), Cover, root);
            Box("Cover 3", new Vector3(-3f, 1f, 84f), new Vector3(1f, 2f, 4f), Cover, root);
            Box("Cover 4", new Vector3(6f, 1f, 92f), new Vector3(4f, 2f, 1f), Cover, root);

            // Bushes (hiding spots)
            MakeBush("Bush 1", new Vector3(-12f, 0.5f, 70f), new Vector3(3f, 1f, 4f), root);
            MakeBush("Bush 2", new Vector3(12f, 0.5f, 84f), new Vector3(3f, 1f, 4f), root);
            MakeBush("Bush 3", new Vector3(-11f, 0.5f, 92f), new Vector3(3f, 1f, 3f), root);

            // Guard 1: walks left-right across the courtyard
            MakeGuard("Guard 1", new Vector3(-10f, 1f, 72f), 90f, root,
                new Vector3(-10f, 1f, 72f), new Vector3(10f, 1f, 72f));

            // Guard 2: walks a square around the middle
            MakeGuard("Guard 2", new Vector3(-8f, 1f, 80f), 90f, root,
                new Vector3(-8f, 1f, 80f), new Vector3(8f, 1f, 80f), new Vector3(8f, 1f, 88f), new Vector3(-8f, 1f, 88f));

            // Security camera: stationary guard that calls the others
            var cam = Box("Security Camera", new Vector3(12f, 2.6f, 94f), new Vector3(0.6f, 0.4f, 0.8f), CameraBlack, root);
            cam.transform.rotation = Quaternion.Euler(0f, 225f, 0f);
            // no collider on the lens, or it would block the camera's own line of sight
            var lens = Primitive(PrimitiveType.Cube, "Camera Lens", cam.transform.position + cam.transform.forward * 0.45f,
                                 new Vector3(0.3f, 0.3f, 0.15f), Hazard, cam.transform, keepCollider: false);
            lens.transform.rotation = cam.transform.rotation;
            var camAI = cam.AddComponent<GuardAI>();
            camAI.stationary = true;
            camAI.eyeHeight = 0f;
            camAI.viewDistance = 14f;
            camAI.viewAngle = 50f;
            camAI.lookAroundAngle = 50f;
            camAI.lookAroundPeriod = 6f;
            camAI.timeToSpot = 1f;
            camAI.catchAction = GuardAI.CatchAction.EventOnly;
            camAI.alertOthersRadius = 40f;
            camAI.hearingMultiplier = 0f; // cameras are deaf
            cam.AddComponent<VisionCone>();
            Label("Camera: alerts all guards", cam.transform.position + new Vector3(0f, 1f, 0f), 0.35f, root);
        }

        internal static void MakeGuard(string name, Vector3 position, float yaw, Transform root, params Vector3[] patrol)
        {
            var g = Primitive(PrimitiveType.Capsule, name, position, Vector3.one, GuardBlue, root, keepCollider: true);
            g.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            Nose(g.transform);

            var ai = g.AddComponent<GuardAI>();
            var points = new Transform[patrol.Length];
            for (int i = 0; i < patrol.Length; i++) points[i] = Point(name + " - Patrol " + (i + 1), patrol[i], root);
            ai.patrolPoints = points;
            ai.viewDistance = 9f;
            ai.viewAngle = 80f;
            ai.catchAction = GuardAI.CatchAction.KillPlayer;

            g.AddComponent<VisionCone>();

            var health = g.AddComponent<Health>();
            health.faction = Faction.Enemy;
            health.maxHealth = 3;
            health.destroyOnDeath = true;
            health.destroyDelay = 0.15f;
            g.AddComponent<DamageFlash>();
        }

        internal static void MakeBush(string name, Vector3 position, Vector3 size, Transform root)
        {
            var bush = Box(name, position, size, Bush, root);
            bush.GetComponent<Collider>().isTrigger = true;
            bush.AddComponent<HidingSpot>().requireCrouch = true;
        }

        // ================================================================== 3. combat

        internal static GroupDefeatedEvent BuildCombat(GameObject heartPrefab, Projectile bulletPrefab)
        {
            var root = Group("3 - Combat");

            Box("Arena Floor", new Vector3(0f, -0.5f, 112f), new Vector3(24f, 1f, 32f), Ground, root);
            Box("Arena Wall - Left", new Vector3(-12.25f, 1.5f, 112f), new Vector3(0.5f, 3f, 32f), Wall, root);
            Box("Arena Wall - Right", new Vector3(12.25f, 1.5f, 112f), new Vector3(0.5f, 3f, 32f), Wall, root);
            Box("Arena Wall - Back", new Vector3(0f, 1.5f, 128.25f), new Vector3(24f, 3f, 0.5f), Wall, root);

            MakeCheckpoint("Checkpoint - Arena", new Vector3(0f, 0.05f, 99.5f), root, "Arena");
            Zone<ObjectiveZone>("Objective - Arena", new Vector3(0f, 1.5f, 99.5f), new Vector3(22f, 3f, 2f), root)
                .objective = "Defeat every enemy to power the lift";
            Label("3. Combat  -  defeat every enemy to power the lift", new Vector3(0f, 3.4f, 102f), 0.7f, root);
            Label("Click 3x for a combo. Enemies glow red before they swing: step back!", new Vector3(0f, 2.6f, 102f), 0.35f, root);

            // Breakable crates that drop health
            Vector3[] crates = { new Vector3(-9f, 0.5f, 104f), new Vector3(9f, 0.5f, 104f), new Vector3(9f, 0.5f, 124f) };
            for (int i = 0; i < crates.Length; i++)
            {
                var crate = Box("Breakable Crate " + (i + 1), crates[i], Vector3.one, CrateBrown, root);
                var h = crate.AddComponent<Health>();
                h.faction = Faction.Neutral;
                h.maxHealth = 1;
                h.destroyOnDeath = true;
                h.spawnOnDeath = heartPrefab;
                crate.AddComponent<DamageFlash>();
            }

            // Enemies
            var group = new GameObject("Arena Enemies (GroupDefeatedEvent)").AddComponent<GroupDefeatedEvent>();
            group.transform.SetParent(root, false);
            Vector3[] spots = { new Vector3(-5f, 1f, 112f), new Vector3(5f, 1f, 112f), new Vector3(0f, 1f, 120f) };
            for (int i = 0; i < spots.Length; i++)
                group.targets.Add(MakeEnemy("Enemy " + (i + 1), spots[i], root, heavy: i == 2));

            // A ranged enemy on a raised platform, and some ammo (useful once the player has a Shooter)
            Box("Sniper Platform", new Vector3(-8f, 0.75f, 122f), new Vector3(4f, 1.5f, 4f), Wall, root);
            if (bulletPrefab) group.targets.Add(MakeRangedEnemy("Enemy 4 (ranged)", new Vector3(-8f, 2.5f, 122f), root, bulletPrefab));
            var ammo = Primitive(PrimitiveType.Cube, "Ammo Pickup", new Vector3(9f, 0.5f, 116f), new Vector3(0.5f, 0.3f, 0.7f), AmmoGreen, root, keepCollider: true);
            ammo.GetComponent<Collider>().isTrigger = true;
            ammo.AddComponent<AmmoPickup>().amount = 24;

            // Lift to the goal, switched on when all enemies are defeated
            var lift = Box("Lift (activated by GroupDefeatedEvent)", new Vector3(0f, 0.2f, 124f), new Vector3(3f, 0.4f, 3f), Moving, root);
            var liftMove = lift.AddComponent<MovingPlatform>();
            liftMove.waypoints = new[] { Point("Lift - Top", new Vector3(0f, 5.8f, 124f), root) };
            liftMove.startActive = false;
            liftMove.speed = 2f;
            liftMove.waitAtEachPoint = 2f;
            UnityEventTools.AddPersistentListener(group.onAllDefeated, liftMove.Activate);

            Box("Goal Platform", new Vector3(0f, 5.75f, 128.5f), new Vector3(6f, 0.5f, 5f), Platform, root);
            var goal = Box("Goal", new Vector3(0f, 6.05f, 129f), new Vector3(3f, 0.1f, 3f), GoalGold, root);
            MakeTallTrigger(goal, 2f);
            goal.AddComponent<GoalZone>().message = "Level complete!";
            Label("GOAL", new Vector3(0f, 8f, 130f), 0.8f, root);

            return group;
        }

        internal static Health MakeRangedEnemy(string name, Vector3 position, Transform root, Projectile bulletPrefab)
        {
            var e = Primitive(PrimitiveType.Capsule, name, position, Vector3.one, ShooterPurple, root, keepCollider: true);
            e.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
            Nose(e.transform);

            var ranged = e.AddComponent<RangedEnemy>();   // also adds AgentMover, Shooter, Health
            var shooter = e.GetComponent<Shooter>();
            var health = e.GetComponent<Health>();

            shooter.readPlayerInput = false;
            shooter.showCrosshair = false;
            shooter.projectilePrefab = bulletPrefab;
            shooter.projectileSpeed = 16f;   // slow enough to dodge
            shooter.damage = 1;
            shooter.knockback = 4f;
            shooter.magazineSize = 3;
            shooter.reserveAmmo = -1;
            shooter.reloadTime = 1.5f;
            shooter.fromRightHand = false;
            shooter.muzzleOffset = new Vector3(0f, 0.4f, 0.6f); // capsule pivot is in the middle

            ranged.minDistance = 0f;   // it stays on its platform: never walks
            ranged.maxDistance = 16f;
            ranged.moveSpeed = 0f;
            ranged.aggroRange = 16f;

            health.faction = Faction.Enemy;
            health.maxHealth = 2;
            health.destroyOnDeath = true;
            health.destroyDelay = 0.15f;

            e.AddComponent<DamageFlash>();
            return health;
        }

        internal static Health MakeEnemy(string name, Vector3 position, Transform root, bool heavy)
        {
            if (heavy) position.y = 1.2f; // taller capsule: lift it so its feet are on the floor
            var e = Primitive(PrimitiveType.Capsule, name, position, heavy ? new Vector3(1.4f, 1.2f, 1.4f) : Vector3.one, EnemyRed, root, keepCollider: true);
            e.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
            Nose(e.transform);

            var enemy = e.AddComponent<MeleeEnemy>();   // also adds AgentMover, MeleeAttack, Health
            var attack = e.GetComponent<MeleeAttack>();
            var health = e.GetComponent<Health>();
            var mover = e.GetComponent<AgentMover>();

            attack.readPlayerInput = false;
            attack.comboLength = 1;
            attack.damage = 1;
            attack.knockback = 8f;
            attack.windup = 0.45f;
            attack.recovery = 0.4f;

            health.faction = Faction.Enemy;
            health.maxHealth = 3;
            health.destroyOnDeath = true;
            health.destroyDelay = 0.15f;

            if (heavy)
            {
                // A mini-boss: slower, tougher, hits harder, can't be interrupted
                health.maxHealth = 8;
                attack.damage = 2;
                attack.knockback = 14f;
                attack.windup = 0.7f;
                attack.range = 1.4f;
                attack.radius = 1.1f;
                enemy.hitStunTime = 0f;
                enemy.chaseSpeed = 2.5f;
                enemy.attackDistance = 2.3f;
                mover.knockbackDrag = 40f;
            }

            e.AddComponent<DamageFlash>();
            return health;
        }

        // ================================================================== misc pieces

        internal static void BuildKillZone()
        {
            var kz = Box("Kill Zone (falling)", new Vector3(0f, -10f, 60f), new Vector3(300f, 1f, 300f), Hazard, levelRoot);
            kz.GetComponent<Collider>().isTrigger = true;
            Object.DestroyImmediate(kz.GetComponent<MeshRenderer>());
            kz.AddComponent<KillZone>();
        }

        public static void MakeCheckpoint(string name, Vector3 position, Transform root, string displayName = "")
        {
            // A framework SpawnPoint (the player respawns here) with a pad that turns green.
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/TheOneFramework/Prefabs/SpawnPoint.prefab");
            GameObject spawn = prefab ? (GameObject)PrefabUtility.InstantiatePrefab(prefab) : new GameObject();
            spawn.name = name;
            spawn.transform.position = position + Vector3.up * 0.05f;
            if (root) spawn.transform.SetParent(root, true);
            var pad = Box(name + " - Pad", position, new Vector3(2.5f, 0.1f, 2.5f), CheckpointGrey, spawn.transform);
            Object.DestroyImmediate(pad.GetComponent<Collider>());
            if (!spawn.GetComponent<Collider>())
            {
                var box = spawn.AddComponent<BoxCollider>();
                box.isTrigger = true;
                box.size = new Vector3(2.5f, 2f, 2.5f);
                box.center = new Vector3(0f, 1f, 0f);
            }
            var c = spawn.AddComponent<Checkpoint>();
            c.indicator = pad.GetComponent<Renderer>();
            c.activeColor = Pad;
            c.displayName = displayName;
        }

        /// <summary>An invisible trigger box with a component (ObjectiveZone, PromptZone…).</summary>
        internal static T Zone<T>(string name, Vector3 center, Vector3 size, Transform root) where T : Component
        {
            var go = new GameObject(name);
            go.transform.position = center;
            go.transform.SetParent(root, true);
            var box = go.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.size = size;
            return go.AddComponent<T>();
        }

        /// <summary>layer = -1 keeps the default layer.</summary>
        public static Rigidbody MakeRockPrefab(string fileName, int layer)
        {
            var rock = Primitive(PrimitiveType.Sphere, "Rock", Vector3.zero, Vector3.one * 0.35f, RockGrey, null, keepCollider: true);
            var body = rock.AddComponent<Rigidbody>();
            body.mass = 0.5f;
            var noise = rock.AddComponent<NoiseMaker>();
            noise.noiseRadius = 12f;
            noise.destroyAfter = 4f;
            if (layer >= 0) rock.layer = layer;
            var prefab = PrefabUtility.SaveAsPrefabAsset(rock, Folder + "/" + fileName + ".prefab");
            Object.DestroyImmediate(rock);
            return prefab.GetComponent<Rigidbody>();
        }

        /// <summary>A small glowing bullet with a trail. layer = -1 keeps the default layer.</summary>
        public static Projectile MakeBulletPrefab(string fileName, int layer)
        {
            var bullet = Primitive(PrimitiveType.Sphere, "Bullet", Vector3.zero, Vector3.one * 0.15f, BulletYellow, null, keepCollider: false);
            bullet.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            var trail = bullet.AddComponent<TrailRenderer>();
            trail.time = 0.12f;
            trail.startWidth = 0.08f;
            trail.endWidth = 0f;
            trail.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            trail.sharedMaterial = bullet.GetComponent<Renderer>().sharedMaterial;

            bullet.AddComponent<Projectile>();
            if (layer >= 0) bullet.layer = layer;
            var prefab = PrefabUtility.SaveAsPrefabAsset(bullet, Folder + "/" + fileName + ".prefab");
            Object.DestroyImmediate(bullet);
            return prefab.GetComponent<Projectile>();
        }

        /// <summary>layer = -1 keeps the default layer.</summary>
        public static GameObject MakeHeartPrefab(string fileName, int layer)
        {
            var heart = Primitive(PrimitiveType.Cube, "Health Pickup", Vector3.zero, Vector3.one * 0.5f, HeartPink, null, keepCollider: true);
            heart.transform.rotation = Quaternion.Euler(45f, 0f, 45f);
            heart.GetComponent<Collider>().isTrigger = true;
            heart.AddComponent<HealthPickup>().amount = 2;
            if (layer >= 0) heart.layer = layer;
            var prefab = PrefabUtility.SaveAsPrefabAsset(heart, Folder + "/" + fileName + ".prefab");
            Object.DestroyImmediate(heart);
            return prefab;
        }

        // ================================================================== helpers

        internal static Transform Group(string name)
        {
            var t = new GameObject(name).transform;
            if (levelRoot) t.SetParent(levelRoot, false);
            return t;
        }

        internal static GameObject Box(string name, Vector3 position, Vector3 size, Color color, Transform parent)
            => Primitive(PrimitiveType.Cube, name, position, size, color, parent, keepCollider: true);

        internal static GameObject Primitive(PrimitiveType type, string name, Vector3 position, Vector3 scale, Color color, Transform parent, bool keepCollider)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;
            go.transform.position = position;
            go.transform.localScale = scale;
            if (parent) go.transform.SetParent(parent, true);
            go.GetComponent<Renderer>().sharedMaterial = Mat(color);
            if (!keepCollider) Object.DestroyImmediate(go.GetComponent<Collider>());
            return go;
        }

        /// <summary>A small dark block on the front, so you can see which way something faces.</summary>
        internal static void Nose(Transform body)
        {
            var nose = Primitive(PrimitiveType.Cube, "Nose", Vector3.zero, Vector3.one, Dark, null, keepCollider: false);
            nose.transform.SetParent(body, false);
            nose.transform.localPosition = new Vector3(0f, 0.5f, 0.45f);
            nose.transform.localRotation = Quaternion.identity;
            nose.transform.localScale = new Vector3(0.35f, 0.18f, 0.3f);
        }

        internal static Transform Point(string name, Vector3 position, Transform parent)
        {
            var t = new GameObject(name).transform;
            t.position = position;
            if (parent) t.SetParent(parent, true);
            return t;
        }

        /// <summary>Thin pads get a taller trigger so the player reliably touches it.</summary>
        internal static void MakeTallTrigger(GameObject pad, float metres)
        {
            var box = pad.GetComponent<BoxCollider>();
            box.isTrigger = true;
            float localHeight = metres / Mathf.Max(0.001f, pad.transform.lossyScale.y);
            box.size = new Vector3(1f, localHeight, 1f);
            box.center = new Vector3(0f, localHeight * 0.5f, 0f);
        }

        internal static void Label(string text, Vector3 position, float size, Transform parent, float yaw = 0f)
        {
            var go = new GameObject("Label - " + text);
            go.transform.SetPositionAndRotation(position, Quaternion.Euler(0f, yaw, 0f));
            if (parent) go.transform.SetParent(parent, true);

            var tm = go.AddComponent<TextMesh>();
            tm.text = text;
            tm.fontSize = 64;
            tm.characterSize = size * 0.1f;
            tm.anchor = TextAnchor.MiddleCenter;
            tm.alignment = TextAlignment.Center;
            tm.color = Color.white;
            if (labelFont)
            {
                tm.font = labelFont;
                go.GetComponent<MeshRenderer>().sharedMaterial = labelFont.material;
            }
        }

        internal static Font LoadBuiltinFont()
        {
#if UNITY_2022_2_OR_NEWER
            return Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
#else
            return Resources.GetBuiltinResource<Font>("Arial.ttf");
#endif
        }

        internal static Material Mat(Color color)
        {
            string name = "Demo " + ColorUtility.ToHtmlStringRGB(color);
            if (materials.TryGetValue(name, out Material m)) return m;

            string path = Folder + "/Materials/" + name + ".mat";
            m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m == null)
            {
                m = new Material(baseMaterial);
                AssetDatabase.CreateAsset(m, path);
            }
            m.color = color;
            EditorUtility.SetDirty(m);
            materials[name] = m;
            return m;
        }

        internal static void EnsureFolder(string parent, string child)
        {
            if (!AssetDatabase.IsValidFolder(parent + "/" + child)) AssetDatabase.CreateFolder(parent, child);
        }
    }
}
