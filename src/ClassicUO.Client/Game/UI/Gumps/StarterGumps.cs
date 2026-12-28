#nullable enable

using ClassicUO.Configuration;
using ClassicUO.Game.Managers;
using ClassicUO.Game.Managers.Hotkeys;
using SDL3;

namespace ClassicUO.Game.UI.Gumps;

/// <summary>
/// Opens the windows a character starts with on its first login: its own health bar, an action bar holding what they carry,
/// on the number keys, and the info bar if the profile shows it. All are then saved with the character's window layout, so
/// a player who closes one keeps it closed.
/// </summary>
internal static class StarterGumps
{
    /// <summary>Puts the info bar just below the top bar.</summary>
    private const int INFO_BAR_Y = 30;

    /// <summary>One more than a normal new bar. Each cell gets a number key, which it shows.</summary>
    private const int ACTION_BAR_COLUMNS = 6;

    /// <summary>
    /// The art of what a new character can put to use, in the bar's order: the dagger and bread. The lantern, gold, and The
    /// Adventurer's Guide are left out, since they do nothing from here or are only needed once.
    /// </summary>
    private static readonly ushort[] _startingItems = [0x0F52, 0x103B];

    /// <summary>Creates the starter windows that are not already open. Call after the saved gumps are restored.</summary>
    /// <param name="world">The world the windows belong to.</param>
    public static void Create(World world)
    {
        if (ProfileManager.CurrentProfile.ShowInfoBar && UIManager.GetGump<InfoBarGump>() == null)
            UIManager.Add(new InfoBarGump(world) { X = 0, Y = INFO_BAR_Y });

        // The target's bar opens in the same spot, on top of this one, until either is moved.
        if (UIManager.GetGump<BaseHealthBarGump>(world.Player) == null)
        {
            BaseHealthBarGump bar = ProfileManager.CurrentProfile.CustomBarsToggled
                ? new HealthBarGumpCustom(world, world.Player)
                : new HealthBarGump(world, world.Player);

            bar.Location = Profile.DefaultHealthBarPos;
            UIManager.Add(bar);
        }

        if (UIManager.GetGump<ActionBarGump>() == null)
        {
            ActionBarGump bar = ActionBarGump.Create(
                world,
                TazLang.Get("actionbar_startername", "Action Bar - Right click to configure"),
                ACTION_BAR_COLUMNS
            );

            for (int i = 0; i < _startingItems.Length; i++)
                bar.GetActionItem(i)?.SetGraphic(_startingItems[i], 0);

            // The number keys' codes run in order, as their characters do.
            for (int i = 0; i < ACTION_BAR_COLUMNS; i++)
                bar.SetCellHotkey(i, new HotkeyBinding { Key = SDL.SDL_Keycode.SDLK_1 + (uint)i });

            bar.RefreshHotkeyLabels();
        }
    }
}
