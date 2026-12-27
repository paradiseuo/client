#nullable enable

using ClassicUO.Game.GameObjects;
using ClassicUO.Game.UI.Gumps;

namespace ClassicUO.Game.Managers;

/// <summary>
///     Learns what's in the backpack at login without showing its window. The server only sends a container's contents
///     when it's opened, so action bars can't count or use anything in the backpack until then.
/// </summary>
internal static class QuietBackpack
{
    /// <summary>How long to wait for the server's answer, in milliseconds. Past it, the backpack opens as usual.</summary>
    private const int TIMEOUT = 5000;

    private static uint _serial;
    private static uint _expires;

    /// <summary>Asks for the backpack's contents, unless its window is already open or opening.</summary>
    /// <param name="world">The world the player is in.</param>
    public static void Request(World world)
    {
        if (world.Player?.Backpack is not { } backpack)
            return;

        if (UIManager.GetGump<GridContainer>(backpack.Serial) != null || UIManager.GetGump<ContainerGump>(backpack.Serial) != null)
            return;

        _serial = backpack.Serial;
        _expires = Time.Ticks + TIMEOUT;
        ObjectActionQueue.Instance.Enqueue(ObjectActionQueueItem.DoubleClick(backpack.Serial), ActionPriority.UseItem);
    }

    /// <summary>Shows the window after all, for a player who opens the backpack before the answer comes.</summary>
    public static void Cancel() => _serial = 0;

    /// <summary>Tells whether a container the server just opened is the one asked for quietly. True only once.</summary>
    /// <param name="serial">The container's serial.</param>
    public static bool Claim(uint serial)
    {
        if (_serial == 0 || _serial != serial)
            return false;

        _serial = 0;

        return Time.Ticks <= _expires;
    }
}
