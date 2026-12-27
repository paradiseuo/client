#nullable enable

using System;
using Microsoft.Xna.Framework;

namespace ClassicUO.Game.UI;

/// <summary>Keeps windows from being left past the edges of the game window.</summary>
public static class ScreenEdges
{
    /// <summary>Finds the closest spot where the whole window shows.</summary>
    /// <param name="window">The window's place and size, in logical pixels.</param>
    public static Point KeepInside(Rectangle window) =>
        KeepInside(window, ScaleHelper.LogicalWindowWidth, ScaleHelper.LogicalWindowHeight);

    /// <summary>Finds the closest spot where the whole window shows on a screen of a given size.</summary>
    /// <param name="window">The window's place and size.</param>
    /// <param name="screenWidth">The screen's width. The window isn't moved sideways if this is 0.</param>
    /// <param name="screenHeight">The screen's height. The window isn't moved up or down if this is 0.</param>
    public static Point KeepInside(Rectangle window, int screenWidth, int screenHeight) =>
        new(KeepInside(window.X, window.Width, screenWidth), KeepInside(window.Y, window.Height, screenHeight));

    private static int KeepInside(int start, int length, int screen)
    {
        if (screen <= 0)
            return start;

        // A window longer than the screen can't fit, so it only has to cover the screen.
        int spare = screen - length;

        return Math.Clamp(start, Math.Min(0, spare), Math.Max(0, spare));
    }
}
