using ClassicUO.Game.Managers;
using FluentAssertions;
using Microsoft.Xna.Framework;
using Xunit;

namespace ClassicUO.UnitTests.Game.Managers;

public class ReadableHuesTests
{
    private const ushort DARK_RED = 10;
    private const ushort RED = 11;
    private const ushort DARK_BLUE = 20;
    private const ushort LIGHT_BLUE = 21;
    private const ushort DARK_GRAY = 30;
    private const ushort LIGHT_GRAY = 31;
    private const ushort GREEN = 41;
    private const ushort NOT_A_DYE = 5000;

    [Theory]
    [InlineData(DARK_RED, RED)]
    [InlineData(DARK_BLUE, LIGHT_BLUE)]
    [InlineData(DARK_GRAY, LIGHT_GRAY)]
    [InlineData(NOT_A_DYE, LIGHT_GRAY)] // Drawn in black
    [InlineData(RED, RED)]
    [InlineData(LIGHT_BLUE, LIGHT_BLUE)]
    [InlineData(GREEN, GREEN)]
    public void Pick_LightensOnlyDarkHues_AndKeepsTheirColor(ushort hue, ushort expected) =>
        ReadableHues.Pick(hue, ColorOf).Should().Be(expected);

    [Fact]
    public void Pick_WithNothingReadable_KeepsTheHue() => ReadableHues.Pick(DARK_RED, _ => Color.Black).Should().Be(DARK_RED);

    private static Color ColorOf(ushort hue) => hue switch
    {
        DARK_RED => new Color(70, 0, 0),
        RED => new Color(255, 60, 60),
        DARK_BLUE => new Color(0, 0, 90),
        LIGHT_BLUE => new Color(110, 110, 255),
        DARK_GRAY => new Color(40, 40, 40),
        LIGHT_GRAY => new Color(125, 125, 125),
        GREEN => new Color(40, 220, 40),
        _ => Color.Black
    };
}
