#nullable enable
using System;

namespace ClassicUO.Game.Managers;

/// <summary>
/// The shard's own rules for bandages, which the bandage agent follows. They match Healing on the wiki, so a change
/// to bandages on the server changes these too.
/// </summary>
public static class BandageRules
{
    private const int MAX_DEXTERITY = 100;
    private const int SELF_BASE_MS = 16_600;
    private const int SELF_MS_PER_DEXTERITY = 60;
    private const float CURE_SKILL = 60f;

    /// <summary>How long a bandage takes to finish.</summary>
    /// <param name="dexterity">The healer's Dexterity.</param>
    /// <param name="onSelf">Whether the healer is bandaging themselves, which is much slower.</param>
    /// <returns>The time in milliseconds.</returns>
    public static int GetTimeMs(int dexterity, bool onSelf)
    {
        if (onSelf)
            return SELF_BASE_MS - SELF_MS_PER_DEXTERITY * Math.Clamp(dexterity, 0, MAX_DEXTERITY);

        return dexterity switch
        {
            >= 100 => 3000,
            >= 40 => 4000,
            _ => 5000
        };
    }

    /// <summary>Whether a bandage can cure poison. Below this, every attempt fails.</summary>
    /// <param name="healing">Healing, or Veterinary for a creature.</param>
    /// <param name="lore">Anatomy, or Animal Lore for a creature.</param>
    /// <returns>True when both skills are high enough.</returns>
    public static bool CanCure(float healing, float lore) => healing >= CURE_SKILL && lore >= CURE_SKILL;
}
