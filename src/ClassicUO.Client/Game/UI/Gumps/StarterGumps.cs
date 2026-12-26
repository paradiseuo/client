#nullable enable

using ClassicUO.Configuration;
using ClassicUO.Game.Managers;

namespace ClassicUO.Game.UI.Gumps;

/// <summary>
/// Opens the windows a character starts with on its first login: the world map, one empty action bar, and the info bar
/// if the profile shows it. All are then saved with the character's window layout, so a player who closes one keeps it closed.
/// </summary>
internal static class StarterGumps
{
    /// <summary>Puts the info bar just below the top bar.</summary>
    private const int INFO_BAR_Y = 30;

    /// <summary>Gap between the world map and the top and right edges, clear of the top bar's row.</summary>
    private const int WORLD_MAP_MARGIN = 30;

    /// <summary>Gap between the bottom of the window and the starter action bar.</summary>
    private const int ACTION_BAR_BOTTOM_MARGIN = 60;

    /// <summary>Wider than a normal new bar, for extra room and so the configure hint in its name fits.</summary>
    private const int ACTION_BAR_COLUMNS = 8;

    /// <summary>Creates the starter windows that are not already open. Call after the saved gumps are restored.</summary>
    /// <param name="world">The world the windows belong to.</param>
    public static void Create(World world)
    {
        if (ProfileManager.CurrentProfile.ShowInfoBar && UIManager.GetGump<InfoBarGump>() == null)
            UIManager.Add(new InfoBarGump(world) { X = 0, Y = INFO_BAR_Y });

        if (UIManager.GetGump<WorldMapGump>() == null)
        {
            // Its size and zoom are the profile's defaults, so the map a player opens later matches this one.
            var worldMap = new WorldMapGump(world);
            worldMap.X = ScaleHelper.LogicalWindowWidth - worldMap.Width - WORLD_MAP_MARGIN;
            worldMap.Y = WORLD_MAP_MARGIN;
            worldMap.SetInScreen();
            UIManager.Add(worldMap);
        }

        if (UIManager.GetGump<ActionBarGump>() == null)
        {
            ActionBarGump bar = ActionBarGump.Create(
                world,
                TazLang.Get("actionbar_startername", "Action Bar - Right Click to Configure"),
                ACTION_BAR_COLUMNS
            );
            bar.X = (ScaleHelper.LogicalWindowWidth - bar.Width) / 2;
            bar.Y = ScaleHelper.LogicalWindowHeight - bar.Height - ACTION_BAR_BOTTOM_MARGIN;
            bar.SetInScreen();
        }
    }
}
