using UnityEngine;

namespace TheOneFramework.Gameplay
{
    /// <summary>
    /// What the kit needs to know about the player's movement. PlayerMotor implements this, and
    /// so can any other character controller (see Integrations/StarterAssets for Unity's Starter Assets
    /// character). StealthPlayer, JumpPad, Thrower and GoalZone only talk to this interface.
    /// </summary>
    public interface IPlayerCharacter
    {
        bool IsGrounded { get; }
        /// <summary>Crouching or sneaking: quieter and harder to see.</summary>
        bool IsCrouching { get; }
        /// <summary>Running fast: louder and easier to see.</summary>
        bool IsSprinting { get; }
        /// <summary>0 = standing still, 1 = walking, more than 1 = running.</summary>
        float SpeedRatio { get; }
        /// <summary>Middle of the body (where guards look).</summary>
        Vector3 CenterPosition { get; }
        /// <summary>False while dead, respawning or in a cutscene.</summary>
        bool InputEnabled { get; }

        event System.Action Landed;

        /// <summary>Multiplies move speed (1 = normal). MeleeAttack uses this to slow you down while swinging.</summary>
        float SpeedMultiplier { get; set; }

        /// <summary>Turn player control off/on (death, respawn, cutscenes).</summary>
        void SetInputEnabled(bool enabled);

        /// <summary>Move instantly (respawning). Must work with a CharacterController.</summary>
        void Teleport(Vector3 position, Quaternion rotation);

        /// <summary>Shoot the player straight up so they reach 'height' metres.</summary>
        void Launch(float height);
        /// <summary>A push (knockback, jump pad boost). Controllers may ignore parts they can't do.</summary>
        void AddImpulse(Vector3 impulse);
    }


    /// <summary>Put this on a platform/object that wants to know when the player stands on it.</summary>
    public interface IPlayerStandListener
    {
        void OnPlayerStanding(GameObject player);
    }
}
