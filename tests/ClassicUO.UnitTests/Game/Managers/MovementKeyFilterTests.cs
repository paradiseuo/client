#nullable enable

using ClassicUO.Game.Data;
using ClassicUO.Game.Managers;
using FluentAssertions;
using Xunit;

namespace ClassicUO.UnitTests.Game.Managers;

/// <summary>Covers when a movement key acts at once and when it waits for a second key.</summary>
public class MovementKeyFilterTests
{
    private const uint AFTER_GRACE = MovementKeyFilter.GRACE_PERIOD;

    [Fact]
    public void TwoKeysPressedALittleApartNeverTurnTheFirstWay()
    {
        var filter = new MovementKeyFilter();

        filter.Update(Direction.Up, true, 1000).Should().Be(Direction.NONE);
        filter.Update(Direction.Up, true, 1020).Should().Be(Direction.NONE);
        filter.Update(Direction.North, false, 1030).Should().Be(Direction.North);
    }

    [Fact]
    public void AHeldKeyMovesAfterTheWait()
    {
        var filter = new MovementKeyFilter();

        filter.Update(Direction.Up, true, 1000).Should().Be(Direction.NONE);
        filter.Update(Direction.Up, true, 1000 + AFTER_GRACE).Should().Be(Direction.Up);
        filter.Update(Direction.Up, true, 1001 + AFTER_GRACE).Should().Be(Direction.Up);
    }

    [Fact]
    public void AQuickTapStillCounts()
    {
        var filter = new MovementKeyFilter();

        filter.Update(Direction.Up, true, 1000).Should().Be(Direction.NONE);
        filter.Update(Direction.NONE, false, 1010).Should().Be(Direction.Up);
        filter.Update(Direction.NONE, false, 1020).Should().Be(Direction.NONE);
    }

    [Fact]
    public void LettingGoALittleApartKeepsFacingDiagonally()
    {
        var filter = new MovementKeyFilter();

        filter.Update(Direction.North, false, 1000).Should().Be(Direction.North);
        filter.Update(Direction.Up, true, 1100).Should().Be(Direction.North);
        filter.Update(Direction.NONE, false, 1120).Should().Be(Direction.NONE);
    }

    [Fact]
    public void KeepingOneOfTwoKeysTurnsAfterTheWait()
    {
        var filter = new MovementKeyFilter();

        filter.Update(Direction.North, false, 1000).Should().Be(Direction.North);
        filter.Update(Direction.Up, true, 1100).Should().Be(Direction.North);
        filter.Update(Direction.Up, true, 1100 + AFTER_GRACE).Should().Be(Direction.Up);
    }

    [Fact]
    public void ChangingFromOneKeyToAnotherIsInstant()
    {
        var filter = new MovementKeyFilter();

        filter.Update(Direction.Up, true, 1000);
        filter.Update(Direction.Up, true, 1000 + AFTER_GRACE).Should().Be(Direction.Up);
        filter.Update(Direction.Down, true, 1200).Should().Be(Direction.Down);
    }
}
