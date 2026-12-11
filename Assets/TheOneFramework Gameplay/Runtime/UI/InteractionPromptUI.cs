using TMPro;
using UnityEngine;
using TheOneFramework.Gameplay;

namespace TheOneFramework.Gameplay
{
    /// <summary>
    /// Shows what the player can do right now, e.g. "Space: climb up". It works out the situation itself:
    ///  - inside a PromptZone           → that zone's text
    ///  - hanging from a ledge          → Hanging
    ///  - on a ladder / next to one     → On Ladder / Near Ladder
    ///  - behind a guard that hasn't noticed you, close enough → Takedown
    /// Change the texts to fit your controls and your game's style. Empty text = no hint for that.
    /// </summary>
    public class InteractionPromptUI : UIItem
    {
        public TMP_Text text;

        [Header("Texts")]
        public string hanging = "Space: climb up    Ctrl: let go";
        public string onLadder = "W / S: climb    Space: jump off";
        public string nearLadder = "Walk into the ladder to climb";
        public string takedown = "Left mouse: takedown";

        void Start() => SetShown(false, true);

        void Update()
        {
            string prompt = Find();
            if (!string.IsNullOrEmpty(prompt) && text) text.text = prompt;
            SetShown(!string.IsNullOrEmpty(prompt));
        }

        string Find()
        {
            var p = Player;
            if (!p || p.IsDead) return null;

            PromptZone zone = null;
            foreach (var z in PromptZone.Active)
                if (z && (!zone || z.priority > zone.priority)) zone = z;
            if (zone) return zone.prompt;

            var ledge = p.GetComponent<LedgeClimb>();
            if (ledge && ledge.enabled && ledge.IsHanging) return hanging;

            var ladder = p.GetComponent<LadderClimber>();
            if (ladder && ladder.enabled)
            {
                if (ladder.IsClimbing) return onLadder;
                if (ladder.LadderNearby) return nearLadder;
            }

            if (!string.IsNullOrEmpty(takedown) && CanTakedown(p)) return takedown;
            return null;
        }

        static bool CanTakedown(Health p)
        {
            var melee = p.GetComponent<MeleeAttack>();
            if (!melee || !melee.enabled || melee.takedownDamage <= 0) return false;
            float reach = melee.range + melee.radius + 0.3f;
            foreach (var g in GuardAI.All)
            {
                if (!g || g.IsDead || g.stationary || !g.GetComponent<Health>()) continue;
                Vector3 to = g.transform.position - p.transform.position;
                to.y = 0f;
                if (to.magnitude > reach) continue;
                if (Vector3.Dot(p.transform.forward, to.normalized) < 0.3f) continue; // must be facing the guard
                if (g.CanBeTakenDownBy(p.transform.position)) return true;
            }
            return false;
        }
    }
}
