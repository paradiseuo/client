#nullable enable

using System.Linq;
using ClassicUO.Game.UI.Controls;
using FluentAssertions;
using Microsoft.Xna.Framework;
using Xunit;

namespace ClassicUO.UnitTests.Game.UI;

/// <summary>Covers that a scaled button keeps every stroke of its letters the same width.</summary>
public class PaperdollButtonArtTests
{
    private const uint WHITE = 0xFFFFFFFF;

    [Theory]
    [InlineData(9)]
    [InlineData(13)]
    [InlineData(17)]
    public void StrokesOfOneWidthStayEqual(int newWidth)
    {
        // Three strokes a pixel wide, with room between them.
        uint[] pixels = [0, WHITE, 0, 0, WHITE, 0, 0, WHITE, 0];

        float[] shades = PaperdollButtonArt.Resize(pixels, 9, 1, newWidth, 1)
            .Select(pixel => new Color { PackedValue = pixel }.A / 255f)
            .ToArray();
        float expected = newWidth / 9f;

        for (int stroke = 0; stroke < 3; stroke++)
        {
            float ink = shades.Where((_, x) => (int)((x + 0.5f) / expected) / 3 == stroke).Sum();
            ink.Should().BeApproximately(expected, 0.02f);
        }
    }

    [Fact]
    public void TheSameSizeIsLeftAlone()
    {
        uint[] pixels = [WHITE, 0, 0, WHITE];

        PaperdollButtonArt.Resize(pixels, 2, 2, 2, 2).Should().Equal(pixels);
    }
}
