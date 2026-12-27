#nullable enable

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using ClassicUO.Utility.Logging;
using Microsoft.Xna.Framework;

namespace ClassicUO.Game.Managers;

/// <summary>
/// The world map's pages, read from a file shipped alongside the bundled markers. Lets the markers repository decide how
/// each map is laid out without a client change.
/// </summary>
/// <remarks>
/// A page starts with <c>page &lt;name&gt;</c>. The lines <c>wrap</c>, <c>unlisted</c>, and <c>allmarkers</c> turn on its
/// options. Each piece starts with <c>at &lt;x&gt; &lt;y&gt;</c>, the place on the page for the piece's northwest corner,
/// followed by one or more <c>box &lt;west&gt; &lt;north&gt; &lt;east&gt; &lt;south&gt;</c> lines, in world coordinates,
/// where the east and south edges are the first tile outside the box. A piece's boxes keep their places relative to each
/// other. Blank lines and lines starting with <c>#</c> are ignored.
/// </remarks>
internal sealed class WorldMapPages
{
    #region Private members

    /// <summary>Name of the page file inside the bundled markers folder.</summary>
    private const string FILE_NAME = "Pages.txt";

    /// <summary>The pages cover Felucca, the only map the shard uses.</summary>
    private const int PAGES_MAP_INDEX = 0;

    private const char COMMENT_PREFIX = '#';

    private static readonly char[] _separators = { ' ', '\t' };

    private readonly List<WorldMapPage> _pages = new();

    #endregion

    #region Public accessors

    /// <summary>Every page, in the file's order.</summary>
    public IReadOnlyList<WorldMapPage> Pages => _pages;

    #endregion

    #region Public methods

    /// <summary>Reads the page file from a folder.</summary>
    /// <param name="folderPath">Folder holding the bundled marker files.</param>
    /// <returns>The pages; empty, so that the full map shows, when the file is missing or unreadable.</returns>
    public static WorldMapPages Load(string folderPath)
    {
        string path = Path.Combine(folderPath, FILE_NAME);

        if (!File.Exists(path))
            return new WorldMapPages();

        try
        {
            return Parse(File.ReadAllLines(path));
        }
        catch (Exception e)
        {
            Log.Error($"Failed to read world map pages {path}: {e}");

            return new WorldMapPages();
        }
    }

    /// <summary>Reads pages from the lines of a page file. Malformed lines are logged and skipped.</summary>
    public static WorldMapPages Parse(IEnumerable<string> lines)
    {
        var result = new WorldMapPages();
        var draft = new PageDraft();

        foreach (string rawLine in lines)
        {
            string line = rawLine.Trim();

            if (line.Length == 0 || line[0] == COMMENT_PREFIX)
                continue;

            string[] words = line.Split(_separators, StringSplitOptions.RemoveEmptyEntries);

            if (words[0] == "page" && words.Length > 1)
            {
                result.AddPage(draft);
                draft = new PageDraft { Name = line[words[0].Length..].Trim() };
            }
            else if (!draft.TryReadLine(words))
            {
                Log.Warn($"Skipping malformed world map page line: \"{line}\"");
            }
        }

        result.AddPage(draft);

        return result;
    }

    /// <summary>Finds the page a spot in the world is on.</summary>
    /// <param name="mapIndex">The facet the spot is on.</param>
    /// <param name="worldX">The spot's X coordinate.</param>
    /// <param name="worldY">The spot's Y coordinate.</param>
    /// <returns>The page, or null when no page covers the spot.</returns>
    public WorldMapPage? Find(int mapIndex, int worldX, int worldY)
    {
        if (mapIndex != PAGES_MAP_INDEX)
            return null;

        foreach (WorldMapPage page in _pages)
        {
            if (page.TryToPage(worldX, worldY, out _))
                return page;
        }

        return null;
    }

    #endregion

    #region Private methods

    private void AddPage(PageDraft draft)
    {
        WorldMapPage? page = draft.Build();

        if (page != null)
            _pages.Add(page);
    }

    #endregion

    /// <summary>A page while its lines are being read.</summary>
    private sealed class PageDraft
    {
        private readonly List<Piece> _pieces = new();
        private bool _wraps;
        private bool _unlisted;
        private bool _showsAllMarkers;

        public string Name { get; init; } = string.Empty;

        /// <returns>False when the line isn't one a page can hold.</returns>
        public bool TryReadLine(string[] words)
        {
            if (Name.Length == 0)
                return false;

            switch (words[0])
            {
                case "wrap":
                    _wraps = true;

                    return true;

                case "unlisted":
                    _unlisted = true;

                    return true;

                case "allmarkers":
                    _showsAllMarkers = true;

                    return true;

                case "at" when TryReadNumbers(words, 2, out int[] corner):
                    _pieces.Add(new Piece(corner[0], corner[1]));

                    return true;

                case "box" when _pieces.Count > 0
                                && TryReadNumbers(words, 4, out int[] edges)
                                && edges[2] > edges[0]
                                && edges[3] > edges[1]:
                    _pieces[^1].Boxes.Add(new Rectangle(edges[0], edges[1], edges[2] - edges[0], edges[3] - edges[1]));

                    return true;

                default:
                    return false;
            }
        }

        /// <returns>The finished page, or null when it has no boxes.</returns>
        public WorldMapPage? Build()
        {
            var page = new WorldMapPage(Name, _wraps, !_unlisted, _showsAllMarkers);

            foreach (Piece piece in _pieces)
            {
                int west = int.MaxValue;
                int north = int.MaxValue;

                foreach (Rectangle box in piece.Boxes)
                {
                    west = Math.Min(west, box.X);
                    north = Math.Min(north, box.Y);
                }

                foreach (Rectangle box in piece.Boxes)
                    page.AddBox(box, piece.X + box.X - west, piece.Y + box.Y - north);
            }

            return page.Boxes.Count > 0 ? page : null;
        }

        private static bool TryReadNumbers(string[] words, int count, out int[] numbers)
        {
            numbers = new int[count];

            if (words.Length != count + 1)
                return false;

            for (int i = 0; i < count; i++)
            {
                if (!int.TryParse(words[i + 1], NumberStyles.Integer, CultureInfo.InvariantCulture, out numbers[i]))
                    return false;
            }

            return true;
        }

        private sealed record Piece(int X, int Y)
        {
            public List<Rectangle> Boxes { get; } = new();
        }
    }
}
