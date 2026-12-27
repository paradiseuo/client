#nullable enable

using ClassicUO.Game.Data;
using ClassicUO.Game.Managers;
using FluentAssertions;
using Xunit;

namespace ClassicUO.UnitTests.Game.Managers;

/// <summary>Covers when a movement key turns, when it steps, and when it waits for a second key.</summary>
public class MovementKeyFilterTests
{
    private const uint START = 1000;

    private readonly MovementKeyFilter _filter = new();

    [Fact]
    public void ALoneKeyTurnsAtOnceButStepsAfterAWait()
    {
        Check(Direction.Up, true, Direction.Down, START, Direction.Up, canStep: false);
        Check(Direction.Up, true, Direction.Up, START + MovementKeyFilter.STEP_WAIT_AFTER_TURN - 1, Direction.Up, canStep: false);
        Check(Direction.Up, true, Direction.Up, START + MovementKeyFilter.STEP_WAIT_AFTER_TURN, Direction.Up, canStep: true);
        Check(Direction.Up, true, Direction.Up, START + 5000, Direction.Up, canStep: true);
    }

    [Fact]
    public void ALoneKeyAlreadyFacedStepsSooner()
    {
        Check(Direction.Up, true, Direction.Up, START, Direction.Up, canStep: false);
        Check(Direction.Up, true, Direction.Up, START + MovementKeyFilter.STEP_WAIT, Direction.Up, canStep: true);
    }

    [Fact]
    public void ASecondKeyStepsAtOnce()
    {
        Check(Direction.Up, true, Direction.Down, START, Direction.Up, canStep: false);
        Check(Direction.North, false, Direction.Up, START + 60, Direction.North, canStep: true);
        Check(Direction.North, false, Direction.North, START + 70, Direction.North, canStep: true);
    }

    [Fact]
    public void TwoKeysTogetherStepAtOnce() => Check(Direction.North, false, Direction.Down, START, Direction.North, canStep: true);

    [Fact]
    public void ATapThatTurnsDoesNotStep()
    {
        Check(Direction.Up, true, Direction.Down, START, Direction.Up, canStep: false);
        Check(Direction.NONE, false, Direction.Up, START + 40, Direction.NONE, canStep: false);
    }

    [Fact]
    public void ATapAlreadyFacedStepsOnce()
    {
        Check(Direction.Up, true, Direction.Up, START, Direction.Up, canStep: false);
        Check(Direction.NONE, false, Direction.Up, START + 10, Direction.Up, canStep: true);
        Check(Direction.NONE, false, Direction.Up, START + 20, Direction.NONE, canStep: false);
    }

    [Fact]
    public void LettingGoALittleApartKeepsFacingDiagonally()
    {
        Check(Direction.North, false, Direction.North, START, Direction.North, canStep: true);
        Check(Direction.Up, true, Direction.North, START + 100, Direction.North, canStep: true);
        Check(Direction.NONE, false, Direction.North, START + 120, Direction.NONE, canStep: false);
    }

    [Fact]
    public void KeepingOneOfTwoKeysTurnsAfterTheWait()
    {
        Check(Direction.North, false, Direction.North, START, Direction.North, canStep: true);
        Check(Direction.Up, true, Direction.North, START + 100, Direction.North, canStep: true);
        Check(Direction.Up, true, Direction.North, START + 100 + MovementKeyFilter.RELEASE_PERIOD, Direction.Up, canStep: true);
    }

    [Fact]
    public void ChangingFromOneKeyToAnotherIsInstant()
    {
        Check(Direction.Up, true, Direction.Up, START, Direction.Up, canStep: false);
        Check(Direction.Down, true, Direction.Up, START + 200, Direction.Down, canStep: true);
    }

    private void Check(Direction held, bool usesOneKey, Direction facing, uint now, Direction expected, bool canStep)
    {
        _filter.Update(held, usesOneKey, facing, now).Should().Be(expected);
        _filter.CanStep.Should().Be(canStep);
    }
}
