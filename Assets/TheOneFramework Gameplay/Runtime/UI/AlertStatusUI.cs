using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace TheOneFramework.Gameplay
{
    /// <summary>
    /// Shows the stealth situation in one word, an icon or a colour:
    ///   Unseen     – no guard is bothered (hidden by default)
    ///   Hidden     – the player is in a hiding spot (bush, locker)
    ///   Suspicious – a guard noticed something and is looking
    ///   Searching  – a guard is investigating a noise or the last place it saw you
    ///   Spotted    – a guard is chasing you
    /// For each state set the text, a colour (for the text and Icon) and optionally an object to show.
    /// </summary>
    public class AlertStatusUI : UIItem
    {
        public enum State { Unseen, Hidden, Suspicious, Searching, Spotted }

        [Serializable]
        public class StateLook
        {
            public string text;
            public Color color = Color.white;
            [Tooltip("Optional: switched on only in this state (an eye icon, an exclamation mark…).")]
            public GameObject show;
            public StateLook(string text, Color color) { this.text = text; this.color = color; }
        }

        public TMP_Text text;
        [Tooltip("Optional image coloured with the state's colour.")]
        public Graphic icon;
        public bool hideWhenUnseen = true;

        public StateLook unseen = new StateLook("Unseen", new Color(0.8f, 0.8f, 0.8f));
        public StateLook hidden = new StateLook("Hidden", new Color(0.4f, 0.9f, 0.5f));
        public StateLook suspicious = new StateLook("Suspicious", new Color(1f, 0.85f, 0.2f));
        public StateLook searching = new StateLook("Searching", new Color(1f, 0.6f, 0.15f));
        public StateLook spotted = new StateLook("Spotted!", new Color(1f, 0.2f, 0.15f));

        [Serializable] public class StateEvent : UnityEvent<State> { }
        public StateEvent onStateChanged = new StateEvent();

        public State Current { get; private set; }
        bool started;

        void Update()
        {
            State s = Evaluate();
            if (started && s == Current) return;
            started = true;
            Current = s;

            StateLook look = Look(s);
            foreach (var l in new[] { unseen, hidden, suspicious, searching, spotted })
                if (l.show) l.show.SetActive(l == look);
            if (text) { text.text = look.text; text.color = look.color; }
            if (icon) icon.color = look.color;

            SetShown(!(hideWhenUnseen && s == State.Unseen));
            onStateChanged.Invoke(s);
        }

        State Evaluate()
        {
            bool suspiciousGuard = false, searchingGuard = false;
            foreach (var g in GuardAI.All)
            {
                if (!g || g.IsDead) continue;
                switch (g.CurrentState)
                {
                    case GuardAI.State.Chase: return State.Spotted;
                    case GuardAI.State.Investigate: searchingGuard = true; break;
                    case GuardAI.State.Suspicious: suspiciousGuard = true; break;
                }
            }
            if (suspiciousGuard) return State.Suspicious;
            if (searchingGuard) return State.Searching;
            var stealth = OnPlayer<StealthPlayer>();
            if (stealth && stealth.IsHidden) return State.Hidden;
            return State.Unseen;
        }

        StateLook Look(State s)
        {
            switch (s)
            {
                case State.Hidden: return hidden;
                case State.Suspicious: return suspicious;
                case State.Searching: return searching;
                case State.Spotted: return spotted;
                default: return unseen;
            }
        }
    }
}
