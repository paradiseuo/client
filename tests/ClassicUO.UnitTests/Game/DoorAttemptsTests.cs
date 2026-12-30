#nullable enable

using ClassicUO.Game.Managers;
using FluentAssertions;
using Xunit;

namespace ClassicUO.UnitTests.Game;

/// <summary>Covers how often a door the player walks into is used.</summary>
public class DoorAttemptsTests
{
    private const uint DOOR = 0x40000001;
    private const uint OTHER = 0x40000002;
    private const ushort CLOSED = 0x06A5;
    private const ushort OPEN = 0x06A6;
    private const uint START = 10_000;
    private const uint LATE = START + DoorAttempts.ANSWER_TIME_MS;

    [Fact]
    public void AClosedDoorOpensWithoutAStop()
    {
        var attempts = new DoorAttempts();

        attempts.Push(DOOR, CLOSED, false, START).Should().Be((true, true));
        attempts.Push(DOOR, CLOSED, false, START + 1).Should().Be((false, false));
    }

    [Fact]
    public void AnOpenDoorIsUsedOnceAndWaitedFor()
    {
        var attempts = new DoorAttempts();

        attempts.Push(DOOR, OPEN, true, START).Should().Be((true, false));
        attempts.IsWaiting(START + 1).Should().BeTrue();
        attempts.Push(DOOR, OPEN, true, LATE - 1).Should().Be((false, false));
    }

    [Fact]
    public void ALockedDoorIsTriedAgainButNeverWalkedInto()
    {
        var attempts = new DoorAttempts();
        attempts.Push(DOOR, CLOSED, false, START);

        attempts.Push(DOOR, CLOSED, false, LATE).Should().Be((true, false));
        attempts.IsWaiting(LATE + 1).Should().BeFalse();
    }

    [Fact]
    public void AnotherDoorOrALaterPushStartsOver()
    {
        var attempts = new DoorAttempts();
        attempts.Push(DOOR, CLOSED, false, START);

        attempts.Push(OTHER, CLOSED, false, START + 1).Should().Be((true, true));
        attempts.Push(OTHER, CLOSED, false, START + 60_000).Should().Be((true, true));

        attempts.Clear();
        attempts.Push(OTHER, CLOSED, false, START + 60_001).Should().Be((true, true));
    }
}
