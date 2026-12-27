using ClassicUO.Game.UI;
using ClassicUO.Game.UI.Controls;
using Microsoft.Xna.Framework;
using Xunit;

namespace ClassicUO.UnitTests.Game.UI;

public class WindowSpotsTests
{
    private static Area Window(int x, int y) => new() { X = x, Y = y, Width = 300, Height = 200 };

    [Fact]
    public void SmallerThenLarger_PutsTheWindowBack()
    {
        Area window = Window(1500, 800);

        WindowSpots.Fit([window], 800, 600);
        Assert.Equal(new Point(500, 400), window.Location);
        Assert.Equal(new Point(1500, 800), WindowSpots.HomeOf(window));

        WindowSpots.Fit([window], 1000, 700);
        Assert.Equal(new Point(700, 500), window.Location);

        WindowSpots.Fit([window], 1920, 1080);
        Assert.Equal(new Point(1500, 800), window.Location);
    }

    [Fact]
    public void MovedWhileSmall_StaysWhereItWasPut()
    {
        Area window = Window(1500, 800);

        WindowSpots.Fit([window], 800, 600);
        window.Location = new Point(100, 100);
        WindowSpots.Fit([window], 1920, 1080);

        Assert.Equal(new Point(100, 100), window.Location);
    }

    [Fact]
    public void AlwaysInside_NeverMoves()
    {
        Area window = Window(50, 60);

        WindowSpots.Fit([window], 800, 600);

        Assert.Equal(new Point(50, 60), window.Location);
        Assert.Equal(new Point(50, 60), WindowSpots.HomeOf(window));
    }
}
