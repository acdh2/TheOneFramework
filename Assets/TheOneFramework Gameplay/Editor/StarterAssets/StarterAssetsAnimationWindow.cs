using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace TheOneFramework.Gameplay.EditorTools
{
    /// <summary>
    /// Adds animations for the extra moves to a COPY of the character's Animator Controller
    /// (Unity's original stays untouched). Every slot is optional. Run it again to swap clips.
    ///
    /// What it adds (parameter names match the move components):
    ///   Crouch      bool "Crouch"      → Crouch blend tree (idle / walk on "Speed")
    ///   Attack      trigger "Attack"   → Attack
    ///   Throw       trigger "Throw"    → Throw (rocks, see Thrower)
    ///   Shoot       trigger "Shoot"    → Shoot
    ///   Reload      trigger "Reload"   → Reload
    ///   Roll        trigger "Roll"     → Roll
    ///   Air dash    trigger "Dash"     → Dash
    ///   Double jump trigger "DoubleJump" → DoubleJump
    ///   Hanging     bool "Hanging"     → Hang blend tree (shimmy left / idle / right on float "Shimmy")
    ///   Climb up    trigger "Climb"    → ClimbUp (ledges and the top of ladders)
    ///   Ladder      bool "OnLadder"    → Ladder (played at speed "LadderSpeed": 1 up, -1 down, 0 still)
    /// </summary>
    public class StarterAssetsAnimationWindow : EditorWindow
    {
        public GameObject character;

        AnimationClip crouchIdle, crouchWalk, attack, throwClip, shoot, reload;
        AnimationClip roll, dash, doubleJump;
        AnimationClip hangIdle, shimmyLeft, shimmyRight, climbUp, ladder;
        float crouchWalkSpeed = 1.2f;
        Vector2 scroll;

        const string Folder = "Assets/GameplayKitStarterAssets";

        void OnGUI()
        {
            scroll = EditorGUILayout.BeginScrollView(scroll);

            EditorGUILayout.HelpBox(
                "Where to get animations: mixamo.com (free, Adobe account). Download as 'FBX for Unity', 'Without Skin'.\n" +
                "In Unity select each FBX → Rig tab → Animation Type: Humanoid → Apply. On the Animation tab tick " +
                "'Loop Time' for looping clips (crouch idle/walk, hang idle, shimmies, ladder).\n" +
                "The scripts move the character, so 'In Place' versions aren't needed. Every slot is optional.",
                MessageType.Info);

            character = (GameObject)EditorGUILayout.ObjectField("Character", character, typeof(GameObject), true);

            Header("Crouch, combat & shooting");
            crouchIdle = Clip("Crouch Idle (loop)", crouchIdle);
            crouchWalk = Clip("Crouch Walk (loop)", crouchWalk);
            crouchWalkSpeed = EditorGUILayout.FloatField(new GUIContent("Crouch Walk Speed", "Same as Crouch Speed on GameplayCharacter."), crouchWalkSpeed);
            attack = Clip("Attack", attack);
            throwClip = Clip("Throw", throwClip);
            shoot = Clip("Shoot", shoot);
            reload = Clip("Reload", reload);

            Header("Dodging & jumping");
            roll = Clip("Roll", roll);
            dash = Clip("Air Dash", dash);
            doubleJump = Clip("Double Jump", doubleJump);

            Header("Ledges & ladders");
            hangIdle = Clip("Hang Idle (loop)", hangIdle);
            shimmyLeft = Clip("Shimmy Left (loop)", shimmyLeft);
            shimmyRight = Clip("Shimmy Right (loop)", shimmyRight);
            climbUp = Clip("Climb Up", climbUp);
            ladder = Clip("Ladder Climb (loop)", ladder);

            EditorGUILayout.Space();
            bool anything = crouchIdle || crouchWalk || attack || throwClip || shoot || reload || roll || dash || doubleJump ||
                            hangIdle || shimmyLeft || shimmyRight || climbUp || ladder;
            using (new EditorGUI.DisabledScope(!character || !anything))
            {
                if (GUILayout.Button("Add To Animator", GUILayout.Height(30))) Apply();
            }

            EditorGUILayout.HelpBox(
                "Tips: set MeleeAttack's Windup to the moment the attack animation hits (around 0.2–0.4 s), " +
                "and Thrower's Release Delay to the moment the hand lets go of the rock. " +
                "Set DodgeRoll's Duration and LedgeClimb's Climb Duration to the length of their clips.",
                MessageType.None);
            EditorGUILayout.EndScrollView();
        }

        static void Header(string text)
        {
            EditorGUILayout.Space();
            EditorGUILayout.LabelField(text, EditorStyles.boldLabel);
        }

        static AnimationClip Clip(string label, AnimationClip clip)
        {
            return (AnimationClip)EditorGUILayout.ObjectField(label, clip, typeof(AnimationClip), false);
        }

        // ================================================================== building the controller

        void Apply()
        {
            var animator = character.GetComponent<Animator>();
            var source = animator ? animator.runtimeAnimatorController as AnimatorController : null;
            if (!source)
            {
                EditorUtility.DisplayDialog("Animations", "'" + character.name + "' has no Animator with an Animator Controller.", "OK");
                return;
            }

            // Work on a copy, so Unity's Starter Assets controller stays as it was
            AnimatorController controller = source;
            string sourcePath = AssetDatabase.GetAssetPath(source);
            if (!sourcePath.StartsWith(Folder))
            {
                if (!AssetDatabase.IsValidFolder(Folder)) AssetDatabase.CreateFolder("Assets", "GameplayKitStarterAssets");
                string copyPath = AssetDatabase.GenerateUniqueAssetPath(Folder + "/" + source.name + " (GameplayKit).controller");
                AssetDatabase.CopyAsset(sourcePath, copyPath);
                controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(copyPath);
            }

            AnimatorStateMachine sm = controller.layers[0].stateMachine;
            AnimatorState locomotion = sm.defaultState;
            if (!locomotion)
            {
                EditorUtility.DisplayDialog("Animations", "The Animator Controller's base layer has no default state.", "OK");
                return;
            }
            Vector3 basePos = Vector3.zero;
            foreach (var child in sm.states)
                if (child.state == locomotion) basePos = child.position;

            // ---- crouch: blend tree, in and out of locomotion ----
            if (crouchIdle || crouchWalk)
            {
                AddParameter(controller, "Crouch", AnimatorControllerParameterType.Bool);
                RemoveState(sm, "Crouch");
                var tree = NewBlendTree(controller, "Crouch", "Speed");
                if (crouchIdle) tree.AddChild(crouchIdle, 0f);
                if (crouchWalk) tree.AddChild(crouchWalk, Mathf.Max(0.1f, crouchWalkSpeed));

                var crouch = sm.AddState("Crouch", basePos + new Vector3(0f, 120f, 0f));
                crouch.motion = tree;
                Connect(locomotion, crouch, "Crouch", true);
                Connect(crouch, locomotion, "Crouch", false);
            }

            // ---- one-shot moves: any state → move → back to locomotion ----
            if (attack) OneShot(controller, sm, locomotion, "Attack", attack, "Attack", basePos + new Vector3(300f, 0f, 0f), true);
            if (shoot) OneShot(controller, sm, locomotion, "Shoot", shoot, "Shoot", basePos + new Vector3(300f, -140f, 0f), true);
            if (reload) OneShot(controller, sm, locomotion, "Reload", reload, "Reload", basePos + new Vector3(300f, -210f, 0f), false);
            if (throwClip) OneShot(controller, sm, locomotion, "Throw", throwClip, "Throw", basePos + new Vector3(300f, -70f, 0f), false);
            if (roll) OneShot(controller, sm, locomotion, "Roll", roll, "Roll", basePos + new Vector3(300f, 70f, 0f), false);
            if (dash) OneShot(controller, sm, locomotion, "Dash", dash, "Dash", basePos + new Vector3(300f, 140f, 0f), false);
            if (doubleJump) OneShot(controller, sm, locomotion, "DoubleJump", doubleJump, "DoubleJump", basePos + new Vector3(300f, 210f, 0f), false);
            if (climbUp) OneShot(controller, sm, locomotion, "ClimbUp", climbUp, "Climb", basePos + new Vector3(550f, 70f, 0f), false);

            // ---- hanging: blend tree on Shimmy, held while the bool is on ----
            if (hangIdle || shimmyLeft || shimmyRight)
            {
                AddParameter(controller, "Hanging", AnimatorControllerParameterType.Bool);
                AddParameter(controller, "Shimmy", AnimatorControllerParameterType.Float);
                RemoveState(sm, "Hang");
                var tree = NewBlendTree(controller, "Hang", "Shimmy");
                if (shimmyLeft) tree.AddChild(shimmyLeft, -1f);
                if (hangIdle) tree.AddChild(hangIdle, 0f);
                if (shimmyRight) tree.AddChild(shimmyRight, 1f);

                var hang = sm.AddState("Hang", basePos + new Vector3(550f, 0f, 0f));
                hang.motion = tree;
                HeldState(sm, hang, locomotion, "Hanging");
            }

            // ---- ladder: plays forwards/backwards with LadderSpeed ----
            if (ladder)
            {
                AddParameter(controller, "OnLadder", AnimatorControllerParameterType.Bool);
                AddParameter(controller, "LadderSpeed", AnimatorControllerParameterType.Float);
                RemoveState(sm, "Ladder");
                var state = sm.AddState("Ladder", basePos + new Vector3(550f, 140f, 0f));
                state.motion = ladder;
                state.speedParameterActive = true;
                state.speedParameter = "LadderSpeed";
                HeldState(sm, state, locomotion, "OnLadder");
            }

            EditorUtility.SetDirty(controller);
            AssetDatabase.SaveAssets();

            Undo.RecordObject(animator, "Use GameplayKit animator");
            animator.runtimeAnimatorController = controller;
            PrefabUtility.RecordPrefabInstancePropertyModifications(animator);
            EditorSceneManager.MarkSceneDirty(character.scene);

            EditorUtility.DisplayDialog("Animations",
                "Done. '" + character.name + "' now uses " + AssetDatabase.GetAssetPath(controller) + ".\n\n" +
                "Want this on the PlayerArmature prefab too? Select the character and use Overrides > Apply.", "OK");
        }

        /// <summary>Any State → state (on trigger) → back to locomotion near the end of the clip.</summary>
        static void OneShot(AnimatorController controller, AnimatorStateMachine sm, AnimatorState locomotion,
                            string stateName, AnimationClip clip, string trigger, Vector3 position, bool canRestart)
        {
            AddParameter(controller, trigger, AnimatorControllerParameterType.Trigger);
            RemoveState(sm, stateName);
            var state = sm.AddState(stateName, position);
            state.motion = clip;

            var into = sm.AddAnyStateTransition(state);
            into.AddCondition(AnimatorConditionMode.If, 0f, trigger);
            into.hasExitTime = false;
            into.duration = 0.05f;
            into.canTransitionToSelf = canRestart; // attacks may restart for fast combos

            var back = state.AddTransition(locomotion);
            back.hasExitTime = true;
            back.exitTime = 0.85f;
            back.duration = 0.15f;
        }

        /// <summary>Any State → state while the bool is true, back to locomotion when it turns false.</summary>
        static void HeldState(AnimatorStateMachine sm, AnimatorState state, AnimatorState locomotion, string boolName)
        {
            var into = sm.AddAnyStateTransition(state);
            into.AddCondition(AnimatorConditionMode.If, 0f, boolName);
            into.hasExitTime = false;
            into.duration = 0.1f;
            into.canTransitionToSelf = false;
            Connect(state, locomotion, boolName, false);
        }

        static void Connect(AnimatorState from, AnimatorState to, string boolName, bool value)
        {
            var t = from.AddTransition(to);
            t.AddCondition(value ? AnimatorConditionMode.If : AnimatorConditionMode.IfNot, 0f, boolName);
            t.hasExitTime = false;
            t.duration = 0.15f;
        }

        static BlendTree NewBlendTree(AnimatorController controller, string name, string parameter)
        {
            var tree = new BlendTree
            {
                name = name,
                blendParameter = parameter,
                useAutomaticThresholds = false,
                hideFlags = HideFlags.HideInHierarchy
            };
            AssetDatabase.AddObjectToAsset(tree, controller);
            return tree;
        }

        static void AddParameter(AnimatorController controller, string name, AnimatorControllerParameterType type)
        {
            foreach (var p in controller.parameters)
                if (p.name == name) return;
            controller.AddParameter(name, type);
        }

        /// <summary>Removes a state we added before (and the Any State transitions into it).</summary>
        static void RemoveState(AnimatorStateMachine sm, string name)
        {
            foreach (var child in sm.states)
            {
                if (child.state.name != name) continue;
                foreach (var t in sm.anyStateTransitions)
                    if (t.destinationState == child.state) sm.RemoveAnyStateTransition(t);
                sm.RemoveState(child.state);
                return;
            }
        }
    }
}
