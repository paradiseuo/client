using ClassicUO.Game.UI.Controls;
using FluentAssertions;
using Microsoft.Xna.Framework;
using Xunit;

namespace ClassicUO.UnitTests.Game.UI;

public class FittedArtTests
{
    [Theory]
    [InlineData(30, 20, 4, 9, 30, 20)] // Fits as it is
    [InlineData(76, 38, 0, 9, 38, 19)] // Too wide, so it shrinks
    [InlineData(19, 76, 14, 0, 9, 38)] // Too tall, so it shrinks
    [InlineData(17, 10, 2, 9, 34, 20)] // Small enough to double
    public void Fit_CentersArtInsideTheBox(int artWidth, int artHeight, int x, int y, int width, int height)
    {
        FittedArt.Fit(artWidth, artHeight, 38, 38).Should().Be(new Rectangle(x, y, width, height));
    }
}
