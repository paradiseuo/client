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
            (Felucca, 1138, 2217, "lever"), // in the Hedge Maze, where the server's own lever moves
            (Felucca, 5172, 1589, "moongate"), // the Star Room's gate, in Terathan Keep Underground

            // The armor in Strength and Steel, in Britain: three pieces on the walls, then six in the case
            (Felucca, 1480, 1581, "chainmail tunic"),
            (Felucca, 1482, 1580, "leather tunic"),
            (Felucca, 1484, 1580, "ringmail armor"),
            (Felucca, 1482, 1581, "platemail"),
            (Felucca, 1483, 1581, "ringmail tunic"),
            (Felucca, 1484, 1581, "leather gloves"),
            (Felucca, 1482, 1582, "plate helm"),
            (Felucca, 1483, 1582, "chainmail leggings"),
            (Felucca, 1484, 1582, "studded tunic"),
        };

        // Pieces found by name anywhere in a box, corners included, for one whose name nothing else there shares.
        private static readonly (int Map, int Left, int Top, int Right, int Bottom, string Name)[] _areas =
        {
            (Felucca, 5165, 1581, 5175, 1591, "brazier"), // under the arch on Terathan Keep Underground's pavilion
        };

        /// <summary>Whether a piece of the map is one the shard hides.</summary>
        /// <param name="map">The map's number.</param>
        /// <param name="x">The piece's tile, from west to east.</param>
        /// <param name="y">The piece's tile, from north to south.</param>
        /// <param name="graphic">The piece's art.</param>
        /// <returns>True when it should never be drawn.</returns>
        public static bool Contains(int map, int x, int y, ushort graphic)
        {
            foreach ((int pieceMap, int pieceX, int pieceY, string name) in _pieces)
            {
                if (x == pieceX && y == pieceY && map == pieceMap && IsNamed(graphic, name))
                    return true;
            }

            foreach ((int areaMap, int left, int top, int right, int bottom, string name) in _areas)
            {
                bool inside = x >= left && x <= right && y >= top && y <= bottom && map == areaMap;

                if (inside && IsNamed(graphic, name))
                    return true;
            }

            return false;
        }

        private static bool IsNamed(ushort graphic, string name)
        {
            string tileName = Client.Game.UO.FileManager.TileData.StaticData[graphic].Name;

            return tileName != null && tileName.Contains(name, StringComparison.OrdinalIgnoreCase);
        }
    }
}
