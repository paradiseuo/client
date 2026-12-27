#nullable enable

using ClassicUO.Game.Managers;
using FluentAssertions;
using Microsoft.Xna.Framework;
using Xunit;

namespace ClassicUO.UnitTests.Game.Managers;

/// <summary>Covers how the world map's pages are read, and how spots move between the world and a page.</summary>
public class WorldMapPagesTests
{
    private static readonly string[] _file =
    [
        "# A comment",
        "page Britannia",
        "wrap",
        "at 0 0",
        "box 0 0 5120 4096",
        "",
        "page Two Floors",
        "allmarkers",
        "at 16 20",
        "box 5300 100 5400 200",
        "box 5400 150 5410 200",
        "at 200 10",
        "box 6000 500 6050 540",
        "page Closed Place",
        "unlisted",
        "at 0 0",
        "box 5380 1284 5629 1510"
    ];

    private static WorldMapPages Pages => WorldMapPages.Parse(_file);

    [Fact]
    public void PagesKeepTheirNamesAndOptions()
    {
        WorldMapPages pages = Pages;

        pages.Pages.Should().HaveCount(3);
        pages.Pages[0].Name.Should().Be("Britannia");
        pages.Pages[0].Wraps.Should().BeTrue();
        pages.Pages[1].Name.Should().Be("Two Floors");
        pages.Pages[1].ShowsAllMarkers.Should().BeTrue();
        pages.Pages[1].Listed.Should().BeTrue();
        pages.Pages[2].Listed.Should().BeFalse();
    }

    [Theory]
    [InlineData(5300, 100, 16, 20)]
    [InlineData(5405, 160, 121, 80)]
    [InlineData(6049, 539, 249, 49)]
    public void ASpotGoesToThePageAndBack(int worldX, int worldY, int pageX, int pageY)
    {
        WorldMapPage page = Pages.Pages[1];

        page.TryToPage(worldX, worldY, out Point spot).Should().BeTrue();
        spot.Should().Be(new Point(pageX, pageY));
        page.TryToWorld(spot.X, spot.Y, out Point world).Should().BeTrue();
        world.Should().Be(new Point(worldX, worldY));
    }

    [Fact]
    public void TheSpaceBetweenPiecesIsNowhere()
    {
        WorldMapPage page = Pages.Pages[1];

        page.TryToWorld(0, 0, out _).Should().BeFalse();
        page.TryToPage(5405, 120, out _).Should().BeFalse();
    }

    [Fact]
    public void FindPicksThePageASpotIsOn()
    {
        WorldMapPages pages = Pages;

        pages.Find(0, 6010, 510)!.Name.Should().Be("Two Floors");
        pages.Find(0, 5119, 4095)!.Name.Should().Be("Britannia");
        pages.Find(0, 5120, 0).Should().BeNull();
        pages.Find(1, 6010, 510).Should().BeNull();
    }

    [Fact]
    public void AWrappingPageGoesToTheNearestCopy()
    {
        WorldMapPage page = Pages.Pages[0];

        page.OffsetFrom(new Point(10, 10), new Point(5110, 4090)).Should().Be(new Point(-20, -16));
        page.TryToWorld(-1, 4096, out Point world).Should().BeTrue();
        world.Should().Be(new Point(5119, 0));
        page.KeepOnPage(new Point(-1, 5000)).Should().Be(new Point(5119, 904));
    }

    [Fact]
    public void OtherPagesStopAtTheirEdges()
    {
        WorldMapPage page = Pages.Pages[1];

        page.OffsetFrom(new Point(0, 0), new Point(249, 49)).Should().Be(new Point(249, 49));
        page.KeepOnPage(new Point(-5, 9999)).Should().Be(new Point(0, page.Height));
    }

    [Fact]
    public void MalformedLinesAreSkipped()
    {
        WorldMapPages pages = WorldMapPages.Parse(["box 1 2 3 4", "page A", "box 1 2 3 4", "at 0", "at 5 5", "box 9 9 1 1", "box 1 1 3 3", "nonsense"]);

        pages.Pages.Should().HaveCount(1);
        pages.Pages[0].Boxes.Should().ContainSingle();
    }
}
