#nullable enable

namespace ClassicUO.Game.Map;

/// <summary>
/// Pieces built into the map files that their own floor is drawn over, because both sit at the same height. They stay where
/// they are, and are only drawn later.
/// </summary>
internal static class RaisedMapPieces
{
    /// <summary>How much later a raised piece is drawn, in steps of height. It's still behind anything standing on it.</summary>
    internal const short RAISE = 2;

    private const int Felucca = 0;
    private const ushort Brazier = 0x0E33;

    // The braziers along the northwest wall of the room at the far end of Terathan Keep Underground.
    private static readonly (int Map, int X, int Y, ushort Graphic)[] _pieces =
    [
        (Felucca, 5136, 1763, Brazier),
        (Felucca, 5142, 1757, Brazier)
    ];

    /// <summary>Whether a piece of the map is one to draw over its floor.</summary>
    /// <param name="map">The map's number.</param>
    /// <param name="x">The piece's tile, from west to east.</param>
    /// <param name="y">The piece's tile, from north to south.</param>
    /// <param name="graphic">The piece's art.</param>
    /// <returns>True when it's drawn later than its height says.</returns>
    public static bool Contains(int map, int x, int y, ushort graphic)
    {
        foreach ((int pieceMap, int pieceX, int pieceY, ushort pieceGraphic) in _pieces)
        {
            if (x == pieceX && y == pieceY && graphic == pieceGraphic && map == pieceMap)
                return true;
        }

        return false;
    }
}
