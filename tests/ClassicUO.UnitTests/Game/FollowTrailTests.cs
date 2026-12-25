#nullable enable

using ClassicUO.Game;
using FluentAssertions;
using Xunit;

namespace ClassicUO.UnitTests.Game;

/// <summary>Covers where auto follow walks to as the followed mobile moves.</summary>
public class FollowTrailTests
{
    private const uint TARGET = 1;
    private const int DISTANCE = 2;

    private static FollowTile Tile(int x, int y, int z = 0) => new(x, y, z);

    private static FollowTrail Trail(params FollowTile[] tiles)
    {
        var trail = new FollowTrail();

        foreach (FollowTile tile in tiles)
        {
            trail.Record(TARGET, tile, walked: true);
        }

        return trail;
    }

    [Fact]
    public void AFollowerBesideTheTargetFallsInBehind()
    {
        FollowTrail trail = Trail(Tile(10, 10), Tile(9, 10), Tile(8, 10));

        trail.TryGetNext(Tile(8, 8), DISTANCE, out FollowTile next).Should().BeTrue();
        next.Should().Be(Tile(10, 10));
    }

    [Fact]
    public void AFollowerRoundsACornerWhereTheTargetDid()
    {
        var trail = new FollowTrail();
        FollowTile follower = Tile(10, 6);
        FollowTile[] walk =
            [Tile(10, 8), Tile(10, 9), Tile(10, 10), Tile(9, 10), Tile(8, 10), Tile(7, 10), Tile(6, 10)];

        foreach (FollowTile tile in walk)
        {
            trail.Record(TARGET, tile, walked: true);

            if (trail.TryGetNext(follower, DISTANCE, out FollowTile next))
            {
                follower = next;
            }
        }

        follower.Should().Be(Tile(8, 10));
    }

    [Fact]
    public void AStandingTargetMovesNobody() =>
        Trail(Tile(10, 10)).TryGetNext(Tile(8, 8), DISTANCE, out _).Should().BeFalse();

    [Fact]
    public void EachStepIsOfferedOnce()
    {
        FollowTrail trail = Trail(Tile(10, 10), Tile(9, 10), Tile(8, 10));

        trail.TryGetNext(Tile(8, 8), DISTANCE, out _).Should().BeTrue();
        trail.Record(TARGET, Tile(8, 10), walked: true);
        trail.TryGetNext(Tile(8, 8), DISTANCE, out _).Should().BeFalse();
    }

    [Fact]
    public void AFollowerDoesNotBackUpWhenTheTargetTurnsAround()
    {
        FollowTrail trail = Trail(Tile(10, 10), Tile(9, 10), Tile(8, 10), Tile(7, 10), Tile(8, 10));

        trail.TryGetNext(Tile(9, 10), DISTANCE, out _).Should().BeFalse();
    }

    [Fact]
    public void ATeleportStartsANewTrail()
    {
        FollowTrail trail = Trail(Tile(10, 10), Tile(9, 10), Tile(8, 10), Tile(20, 10));

        trail.TryGetNext(Tile(10, 10), DISTANCE, out _).Should().BeFalse();
    }

    [Fact]
    public void BeingCarriedLeavesNoTrail()
    {
        var trail = new FollowTrail();

        for (int x = 10; x > 5; x--)
        {
            trail.Record(TARGET, Tile(x, 10), walked: false);
        }

        trail.TryGetNext(Tile(8, 8), DISTANCE, out _).Should().BeFalse();
    }

    [Fact]
    public void ANewTargetStartsANewTrail()
    {
        FollowTrail trail = Trail(Tile(10, 10), Tile(9, 10), Tile(8, 10));

        trail.Record(TARGET + 1, Tile(7, 10), walked: true);

        trail.TryGetNext(Tile(8, 8), DISTANCE, out _).Should().BeFalse();
    }

    [Fact]
    public void FloorsAreKeptApart()
    {
        FollowTrail trail = Trail(Tile(10, 10), Tile(9, 10), Tile(8, 10));

        trail.TryGetNext(Tile(10, 10, 20), DISTANCE, out FollowTile next).Should().BeTrue();
        next.Should().Be(Tile(10, 10));
    }
}
