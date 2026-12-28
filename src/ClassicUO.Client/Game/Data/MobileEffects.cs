#nullable enable

using System.Collections.Generic;

namespace ClassicUO.Game.Data;

/// <summary>
/// The buffs and debuffs the server has shown on someone other than the player. The player's own are in
/// <see cref="ClassicUO.Game.GameObjects.PlayerMobile.BuffIcons"/>.
/// </summary>
public sealed class MobileEffects
{
    /// <summary>What <see cref="BuffIcon.Timer"/> holds for an effect that lasts until the server removes it.</summary>
    public const long NO_END = 0xFFFF_FFFF;

    private readonly List<BuffIcon> _icons = [];

    /// <summary>The effects, oldest first.</summary>
    public IReadOnlyList<BuffIcon> Icons => _icons;

    /// <summary>Goes up with every change, so that a window can tell when to draw them again.</summary>
    public int Version { get; private set; }

    /// <summary>Adds an effect, or replaces the one with the same icon where it stands.</summary>
    /// <param name="icon">The effect.</param>
    public void Set(BuffIcon icon)
    {
        int index = IndexOf(icon.Type);

        if (index >= 0)
            _icons[index] = icon;
        else
            _icons.Add(icon);

        Version++;
    }

    /// <summary>Removes an effect, if it's there.</summary>
    /// <param name="type">The effect's icon.</param>
    public void Remove(BuffIconType type)
    {
        int index = IndexOf(type);

        if (index < 0)
            return;

        _icons.RemoveAt(index);
        Version++;
    }

    /// <summary>Removes the effects whose time is up.</summary>
    /// <param name="now">The current time, in the ticks that <see cref="BuffIcon.Timer"/> uses.</param>
    public void DropExpired(long now)
    {
        for (int i = _icons.Count - 1; i >= 0; i--)
        {
            if (_icons[i].Timer == NO_END || _icons[i].Timer > now)
                continue;

            _icons.RemoveAt(i);
            Version++;
        }
    }

    private int IndexOf(BuffIconType type)
    {
        for (int i = 0; i < _icons.Count; i++)
            if (_icons[i].Type == type)
                return i;

        return -1;
    }
}
