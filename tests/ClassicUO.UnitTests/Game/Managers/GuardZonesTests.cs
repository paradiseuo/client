using System.Linq;
using ClassicUO.Game.Managers;
using FluentAssertions;
using Microsoft.Xna.Framework;
using Xunit;

namespace ClassicUO.UnitTests.Game.Managers;

public class GuardZonesTests
{
    [Fact]
    public void Parse_OneBox_HasFourSides()
    {
        GuardZones zones = GuardZones.Parse(new[] { "# A town", "", "box 10 20 30 25" });

        zones.Edges.Should().BeEquivalentTo(new[]
        {
            new GuardZones.Edge(10, 20, 20, 0, new Point(10, 20)),
            new GuardZones.Edge(10, 25, 20, 0, new Point(10, 24)),
            new GuardZones.Edge(10, 20, 0, 5, new Point(10, 20)),
            new GuardZones.Edge(30, 20, 0, 5, new Point(29, 20))
        });
    }

    [Fact]
    public void Parse_TouchingBoxes_ShareOneOutline()
    {
        GuardZones zones = GuardZones.Parse(new[] { "box 0 0 10 10", "box 10 0 20 10" });

        zones.Edges.Should().HaveCount(4);
        zones.Edges.Should().Contain(new GuardZones.Edge(0, 0, 20, 0, new Point(0, 0)));
    }

    [Fact]
    public void Parse_OverlappingBoxes_LeaveOutTheLinesInside()
    {
        GuardZones zones = GuardZones.Parse(new[] { "box 0 0 10 10", "box 5 5 15 15" });

        zones.Edges.Should().HaveCount(8);
        zones.Edges.Sum(edge => edge.Width).Should().Be(30);
        zones.Edges.Sum(edge => edge.Height).Should().Be(30);
    }

    [Theory]
    [InlineData("box 0 0 10")]
    [InlineData("box 10 0 0 10")]
    [InlineData("box a 0 10 10")]
    [InlineData("circle 0 0 10 10")]
    public void Parse_MalformedLine_IsSkipped(string line) => GuardZones.Parse(new[] { line }).Edges.Should().BeEmpty();
}
