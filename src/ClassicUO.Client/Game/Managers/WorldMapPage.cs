#nullable enable

using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace ClassicUO.Game.Managers;

/// <summary>
/// One map the player can look at in the world map window, such as Britannia or a dungeon. It's made of boxes cut from
/// the full map, each moved to its own place on the page, so a dungeon's floors can sit side by side.
/// </summary>
internal sealed class WorldMapPage
{
    #region Private members

    private readonly List<Box> _boxes = new();

    #endregion

    #region Constructor

    /// <param name="name">Name shown in the list of maps.</param>
    /// <param name="wraps">Whether the page repeats past its edges.</param>
    /// <param name="listed">Whether the player can pick the page from the list.</param>
    /// <param name="showsAllMarkers">Whether every marker group shows at every zoom.</param>
    public WorldMapPage(string name, bool wraps, bool listed, bool showsAllMarkers)
    {
        Name = name;
        Wraps = wraps;
        Listed = listed;
        ShowsAllMarkers = showsAllMarkers;
    }

    #endregion

    #region Public accessors

    /// <summary>Name shown in the list of maps.</summary>
    public string Name { get; }

    /// <summary>Whether the page repeats past its edges, as the sea does around Britannia.</summary>
    public bool Wraps { get; }

    /// <summary>Whether the player can pick the page from the list. An unlisted page still shows to a player standing in it.</summary>
    public bool Listed { get; }

    /// <summary>Whether every marker group shows at every zoom, for pages small enough to have room for them.</summary>
    public bool ShowsAllMarkers { get; }

    /// <summary>Page size in tiles, up to the far edge of its last box.</summary>
    public int Width { get; private set; }

    /// <inheritdoc cref="Width"/>
    public int Height { get; private set; }

    /// <summary>The boxes that make up the page.</summary>
    public IReadOnlyList<Box> Boxes => _boxes;

    #endregion

    #region Public methods

    /// <summary>Adds a box of the full map to the page.</summary>
    /// <param name="source">The box on the full map, in tiles.</param>
    /// <param name="pageX">Where its west edge goes on the page.</param>
    /// <param name="pageY">Where its north edge goes on the page.</param>
    public void AddBox(Rectangle source, int pageX, int pageY)
    {
        _boxes.Add(new Box(source, pageX, pageY));
        Width = Math.Max(Width, pageX + source.Width);
        Height = Math.Max(Height, pageY + source.Height);
    }

    /// <summary>Finds where a spot in the world is on this page.</summary>
    /// <returns>False when the spot isn't on the page.</returns>
    public bool TryToPage(int worldX, int worldY, out Point page)
    {
        foreach (Box box in _boxes)
        {
            if (box.Source.Contains(worldX, worldY))
            {
                page = new Point(worldX - box.Source.X + box.PageX, worldY - box.Source.Y + box.PageY);

                return true;
            }
        }

        page = Point.Zero;

        return false;
    }

    /// <summary>Finds which spot in the world is drawn at a spot on this page.</summary>
    /// <returns>False for the black space between boxes.</returns>
    public bool TryToWorld(int pageX, int pageY, out Point world)
    {
        Point spot = Wrap(new Point(pageX, pageY));

        foreach (Box box in _boxes)
        {
            int offsetX = spot.X - box.PageX;
            int offsetY = spot.Y - box.PageY;

            if (offsetX >= 0 && offsetY >= 0 && offsetX < box.Source.Width && offsetY < box.Source.Height)
            {
                world = new Point(box.Source.X + offsetX, box.Source.Y + offsetY);

                return true;
            }
        }

        world = Point.Zero;

        return false;
    }

    /// <summary>
    /// How far a page spot is from the view's center. On a wrapping page, this goes to the nearest copy of the spot, so
    /// each spot is drawn exactly once.
    /// </summary>
    public Point OffsetFrom(Point center, Point spot)
    {
        int offsetX = spot.X - center.X;
        int offsetY = spot.Y - center.Y;

        return Wraps ? new Point(NearestCopy(offsetX, Width), NearestCopy(offsetY, Height)) : new Point(offsetX, offsetY);
    }

    /// <summary>Brings a dragged center back onto the page: around to the other side when it wraps, or to the edge.</summary>
    public Point KeepOnPage(Point center) =>
        Wraps ? Wrap(center) : new Point(Math.Clamp(center.X, 0, Width), Math.Clamp(center.Y, 0, Height));

    #endregion

    #region Private methods

    private Point Wrap(Point spot) => Wraps ? new Point(Modulo(spot.X, Width), Modulo(spot.Y, Height)) : spot;

    /// <summary>Moves an offset by whole pages into the range from half a page back to half a page ahead.</summary>
    private static int NearestCopy(int offset, int size) => Modulo(offset + size / 2, size) - size / 2;

    private static int Modulo(int value, int size) => size <= 0 ? value : (value % size + size) % size;

    #endregion

    /// <summary>A box of the full map and where its northwest corner sits on the page.</summary>
    public readonly record struct Box(Rectangle Source, int PageX, int PageY);
}
