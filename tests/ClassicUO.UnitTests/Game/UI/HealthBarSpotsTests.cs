using ClassicUO.Game.UI.Gumps;
using FluentAssertions;
using Microsoft.Xna.Framework;
using Xunit;

namespace ClassicUO.UnitTests.Game.UI;

public class HealthBarSpotsTests
{
    [Fact]
    public void TheTargetsBar_StartsBesideThePlayers()
    {
        HealthBarSpots.Player.Should().Be(new Point(10, 35));
        HealthBarSpots.GetTarget(Point.Zero, 154).Should().Be(new Point(174, 35));
    }

    [Fact]
    public void ATargetsBarThatWasMoved_StaysThere() =>
        HealthBarSpots.GetTarget(new Point(300, 0), 154).Should().Be(new Point(300, 0));
}
