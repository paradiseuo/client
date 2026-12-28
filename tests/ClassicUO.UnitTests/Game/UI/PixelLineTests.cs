using System;
using ClassicUO.Game.UI;
using FluentAssertions;
using Microsoft.Xna.Framework;
using Xunit;

namespace ClassicUO.UnitTests.Game.UI;

public class PixelLineTests
{
    private static readonly Vector2 _diagonal = new(MathF.Cos(MathF.PI / 4), MathF.Sin(MathF.PI / 4));

    [Theory]
    [InlineData(0f)]
    [InlineData(0.3f)]
    [InlineData(0.5f)]
    [InlineData(0.99f)]
    public void Diagonal_TakesOnePixelPerRow_WhereverItStarts(float fraction)
    {
        var line = new PixelLine(new Vector2(10 + fraction, 20 + fraction), _diagonal, 100);

        line.IsDiagonal.Should().BeTrue();
        line.Length.Should().Be(71);

        for (int i = 0; i < line.Length; i++)
            line.PixelAt(i).Should().Be(new Point(10 + i, 20 + i));
    }

    [Theory]
    [InlineData(1, 0, 6, 1)]
    [InlineData(0, 1, 1, 6)]
    public void Straight_IsOnePixelThick(int stepX, int stepY, int width, int height)
    {
        var line = new PixelLine(new Vector2(4.5f, 7.5f), new Vector2(stepX, stepY), 30);

        line.IsDiagonal.Should().BeFalse();
        line.StretchOf(2, 8).Should().Be(new Rectangle(4 + 2 * stepX, 7 + 2 * stepY, width, height));
    }

    [Fact]
    public void VisiblePart_HoldsEveryPixelInsideAndNoOther()
    {
        var view = new Rectangle(0, 0, 50, 40);
        var line = new PixelLine(new Vector2(60, -20), new Vector2(-_diagonal.X, _diagonal.Y), 200);

        line.TryFindVisiblePart(view, out int from, out int to).Should().BeTrue();

        for (int i = 0; i < line.Length; i++)
            view.Contains(line.PixelAt(i)).Should().Be(i >= from && i < to);
    }

    [Fact]
    public void VisiblePart_IsFalseWhenTheLineMisses()
    {
        var line = new PixelLine(new Vector2(0, 100), Vector2.UnitX, 500);

        line.TryFindVisiblePart(new Rectangle(0, 0, 50, 40), out _, out _).Should().BeFalse();
    }
}
