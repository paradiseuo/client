// SPDX-License-Identifier: BSD-2-Clause

using System;

namespace ClassicUO.Game.Map
{
    /// <summary>
    /// Pieces built into the map files that the shard doesn't want seen. They aren't items, so the server can't remove them,
    /// and every player has their own copy of the files.
    /// </summary>
    internal static class HiddenMapPieces
    {
        private const int Felucca = 0;

        // Each is found by its tile and its name, so a floor under it stays.
        private static readonly (int Map, int X, int Y, string Name)[] _pieces =
        {
            (Felucca, 5172, 1589, "moongate"), // the Star Room's gate, in Terathan Keep Underground
        };

        public static bool Contains(int map, int x, int y, ushort graphic)
        {
            foreach ((int pieceMap, int pieceX, int pieceY, string name) in _pieces)
            {
                if (x == pieceX && y == pieceY && map == pieceMap)
                {
                    string tileName = Client.Game.UO.FileManager.TileData.StaticData[graphic].Name;

                    if (tileName != null && tileName.Contains(name, StringComparison.OrdinalIgnoreCase))
                        return true;
                }
            }

            return false;
        }
    }
}
