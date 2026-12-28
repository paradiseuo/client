#nullable enable

using Microsoft.Xna.Framework;

namespace ClassicUO.Game.UI.Gumps;

/// <summary>Where the health bars first open: the player's own under the menu bar, and the target's to its right.</summary>
internal static class HealthBarSpots
{
    private const int TOP = 35;

    /// <summary>The space between the screen's edge and the player's bar, and between that and the target's.</summary>
    private const int GAP = 10;

    public static Point Player => new(GAP, TOP);

    /// <summary>Gets where the target's bar opens.</summary>
    /// <param name="saved">Where the player last dragged it to, or zero if they never have.</param>
    /// <param name="barWidth">How wide a health bar is, which depends on the kind that the player uses.</param>
    public static Point GetTarget(Point saved, int barWidth) =>
        saved == Point.Zero ? new Point(GAP + barWidth + GAP, TOP) : saved;
}
