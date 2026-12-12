using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace TheOneFramework.Gameplay.EditorTools
{
    /// <summary>
    /// Builds the Animator Controllers of TheOneFramework Gameplay from the clips in Animations/Clips:
    /// - Gameplay Player: the Starter Assets controller plus crouch, crawl, climb, ladder, wall run, attacks and more.
    /// - Zombie and Guard: simple controllers for enemies (walk/run on "Speed", attack, hit, death).
    /// The controllers are already in the package; use this after changing clips.
    /// </summary>
    public static class GameplayAnimatorBuilder
    {
        public const string Folder = "Assets/TheOneFramework Gameplay/Animations";
        public const string PlayerControllerPath = Folder + "/Gameplay Player.controller";
        public const string ZombieControllerPath = Folder + "/Zombie.controller";
        public const string GuardControllerPath = Folder + "/Guard.controller";
        private const string StarterController = "Assets/StarterAssets/Runtime/ThirdPersonController/Character/Animations/StarterAssetsThirdPerson.controller";

        [MenuItem("TheOneFramework/Advanced/Gameplay/Rebuild Animator Controllers")]
        public static void BuildAll()
        {
            BuildPlayer();
            BuildEnemy(ZombieControllerPath, "Zombie_Idle_Loop", "Zombie_Walk_Fwd_Loop", "Zombie_Run_Fwd_Loop", 1f, 3.5f,
                       "Zombie_Scratch", "Hit_Knockback", "Death02", null);
            BuildEnemy(GuardControllerPath, "Idle_Loop", "Walk_Loop", "Jog_Fwd_Loop", 1.5f, 4f,
                       "Punch_Cross", "Hit_Chest", "Death01", "Idle_LookAround_Loop");
            AssetDatabase.SaveAssets();
            Debug.Log("TheOneFramework Gameplay: Animator Controllers rebuilt in " + Folder);
        }

        // ------------------------------------------------------------------ player

        public static AnimatorController BuildPlayer()
        {
            // Start from a copy of the Starter Assets controller. Overwrite the file instead of replacing
            // the asset, so it keeps its GUID and scenes and prefabs that use it keep working.
            string temp = Folder + "/Gameplay Player (new).controller";
            AssetDatabase.DeleteAsset(temp);
            if (!AssetDatabase.CopyAsset(StarterController, temp))
            {
                Debug.LogError("Could not find the Starter Assets Animator Controller at " + StarterController);
                return null;
            }
            if (System.IO.File.Exists(PlayerControllerPath))
            {
                System.IO.File.Copy(temp, PlayerControllerPath, true);
                AssetDatabase.DeleteAsset(temp);
                AssetDatabase.ImportAsset(PlayerControllerPath, ImportAssetOptions.ForceUpdate);
            }
            else
            {
                AssetDatabase.MoveAsset(temp, PlayerControllerPath);
            }
            AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(PlayerControllerPath);
            AnimatorStateMachine sm = controller.layers[0].stateMachine;
            AnimatorState locomotion = sm.defaultState;
            Vector3 pos = sm.anyStatePosition;

            Param(controller, "Crouch", AnimatorControllerParameterType.Bool);
            Param(controller, "Crawling", AnimatorControllerParameterType.Bool);
            Param(controller, "Hanging", AnimatorControllerParameterType.Bool);
            Param(controller, "Shimmy", AnimatorControllerParameterType.Float);
            Param(controller, "OnLadder", AnimatorControllerParameterType.Bool);
            Param(controller, "LadderSpeed", AnimatorControllerParameterType.Float);
            Param(controller, "WallRunning", AnimatorControllerParameterType.Bool);
            Param(controller, "WallSide", AnimatorControllerParameterType.Float);
            Param(controller, "Sword", AnimatorControllerParameterType.Bool);
            Param(controller, "ComboStep", AnimatorControllerParameterType.Float);
            Param(controller, "Dead", AnimatorControllerParameterType.Bool);
            Param(controller, "Sliding", AnimatorControllerParameterType.Bool);
            foreach (string trigger in new[] { "Attack", "Throw", "Roll", "Dash", "DoubleJump", "Climb", "Vault", "WallJump", "Hit" })
            {
                Param(controller, trigger, AnimatorControllerParameterType.Trigger);
            }

            // Held states: on while their bool is true.
            Held(sm, locomotion, Blend(controller, "Crouch", "Speed", ("Crouch_Idle_Loop", 0f), ("Crouch_Fwd_Loop", 2f)), "Crouch", pos + new Vector3(0, 120));
            Held(sm, locomotion, Blend(controller, "Crawl", "Speed", ("Crawl_Idle_Loop", 0f), ("Crawl_Fwd_Loop", 1.2f)), "Crawling", pos + new Vector3(0, 190));
            Held(sm, locomotion, Blend(controller, "Hang", "Shimmy", ("Climb_Left_Loop", -1f), ("Climb_Idle_Loop", 0f), ("Climb_Right_Loop", 1f)), "Hanging", pos + new Vector3(0, 260));
            Held(sm, locomotion, Blend(controller, "Wall Run", "WallSide", ("WallRun_L_Loop", -1f), ("WallRun_R_Loop", 1f)), "WallRunning", pos + new Vector3(0, 330));
            SlideStates(sm, locomotion, pos + new Vector3(-250, 120));
            AnimatorState ladder = Held(sm, locomotion, Clip("Climb_Up_Loop"), "OnLadder", pos + new Vector3(0, 400), "Ladder");
            ladder.speedParameterActive = true;
            ladder.speedParameter = "LadderSpeed";
            AnimatorState dead = Held(sm, locomotion, Clip("Death01"), "Dead", pos + new Vector3(0, 470), "Dead");
            dead.writeDefaultValues = true;

            // One-shots: play once when their trigger fires, then go back to walking.
            OneShot(sm, locomotion, Blend(controller, "Attack", "ComboStep", ("Punch_Jab", 0f), ("Punch_Cross", 1f), ("Punch_Jab", 2f)), "Attack", ("Sword", false), pos + new Vector3(300, -140));
            OneShot(sm, locomotion, Blend(controller, "Sword Attack", "ComboStep", ("Sword_Regular_A", 0f), ("Sword_Regular_B", 1f), ("Sword_Regular_C", 2f)), "Attack", ("Sword", true), pos + new Vector3(300, -70));
            OneShot(sm, locomotion, Clip("OverhandThrow"), "Throw", null, pos + new Vector3(300, 0), "Throw");
            OneShot(sm, locomotion, Clip("Roll"), "Roll", null, pos + new Vector3(300, 70), "Roll");
            OneShot(sm, locomotion, Clip("Roll"), "Dash", null, pos + new Vector3(300, 140), "Dash");
            OneShot(sm, locomotion, Clip("DoubleJump"), "DoubleJump", null, pos + new Vector3(300, 210), "Double Jump");
            OneShot(sm, locomotion, Clip("ClimbLedge"), "Climb", null, pos + new Vector3(300, 280), "Climb Up");
            OneShot(sm, locomotion, Clip("SafetyVault"), "Vault", null, pos + new Vector3(300, 350), "Vault");
            OneShot(sm, locomotion, Blend(controller, "Wall Jump", "WallSide", ("WallRun_Jump_L", -1f), ("WallRun_Jump_R", 1f)), "WallJump", null, pos + new Vector3(300, 420));
            OneShot(sm, locomotion, Clip("Hit_Chest"), "Hit", ("Dead", false), pos + new Vector3(300, 490), "Hit");

            SnappyJumps(sm, locomotion);

            EditorUtility.SetDirty(controller);
            return controller;
        }

        // The Starter Assets jump is slow: a long take-off pose, and a landing that has to finish before you
        // can run or jump again. Make it quick, so the animation keeps up with fast running and jumping.
        private static void SnappyJumps(AnimatorStateMachine sm, AnimatorState locomotion)
        {
            AnimatorState start = FindState(sm, "JumpStart");
            AnimatorState air = FindState(sm, "InAir");
            AnimatorState land = FindState(sm, "JumpLand");
            if (start == null || air == null || land == null)
            {
                Debug.LogWarning("Gameplay Player: could not find the Starter Assets jump states.");
                return;
            }
            start.speed = 1.5f;
            land.speed = 1.5f;

            foreach (AnimatorStateTransition t in locomotion.transitions)
            {
                if (t.destinationState == start || t.destinationState == air) t.duration = 0.05f;
            }
            foreach (AnimatorStateTransition t in start.transitions)
            {
                if (t.destinationState == air) { t.exitTime = 0.35f; t.duration = 0.1f; }
            }
            foreach (AnimatorStateTransition t in air.transitions)
            {
                if (t.destinationState == land) t.duration = 0.05f;
            }
            foreach (AnimatorStateTransition t in land.transitions)
            {
                if (t.destinationState == locomotion) { t.exitTime = 0.25f; t.duration = 0.1f; }
            }

            // Jump again straight from the landing.
            AnimatorStateTransition again = land.AddTransition(start);
            again.AddCondition(AnimatorConditionMode.If, 0, "Jump");
            again.hasExitTime = false;
            again.duration = 0.03f;

            // Landing while running: keep running.
            AnimatorStateTransition run = land.AddTransition(locomotion);
            run.AddCondition(AnimatorConditionMode.Greater, 2.5f, "Speed");
            run.hasExitTime = false;
            run.duration = 0.1f;

            // Back on the ground during the take-off (a tiny hop): land right away.
            AnimatorStateTransition hop = start.AddTransition(land);
            hop.AddCondition(AnimatorConditionMode.If, 0, "Grounded");
            hop.hasExitTime = true;
            hop.exitTime = 0.3f;
            hop.duration = 0.05f;
        }

        // Slide: start, loop while "Sliding" is on, and a short get-up when it ends.
        private static void SlideStates(AnimatorStateMachine sm, AnimatorState locomotion, Vector3 position)
        {
            AnimatorState start = sm.AddState("Slide Start", position);
            start.motion = Clip("Slide_Start");
            start.speed = 1.6f;
            AnimatorState loop = sm.AddState("Slide", position + new Vector3(0, 70));
            loop.motion = Clip("Slide_Loop");
            AnimatorState exit = sm.AddState("Slide Exit", position + new Vector3(0, 140));
            exit.motion = Clip("Slide_Exit");
            exit.speed = 1.5f;

            AnimatorStateTransition enter = sm.AddAnyStateTransition(start);
            enter.AddCondition(AnimatorConditionMode.If, 0, "Sliding");
            enter.canTransitionToSelf = false;
            enter.hasExitTime = false;
            enter.duration = 0.06f;

            AnimatorStateTransition toLoop = start.AddTransition(loop);
            toLoop.hasExitTime = true;
            toLoop.exitTime = 0.85f;
            toLoop.duration = 0.1f;

            foreach (AnimatorState state in new[] { start, loop })
            {
                AnimatorStateTransition stop = state.AddTransition(exit);
                stop.AddCondition(AnimatorConditionMode.IfNot, 0, "Sliding");
                stop.hasExitTime = false;
                stop.duration = 0.08f;
            }

            AnimatorStateTransition done = exit.AddTransition(locomotion);
            done.hasExitTime = true;
            done.exitTime = 0.6f;
            done.duration = 0.15f;

            // Jumped or fell out of the slide: straight to the air.
            AnimatorState air = FindState(sm, "InAir");
            if (air != null)
            {
                AnimatorStateTransition fall = exit.AddTransition(air);
                fall.AddCondition(AnimatorConditionMode.IfNot, 0, "Grounded");
                fall.hasExitTime = false;
                fall.duration = 0.08f;
            }
            // Running on: don't wait for the get-up.
            AnimatorStateTransition run = exit.AddTransition(locomotion);
            run.AddCondition(AnimatorConditionMode.Greater, 2.5f, "Speed");
            run.hasExitTime = false;
            run.duration = 0.12f;
        }

        private static AnimatorState FindState(AnimatorStateMachine sm, string name)
        {
            foreach (ChildAnimatorState child in sm.states)
            {
                if (child.state.name == name) return child.state;
            }
            return null;
        }

        // ------------------------------------------------------------------ enemies

        public static AnimatorController BuildEnemy(string path, string idle, string walk, string run, float walkSpeed, float runSpeed,
                                                    string attack, string hit, string death, string search)
        {
            AssetDatabase.DeleteAsset(path);
            AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(path);
            Param(controller, "Speed", AnimatorControllerParameterType.Float);
            Param(controller, "Attack", AnimatorControllerParameterType.Trigger);
            Param(controller, "Hit", AnimatorControllerParameterType.Trigger);
            Param(controller, "Dead", AnimatorControllerParameterType.Bool);
            Param(controller, "Searching", AnimatorControllerParameterType.Bool);

            AnimatorStateMachine sm = controller.layers[0].stateMachine;
            AnimatorState move = sm.AddState("Move", new Vector3(300, 0));
            move.motion = Blend(controller, "Move", "Speed", (idle, 0f), (walk, walkSpeed), (run, runSpeed));
            sm.defaultState = move;
            Vector3 pos = sm.anyStatePosition;

            if (search != null)
            {
                Held(sm, move, Clip(search), "Searching", pos + new Vector3(0, 120), "Search");
            }
            AnimatorState dead = Held(sm, move, Clip(death), "Dead", pos + new Vector3(0, 190), "Dead");
            OneShot(sm, move, Clip(attack), "Attack", ("Dead", false), pos + new Vector3(300, 120), "Attack");
            OneShot(sm, move, Clip(hit), "Hit", ("Dead", false), pos + new Vector3(300, 190), "Hit");
            EditorUtility.SetDirty(controller);
            return controller;
        }

        // ------------------------------------------------------------------ helpers

        public static AnimationClip Clip(string name)
        {
            AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(Folder + "/Clips/" + name + ".anim");
            if (clip == null) Debug.LogWarning("Missing animation clip " + name);
            return clip;
        }

        private static void Param(AnimatorController controller, string name, AnimatorControllerParameterType type)
        {
            foreach (AnimatorControllerParameter p in controller.parameters)
            {
                if (p.name == name) return;
            }
            controller.AddParameter(name, type);
        }

        private static BlendTree Blend(AnimatorController controller, string name, string parameter, params (string clip, float threshold)[] children)
        {
            BlendTree tree = new BlendTree { name = name, blendType = BlendTreeType.Simple1D, blendParameter = parameter, useAutomaticThresholds = false };
            AssetDatabase.AddObjectToAsset(tree, controller);
            tree.hideFlags = HideFlags.HideInHierarchy;
            foreach ((string clip, float threshold) in children)
            {
                tree.AddChild(Clip(clip), threshold);
            }
            return tree;
        }

        private static AnimatorState Held(AnimatorStateMachine sm, AnimatorState locomotion, Motion motion, string boolName, Vector3 position, string stateName = null)
        {
            AnimatorState state = sm.AddState(stateName ?? motion.name, position);
            state.motion = motion;
            AnimatorStateTransition enter = sm.AddAnyStateTransition(state);
            enter.AddCondition(AnimatorConditionMode.If, 0, boolName);
            enter.canTransitionToSelf = false;
            enter.duration = 0.15f;
            enter.hasExitTime = false;
            AnimatorStateTransition exit = state.AddTransition(locomotion);
            exit.AddCondition(AnimatorConditionMode.IfNot, 0, boolName);
            exit.duration = 0.15f;
            exit.hasExitTime = false;
            return state;
        }

        private static AnimatorState OneShot(AnimatorStateMachine sm, AnimatorState locomotion, Motion motion, string trigger,
                                             (string name, bool value)? extraBool, Vector3 position, string stateName = null)
        {
            AnimatorState state = sm.AddState(stateName ?? motion.name, position);
            state.motion = motion;
            AnimatorStateTransition enter = sm.AddAnyStateTransition(state);
            enter.AddCondition(AnimatorConditionMode.If, 0, trigger);
            if (extraBool.HasValue)
            {
                enter.AddCondition(extraBool.Value.value ? AnimatorConditionMode.If : AnimatorConditionMode.IfNot, 0, extraBool.Value.name);
            }
            enter.canTransitionToSelf = true;
            enter.duration = 0.08f;
            enter.hasExitTime = false;
            AnimatorStateTransition exit = state.AddTransition(locomotion);
            exit.hasExitTime = true;
            exit.exitTime = 0.85f;
            exit.duration = 0.15f;
            return state;
        }
    }
}
