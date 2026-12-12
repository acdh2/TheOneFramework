using UnityEngine;
using UnityEngine.Serialization;

namespace TheOneFramework.Gameplay
{
    /// <summary>
    /// Turns the gameplay mechanics of the player on and off with one checkbox each.
    /// Everything that isn't here is always on: whether the player meets it is up to the level
    /// (moving platforms, jump pads, lava, ledges and ladders only work where you put them).
    /// You can also switch abilities from a UnityEvent, for example when the player picks up boots
    /// that unlock wall running: call SetWallRun(true).
    /// </summary>
    [DisallowMultipleComponent]
    public class PlayerAbilities : MonoBehaviour
    {
        [Tooltip("The player has health, takes damage and dies. Off: deadly things (lava, a guard catching you) just send the player back to the last SpawnPoint.")]
        public bool health = true;
        [Tooltip("Hold Ctrl or C to crouch: slower, quiet and harder for guards to see.")]
        public bool crouch = true;
        [Tooltip("Crouch towards a gap that is too low (under a table) to crawl through it. Guards can't see you under there.")]
        public bool crawl = true;
        [Tooltip("Jump once more in the air.")]
        public bool doubleJump = true;
        [Tooltip("Slide: press Ctrl or C while running. In the air: dash. (Gamepad: right shoulder rolls.)")]
        [FormerlySerializedAs("dodgeRoll")]
        public bool slide = true;
        [Tooltip("Grab and climb ledges with a Climbable component (yellow), and climb Ladders.")]
        public bool climbing = true;
        [Tooltip("Run along walls with a WallRunSurface component (blue), and jump off them.")]
        public bool wallRun = true;
        [Tooltip("Attack with the left mouse button or J. Turn off if the player first has to find a weapon (SwordPickup turns it on).")]
        public bool combat = true;
        [Tooltip("Throw rocks with Q to distract guards.")]
        public bool throwing = true;

        private void Start() => Apply();

        private void OnValidate()
        {
            if (Application.isPlaying) Apply();
        }

        public void SetHealth(bool on) { health = on; Apply(); }
        public void SetCrouch(bool on) { crouch = on; Apply(); }
        public void SetCrawl(bool on) { crawl = on; Apply(); }
        public void SetDoubleJump(bool on) { doubleJump = on; Apply(); }
        public void SetSlide(bool on) { slide = on; Apply(); }
        public void SetClimbing(bool on) { climbing = on; Apply(); }
        public void SetWallRun(bool on) { wallRun = on; Apply(); }
        public void SetCombat(bool on) { combat = on; Apply(); }
        public void SetThrowing(bool on) { throwing = on; Apply(); }

        /// <summary>Switches the components on the player to match the checkboxes.</summary>
        public void Apply()
        {
            Enable<Health>(health);
            Enable<PlayerRespawn>(health);
            Enable<DamageFlash>(health);

            GameplayCharacter character = GetComponent<GameplayCharacter>();
            if (character)
            {
                character.allowCrouch = crouch;
                character.allowCrawl = crouch && crawl;
            }

            JumpAssist jumpAssist = GetComponent<JumpAssist>();
            if (jumpAssist)
            {
                jumpAssist.extraAirJumps = doubleJump ? Mathf.Max(1, jumpAssist.extraAirJumps) : 0;
                jumpAssist.RefillAirJumps();
            }

            Enable<Slide>(slide);
            Enable<DodgeRoll>(slide);
            Enable<AirDash>(slide);
            Enable<LedgeClimb>(climbing);
            Enable<LadderClimber>(climbing);
            Enable<WallRun>(wallRun);
            Enable<MeleeAttack>(combat);
            Enable<Thrower>(throwing);
        }

        private void Enable<T>(bool on) where T : Behaviour
        {
            foreach (T component in GetComponents<T>())
            {
                component.enabled = on;
            }
        }
    }
}
