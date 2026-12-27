using ClassicUO.Game.UI;
using Microsoft.Xna.Framework;
using Xunit;

namespace ClassicUO.UnitTests.Game;

public class ScreenEdgesTests
{
    [Theory]
    [InlineData(100, 100, 100, 100)] // already inside
    [InlineData(-50, -20, 0, 0)] // off the top left
    [InlineData(1900, -20, 1600, 0)] // off the top right
    [InlineData(1700, 1000, 1600, 880)] // off the bottom right
    public void KeepInside_MovesToTheClosestSpot(int x, int y, int expectedX, int expectedY) =>
        Assert.Equal(new Point(expectedX, expectedY), ScreenEdges.KeepInside(new Rectangle(x, y, 320, 200), 1920, 1080));

    [Fact]
    public void KeepInside_LetsAWindowWiderThanTheScreenCoverIt() =>
        Assert.Equal(new Point(-80, 0), ScreenEdges.KeepInside(new Rectangle(-200, 0, 2000, 200), 1920, 1080));

    [Fact]
    public void KeepInside_IgnoresAnUnknownScreenSize() =>
        Assert.Equal(new Point(500, 500), ScreenEdges.KeepInside(new Rectangle(500, 500, 320, 200), 0, 0));
}
