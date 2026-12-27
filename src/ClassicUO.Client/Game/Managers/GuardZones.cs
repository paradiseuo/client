#nullable enable

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using ClassicUO.Utility.Logging;
using Microsoft.Xna.Framework;

namespace ClassicUO.Game.Managers;

/// <summary>
/// The outline of every place the town guards protect, read from a file shipped alongside the bundled markers.
/// </summary>
/// <remarks>
/// Each line is <c>box &lt;west&gt; &lt;north&gt; &lt;east&gt; &lt;south&gt;</c>, in world coordinates, where the east and south
/// edges are the first tile outside the box. Boxes that touch or overlap share one outline. Blank lines and lines starting
/// with <c>#</c> are ignored.
/// </remarks>
internal sealed class GuardZones
{
    #region Private members

    /// <summary>Name of the guard zone file inside the bundled markers folder.</summary>
    private const string FILE_NAME = "GuardZones.txt";

    private const char COMMENT_PREFIX = '#';

    private static readonly char[] _separators = { ' ', '\t' };

    #endregion

    #region Public accessors

    /// <summary>The zones cover Felucca, the only map the shard uses.</summary>
    public const int MAP_INDEX = 0;

    /// <summary>Every straight stretch of the outline.</summary>
    public IReadOnlyList<Edge> Edges { get; private init; } = Array.Empty<Edge>();

    #endregion

    #region Public methods

    /// <summary>Reads the guard zone file from a folder.</summary>
    /// <param name="folderPath">Folder holding the bundled marker files.</param>
    /// <returns>The zones; empty when the file is missing or unreadable.</returns>
    public static GuardZones Load(string folderPath)
    {
        string path = Path.Combine(folderPath, FILE_NAME);

        if (!File.Exists(path))
            return new GuardZones();

        try
        {
            return Parse(File.ReadAllLines(path));
        }
        catch (Exception e)
        {
            Log.Error($"Failed to read guard zones {path}: {e}");

            return new GuardZones();
        }
    }

    /// <summary>Reads zones from the lines of a guard zone file. Malformed lines are logged and skipped.</summary>
    public static GuardZones Parse(IEnumerable<string> lines)
    {
        var boxes = new List<Rectangle>();

        foreach (string rawLine in lines)
        {
            string line = rawLine.Trim();

            if (line.Length == 0 || line[0] == COMMENT_PREFIX)
                continue;

            if (TryReadBox(line, out Rectangle box))
                boxes.Add(box);
            else
                Log.Warn($"Skipping malformed guard zone line: \"{line}\"");
        }

        return new GuardZones { Edges = FindOutline(boxes) };
    }

    #endregion

    #region Private methods

    private static bool TryReadBox(string line, out Rectangle box)
    {
        box = Rectangle.Empty;
        string[] words = line.Split(_separators, StringSplitOptions.RemoveEmptyEntries);
        int[] edges = new int[4];

        if (words.Length != edges.Length + 1 || words[0] != "box")
            return false;

        for (int i = 0; i < edges.Length; i++)
        {
            if (!int.TryParse(words[i + 1], NumberStyles.Integer, CultureInfo.InvariantCulture, out edges[i]))
                return false;
        }

        box = new Rectangle(edges[0], edges[1], edges[2] - edges[0], edges[3] - edges[1]);

        return box.Width > 0 && box.Height > 0;
    }

    /// <summary>Finds the outline of all the boxes together, leaving out every line that runs inside another box.</summary>
    private static List<Edge> FindOutline(List<Rectangle> boxes)
    {
        int[] columns = boxes.SelectMany(box => new[] { box.Left, box.Right }).Distinct().Order().ToArray();
        int[] rows = boxes.SelectMany(box => new[] { box.Top, box.Bottom }).Distinct().Order().ToArray();
        bool[,] guarded = FillCells(boxes, columns, rows);
        var edges = new List<Edge>();

        AddEdges(edges, rows, columns, (row, column) => IsGuarded(guarded, column, row), true);
        AddEdges(edges, columns, rows, (column, row) => IsGuarded(guarded, column, row), false);

        return edges;
    }

    /// <summary>Marks which cells, between one box edge and the next, are inside any box.</summary>
    private static bool[,] FillCells(List<Rectangle> boxes, int[] columns, int[] rows)
    {
        bool[,] guarded = new bool[columns.Length, rows.Length];

        foreach (Rectangle box in boxes)
        {
            for (int column = Array.BinarySearch(columns, box.Left); columns[column] < box.Right; column++)
            {
                for (int row = Array.BinarySearch(rows, box.Top); rows[row] < box.Bottom; row++)
                    guarded[column, row] = true;
            }
        }

        return guarded;
    }

    private static bool IsGuarded(bool[,] guarded, int column, int row) => column >= 0 && row >= 0 && guarded[column, row];

    /// <summary>Adds the outline's lines in one direction.</summary>
    /// <param name="edges">The list to add to.</param>
    /// <param name="lines">Where the lines can be, across their direction.</param>
    /// <param name="stops">Where the lines can start and end, along their direction.</param>
    /// <param name="isGuarded">Whether the cell after a line and a stop is guarded.</param>
    /// <param name="horizontal">Whether the lines run from west to east, rather than from north to south.</param>
    private static void AddEdges(List<Edge> edges, int[] lines, int[] stops, Func<int, int, bool> isGuarded, bool horizontal)
    {
        for (int line = 0; line < lines.Length; line++)
        {
            int start = 0;

            while (start < stops.Length - 1)
            {
                bool before = isGuarded(line - 1, start);
                bool after = isGuarded(line, start);
                int end = start + 1;

                if (before != after)
                {
                    while (end < stops.Length - 1 && isGuarded(line - 1, end) == before && isGuarded(line, end) == after)
                        end++;

                    int inside = after ? lines[line] : lines[line] - 1;
                    int length = stops[end] - stops[start];

                    edges.Add(horizontal
                        ? new Edge(stops[start], lines[line], length, 0, new Point(stops[start], inside))
                        : new Edge(lines[line], stops[start], 0, length, new Point(inside, stops[start])));
                }

                start = end;
            }
        }
    }

    #endregion

    /// <summary>One straight stretch of the outline, along the tiles' own edges.</summary>
    /// <param name="X">The west edge of the tile it starts at.</param>
    /// <param name="Y">The north edge of the tile it starts at.</param>
    /// <param name="Width">How many tiles it runs east.</param>
    /// <param name="Height">How many tiles it runs south.</param>
    /// <param name="Inside">The guarded tile beside its start, which is always on the same map page as the zone.</param>
    internal readonly record struct Edge(int X, int Y, int Width, int Height, Point Inside);
}
