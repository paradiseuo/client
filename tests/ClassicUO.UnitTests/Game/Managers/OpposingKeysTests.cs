#nullable enable

using ClassicUO.Game.Managers;
using FluentAssertions;
using Xunit;

namespace ClassicUO.UnitTests.Game.Managers;

/// <summary>Covers which of two opposite movement keys counts while both are held.</summary>
public class OpposingKeysTests
{
    private readonly OpposingKeys _keys = new();

    [Fact]
    public void TheSecondWinsWhenPressedLast()
    {
        Check(true, false, true, false);
        Check(true, true, false, true);
        Check(true, true, false, true);
        Check(true, false, true, false);
    }

    [Fact]
    public void TheFirstWinsWhenPressedLast()
    {
        Check(false, true, false, true);
        Check(true, true, true, false);
        Check(true, true, true, false);
        Check(false, true, false, true);
    }

    [Fact]
    public void PressingTheOtherAgainTakesOver()
    {
        Check(true, false, true, false);
        Check(true, true, false, true);
        Check(false, true, false, true);
        Check(true, true, true, false);
    }

    [Fact]
    public void BothAtOnceStillPicksOne()
    {
        bool first = true;
        bool second = true;

        _keys.Resolve(ref first, ref second);

        (first ^ second).Should().BeTrue();
    }

    [Fact]
    public void NeitherHeldStaysThatWay() => Check(false, false, false, false);

    private void Check(bool first, bool second, bool expectedFirst, bool expectedSecond)
    {
        _keys.Resolve(ref first, ref second);

        first.Should().Be(expectedFirst);
        second.Should().Be(expectedSecond);
    }
}
