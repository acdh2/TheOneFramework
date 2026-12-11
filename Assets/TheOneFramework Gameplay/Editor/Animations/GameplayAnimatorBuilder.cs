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
            AssetDatabase.DeleteAsset(PlayerControllerPath);
            if (!AssetDatabase.CopyAsset(StarterController, PlayerControllerPath))
            {
                Debug.LogError("Could not find the Starter Assets Animator Controller at " + StarterController);
                return null;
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
            foreach (string trigger in new[] { "Attack", "Throw", "Roll", "Dash", "DoubleJump", "Climb", "Vault", "WallJump", "Hit" })
            {
                Param(controller, trigger, AnimatorControllerParameterType.Trigger);
            }

            // Held states: on while their bool is true.
            Held(sm, locomotion, Blend(controller, "Crouch", "Speed", ("Crouch_Idle_Loop", 0f), ("Crouch_Fwd_Loop", 2f)), "Crouch", pos + new Vector3(0, 120));
            Held(sm, locomotion, Blend(controller, "Crawl", "Speed", ("Crawl_Idle_Loop", 0f), ("Crawl_Fwd_Loop", 1.2f)), "Crawling", pos + new Vector3(0, 190));
            Held(sm, locomotion, Blend(controller, "Hang", "Shimmy", ("Climb_Left_Loop", -1f), ("Climb_Idle_Loop", 0f), ("Climb_Right_Loop", 1f)), "Hanging", pos + new Vector3(0, 260));
            Held(sm, locomotion, Blend(controller, "Wall Run", "WallSide", ("WallRun_L_Loop", -1f), ("WallRun_R_Loop", 1f)), "WallRunning", pos + new Vector3(0, 330));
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

            EditorUtility.SetDirty(controller);
            return controller;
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
