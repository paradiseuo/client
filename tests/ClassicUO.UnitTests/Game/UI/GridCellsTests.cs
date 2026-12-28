using ClassicUO.Game.UI.Gumps.GridContainers;
using FluentAssertions;
using Microsoft.Xna.Framework;
using Xunit;

namespace ClassicUO.UnitTests.Game.UI;

/// <summary>Covers the sizes that a grid container's window snaps to.</summary>
public class GridCellsTests
{
    private static readonly GridFrame _frame = new(50, 10);

    [Theory]
    [InlineData(false, 276, 295)]
    [InlineData(true, 290, 295)]
    public void SizeOf_LeavesRoomForTheScrollBarOnlyWhenThereIsOne(bool hasScrollBar, int width, int height) =>
        _frame.SizeOf(new GridCells(5, 5), hasScrollBar).Should().Be(new Point(width, height));

    [Fact]
    public void Within_GivesBackTheCellsAWindowWasMadeFor()
    {
        // Every scale the options allow, with the thinnest and thickest borders
        for (int cellSize = 25; cellSize <= 100; cellSize++)
        {
            foreach (int border in new[] { 4, 26 })
            {
                var frame = new GridFrame(cellSize, border);
                var cells = new GridCells(7, 3);

                frame.Within(frame.SizeOf(cells, false)).Should().Be(cells);
                frame.Within(frame.SizeOf(cells, true)).Should().Be(cells);
            }
        }
    }

    [Theory]
    [InlineData(-25, 5)]
    [InlineData(-26, 4)]
    [InlineData(25, 5)]
    [InlineData(26, 6)]
    public void Nearest_SnapsToTheClosestColumnAndRow(int dragged, int expected)
    {
        Point size = _frame.SizeOf(new GridCells(5, 5), false);

        _frame.Nearest(new Point(size.X + dragged, size.Y + dragged), _ => false).Should().Be(new GridCells(expected, expected));
    }

    [Fact]
    public void Nearest_CountsTheScrollBarOnceTheItemsNeedOne()
    {
        // 30 items
        bool NeedsScrollBar(GridCells cells) => (30 + cells.Columns - 1) / cells.Columns > cells.Rows;

        Point size = _frame.SizeOf(new GridCells(5, 4), true);
        GridCells cells = _frame.Nearest(size, NeedsScrollBar);

        cells.Should().Be(new GridCells(5, 4));
        _frame.SizeOf(cells, NeedsScrollBar(cells)).Should().Be(size);
    }

    [Fact]
    public void Cells_StayWithinTheirLimits()
    {
        new GridCells(0, 0).Should().Be(GridCells.Smallest);
        new GridCells(100, 100).Count.Should().Be(GridCells.MAX_CELLS);
    }
}
