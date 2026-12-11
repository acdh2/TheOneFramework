using TheOneFramework;
using TheOneFramework.Gameplay;
using UnityEngine;
using Yarn.Unity;

// This class is not inside a namespace on purpose:
// Yarn Spinner 3.3 generates code that refers to it without a namespace.

/// <summary>
/// The Yarn commands and functions of TheOneFramework Gameplay.
/// See the Gameplay chapter of the manual for examples.
/// </summary>
public static class GameplayYarnCommands
{
    /// <summary>&lt;&lt;damage_player 1&gt;&gt;</summary>
    [YarnCommand("damage_player")]
    public static void DamagePlayer(int amount)
    {
        Health health = PlayerHealth();
        if (health != null) health.TakeDamage(amount);
    }

    /// <summary>&lt;&lt;heal_player 1&gt;&gt;</summary>
    [YarnCommand("heal_player")]
    public static void HealPlayer(int amount)
    {
        Health health = PlayerHealth();
        if (health != null) health.Heal(amount);
    }

    /// <summary>&lt;&lt;if player_health() &lt; 2&gt;&gt;</summary>
    [YarnFunction("player_health")]
    public static int GetPlayerHealth()
    {
        Health health = PlayerHealth();
        return health != null ? health.Current : 0;
    }

    /// <summary>&lt;&lt;objective "Find the key"&gt;&gt;</summary>
    [YarnCommand("objective")]
    public static void Objective(string text) => ObjectiveUI.SetObjective(text);

    /// <summary>&lt;&lt;guards_calm 10&gt;&gt; guards ignore the player for a while.</summary>
    [YarnCommand("guards_calm")]
    public static void CalmGuards(float seconds)
    {
        foreach (GuardAI guard in GuardAI.All)
        {
            if (guard && !guard.IsDead) guard.IgnorePlayerFor(seconds);
        }
    }

    /// <summary>&lt;&lt;guards_alert&gt;&gt; every guard comes to look where the player is.</summary>
    [YarnCommand("guards_alert")]
    public static void AlertGuards()
    {
        if (Player.Instance == null) return;
        foreach (GuardAI guard in GuardAI.All)
        {
            if (guard && !guard.IsDead) guard.Alert(Player.Instance.transform.position);
        }
    }

    /// <summary>&lt;&lt;level_complete "Well done!"&gt;&gt;</summary>
    [YarnCommand("level_complete")]
    public static void LevelComplete(string message) => GoalZone.CompleteLevel(message);

    private static Health PlayerHealth()
    {
        return Player.Instance != null ? Player.Instance.GetComponent<Health>() : null;
    }
}
