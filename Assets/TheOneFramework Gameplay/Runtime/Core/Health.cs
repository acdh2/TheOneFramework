using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using Unity.Scripting.LifecycleManagement;

namespace TheOneFramework.Gameplay
{
    /// <summary>Who is on which side. Attacks never hurt their own faction (Neutral can be hurt by everyone).</summary>
    public enum Faction { Player, Enemy, Neutral }

    /// <summary>Everything an attack, hazard or guard wants to tell the thing it hurts.</summary>
    public struct DamageInfo
    {
        public int amount;
        public Vector3 direction;   // which way the hit pushes (used for knockback)
        public float knockback;     // how hard it pushes
        public GameObject source;   // who/what did the damage (may be null)
    }

    /// <summary>
    /// Health for anything that can be hurt: the player, enemies, guards, breakable crates.
    /// Hook up sounds, particles, UI etc. with the UnityEvents in the Inspector.
    /// </summary>
    [NoAutoStaticsCleanup]
    public class Health : MonoBehaviour
    {
        /// <summary>Every living Health in the scene, so enemies can find targets without tags.</summary>
        public static readonly List<Health> All = new List<Health>();

        [Header("Health")]
        public Faction faction = Faction.Enemy;
        [Min(1)] public int maxHealth = 3;
        [Tooltip("Seconds of invulnerability after taking a hit (stops one attack hitting many times).")]
        public float invulnerabilityTime = 0.4f;

        [Header("Death")]
        [Tooltip("For enemies and breakables. Leave OFF on the player: it would delete PlayerRespawn too, " +
                 "so the player could never come back. (It's ignored on objects with a respawn component.)")]
        public bool destroyOnDeath = false;
        public float destroyDelay = 0f;
        [Tooltip("Optional: spawned where this object dies (a pickup, an explosion, debris...).")]
        public GameObject spawnOnDeath;

        [Header("Events")]
        public UnityEvent<int, int> onHealthChanged = new UnityEvent<int, int>();   // (current, max) – handy for health bars
        public UnityEvent onDamaged = new UnityEvent();
        public UnityEvent onHealed = new UnityEvent();
        public UnityEvent onDied = new UnityEvent();

        /// <summary>Same as onDamaged, but with details – for scripts.</summary>
        public event Action<DamageInfo> Damaged;

        public int Current { get; private set; }
        public bool IsDead => Current <= 0;
        public bool IsInvulnerable => Time.time < invulnerableUntil;

        float invulnerableUntil;

        void Awake() => Current = maxHealth;
        void OnEnable() => All.Add(this);
        void OnDisable() => All.Remove(this);

        /// <summary>Returns true if the damage was actually applied.</summary>
        public bool TakeDamage(DamageInfo info)
        {
            if (!enabled || IsDead || IsInvulnerable || info.amount <= 0) return false;

            Current = Mathf.Max(0, Current - info.amount);
            invulnerableUntil = Time.time + invulnerabilityTime;

            Damaged?.Invoke(info);
            onDamaged.Invoke();
            onHealthChanged.Invoke(Current, maxHealth);

            if (IsDead) Die();
            return true;
        }

        /// <summary>Simple version you can call from a UnityEvent in the Inspector.</summary>
        public void TakeDamage(int amount)
        {
            TakeDamage(new DamageInfo { amount = amount });
        }

        public void Heal(int amount)
        {
            if (IsDead || amount <= 0 || Current >= maxHealth) return;
            Current = Mathf.Min(maxHealth, Current + amount);
            onHealed.Invoke();
            onHealthChanged.Invoke(Current, maxHealth);
        }

        public void Kill()
        {
            // Health switched off on the player (Player Abilities): deadly things just send the player back.
            if (!enabled)
            {
                Player player = GetComponent<Player>();
                if (player != null) player.Respawn();
                return;
            }
            if (IsDead) return;
            Current = 0;
            onHealthChanged.Invoke(Current, maxHealth);
            Die();
        }

        /// <summary>Back to full health (used when the player respawns).</summary>
        public void ResetHealth()
        {
            Current = maxHealth;
            invulnerableUntil = Time.time + invulnerabilityTime;
            onHealthChanged.Invoke(Current, maxHealth);
        }

        /// <summary>
        /// For bridges to other health systems (e.g. another asset's health component): copy their value
        /// into this Health without firing damage or death events.
        /// </summary>
        public void SetHealthSilently(int current, int max)
        {
            maxHealth = Mathf.Max(1, max);
            Current = Mathf.Clamp(current, 0, maxHealth);
            onHealthChanged.Invoke(Current, maxHealth);
        }

        /// <summary>Ignore all damage for a while (dodge rolls, respawning, power-ups).</summary>
        public void MakeInvulnerable(float seconds)
        {
            invulnerableUntil = Mathf.Max(invulnerableUntil, Time.time + seconds);
        }

        /// <summary>Can an attacker of this faction hurt me?</summary>
        public bool CanBeHurtBy(Faction attacker) => faction == Faction.Neutral || faction != attacker;

        void Die()
        {
            onDied.Invoke();
            if (spawnOnDeath) Instantiate(spawnOnDeath, transform.position, transform.rotation);
            if (!destroyOnDeath) return;

            // A player that respawns must not be destroyed – that would delete the respawn script as well
            if (GetComponent<PlayerRespawn>() != null)
            {
                Debug.LogWarning("Health on '" + name + "': 'Destroy On Death' is ignored because this object respawns " +
                                 "(it has PlayerRespawn). Untick 'Destroy On Death' on the player.", this);
                return;
            }
            Destroy(gameObject, destroyDelay);
        }
    }
}
