using ClassicUO.Configuration;
using FluentAssertions;
using Microsoft.Xna.Framework;
using Xunit;

namespace ClassicUO.UnitTests.Configuration;

public class HealthBarPositionTests
{
    [Fact]
    public void TheTargetsBar_StartsClearOfTheCorner() =>
        new Profile().LastTargetHealthBarPos.Should().Be(Profile.DefaultHealthBarPos);

    [Fact]
    public void ABarSavedInTheCorner_MovesToTheDefaultSpot() =>
        new Profile { LastTargetHealthBarPos = Point.Zero }.LastTargetHealthBarPos.Should().Be(Profile.DefaultHealthBarPos);

    [Fact]
    public void ABarThePlayerMoved_StaysThere() =>
        new Profile { LastTargetHealthBarPos = new Point(300, 0) }.LastTargetHealthBarPos.Should().Be(new Point(300, 0));
}
