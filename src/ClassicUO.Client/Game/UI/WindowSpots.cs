#nullable enable

using System.Collections.Generic;
using System.Runtime.CompilerServices;
using ClassicUO.Game.Managers;
using ClassicUO.Game.UI.Controls;
using ClassicUO.Game.UI.Gumps;
using Microsoft.Xna.Framework;

namespace ClassicUO.Game.UI;

/// <summary>
///     Keeps every window on screen when the game window changes size, and remembers where each one was. A window pushed
///     inside a smaller game window goes back to its own spot as soon as that fits again, unless it has been moved since.
/// </summary>
internal static class WindowSpots
{
    private sealed record Pushed(Point Home, Point Spot);

    private static readonly ConditionalWeakTable<IGui, Pushed> _pushed = new();

    /// <summary>Gets the spot a window belongs at, which is where it is unless a small game window pushed it.</summary>
    /// <param name="window">The window.</param>
    public static Point HomeOf(IGui window)
    {
        var spot = new Point(window.X, window.Y);

        return _pushed.TryGetValue(window, out Pushed? pushed) && pushed.Spot == spot ? pushed.Home : spot;
    }

    /// <summary>Puts each window at its own spot, or the closest one where all of it shows.</summary>
    /// <param name="windows">The windows. Those attached to each other move as one.</param>
    /// <param name="screenWidth">The game window's width, in logical pixels.</param>
    /// <param name="screenHeight">The game window's height, in logical pixels.</param>
    public static void Fit(IEnumerable<IGui> windows, int screenWidth, int screenHeight)
    {
        var groups = new Dictionary<object, List<IGui>>();

        foreach (IGui window in windows)
        {
            object key = window is AnchorableGump gump && UIManager.AnchorManager[gump] is { } group ? group : window;

            if (!groups.TryGetValue(key, out List<IGui>? members))
                groups[key] = members = [];

            members.Add(window);
        }

        foreach (List<IGui> members in groups.Values)
        {
            Rectangle area = HomeArea(members[0]);

            for (int i = 1; i < members.Count; i++)
                area = Rectangle.Union(area, HomeArea(members[i]));

            Point push = ScreenEdges.KeepInside(area, screenWidth, screenHeight) - area.Location;

            foreach (IGui window in members)
                Place(window, HomeOf(window), push);
        }
    }

    /// <summary>Does the same for one window that isn't attached to others. Cheap enough to call every update.</summary>
    /// <param name="window">The window.</param>
    public static void Fit(IGui window)
    {
        Rectangle area = HomeArea(window);
        Place(window, area.Location, ScreenEdges.KeepInside(area) - area.Location);
    }

    private static Rectangle HomeArea(IGui window)
    {
        Point home = HomeOf(window);

        return new Rectangle(home.X, home.Y, window.Width, window.Height);
    }

    private static void Place(IGui window, Point home, Point push)
    {
        Point spot = home + push;

        if (window.X != spot.X || window.Y != spot.Y)
        {
            // Set without the usual move events: some windows save their place on those, and this one isn't theirs.
            if (window is MyraControl myra)
                myra.SetPosition(spot.X, spot.Y);
            else
                window.Location = spot;
        }

        if (push == Point.Zero)
            _pushed.Remove(window);
        else if (!_pushed.TryGetValue(window, out Pushed? pushed) || pushed.Home != home || pushed.Spot != spot)
            _pushed.AddOrUpdate(window, new Pushed(home, spot));
    }
}
