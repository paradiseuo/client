#nullable enable

using System;
using ClassicUO.Game.UI.Controls;
using Microsoft.Xna.Framework;

namespace ClassicUO.Game.UI.Gumps.GridContainers;

/// <summary>How many columns and rows of cells a grid container shows at once.</summary>
internal readonly record struct GridCells
{
    public const int MIN_COLUMNS = 2;
    public const int MIN_ROWS = 1;

    /// <summary>The most cells a window can show. It's far more than a container holds.</summary>
    public const int MAX_CELLS = 400;

    public static GridCells Smallest => new(MIN_COLUMNS, MIN_ROWS);

    public GridCells(int columns, int rows)
    {
        Columns = Math.Clamp(columns, MIN_COLUMNS, MAX_CELLS);
        Rows = Math.Clamp(rows, MIN_ROWS, MAX_CELLS / Columns);
    }

    public int Columns { get; }
    public int Rows { get; }
    public int Count => Columns * Rows;
}

/// <summary>Works out the window that goes around a number of cells, with no room left over, and the other way around.</summary>
/// <param name="CellSize">The width and height of a cell.</param>
/// <param name="Border">The width of the window's border.</param>
internal readonly record struct GridFrame(int CellSize, int Border)
{
    private int ColumnWidth => CellSize + GridContainer.X_SPACING;
    private int RowHeight => CellSize + GridContainer.Y_SPACING;

    // There's a gap before the first column, as well as after each one.
    private int WidthAround => Border * 2 + GridContainer.X_SPACING;
    private int HeightAround => Border * 2 + GridContainer.TOP_BAR_HEIGHT;

    /// <summary>The window's size around these cells.</summary>
    /// <param name="cells">The cells to show.</param>
    /// <param name="hasScrollBar">Whether the scroll bar needs room beside them.</param>
    public Point SizeOf(GridCells cells, bool hasScrollBar) => new
    (
        WidthAround + cells.Columns * ColumnWidth + (hasScrollBar ? GridScrollArea.SCROLLBAR_WIDTH : 0),
        HeightAround + cells.Rows * RowHeight
    );

    /// <summary>
    /// The whole cells that fit in a window. The scroll bar is narrower than any cell, so a window from
    /// <see cref="SizeOf"/> gives its own cells back, with or without one.
    /// </summary>
    public GridCells Within(Point size) => new((size.X - WidthAround) / ColumnWidth, (size.Y - HeightAround) / RowHeight);

    /// <summary>The cells whose window is nearest to a size, such as the one the player is dragging it to.</summary>
    /// <param name="size">The size to come near.</param>
    /// <param name="needsScrollBar">Whether the items call for a scroll bar in a window of the cells given.</param>
    public GridCells Nearest(Point size, Func<GridCells, bool> needsScrollBar)
    {
        int width = size.X - WidthAround;
        int rows = Round(size.Y - HeightAround, RowHeight);
        var cells = new GridCells(Round(width, ColumnWidth), rows);

        return needsScrollBar(cells) ? new GridCells(Round(width - GridScrollArea.SCROLLBAR_WIDTH, ColumnWidth), rows) : cells;
    }

    private static int Round(int length, int step) => (length + step / 2) / step;
}
