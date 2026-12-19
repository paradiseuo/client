#nullable enable

using System.Collections.Generic;
using ClassicUO.Configuration;
using ClassicUO.Game.Managers;
using ClassicUO.Game.UI.Gumps;
using FluentAssertions;
using Xunit;

namespace ClassicUO.UnitTests.Game.Managers;

/// <summary>Covers which markers stay hidden after the marker files change, and which one a restore picks.</summary>
public class HiddenMarkersTests
{
    private static WorldMapGump.WMapMarker Marker(string name, int x, int y, int mapId = 0) =>
        new() { Name = name, X = x, Y = y, MapId = mapId };

    private static WorldMapGump.WMapMarkerFile File(string name, params WorldMapGump.WMapMarker[] markers) =>
        new() { Name = name, Markers = [.. markers] };

    [Fact]
    public void AMovedMarkerWithItsOwnNameStaysHidden()
    {
        WorldMapGump.WMapMarker wren = Marker("Wren", 648, 1116);
        List<HiddenMapMarker> entries = [];
        HiddenMarkers.Hide(entries, File("Quests", wren, Marker("Abel", 280, 776)), wren);

        WorldMapGump.WMapMarkerFile updated = File("Quests", Marker("Wren", 577, 1123), Marker("Abel", 280, 776));
        HiddenMarkers.Apply(entries, updated);

        wren.Hidden.Should().BeTrue();
        updated.Markers[0].Hidden.Should().BeTrue();
        updated.Markers[1].Hidden.Should().BeFalse();
    }

    [Fact]
    public void ARenamedMarkerShowsAgain()
    {
        WorldMapGump.WMapMarker marker = Marker("Deep Forest", 897, 842);
        List<HiddenMapMarker> entries = [];
        HiddenMarkers.Hide(entries, File("Wilds", marker), marker);

        WorldMapGump.WMapMarkerFile updated = File("Wilds", Marker("Yew Woods East", 897, 842));
        HiddenMarkers.Apply(entries, updated);

        updated.Markers[0].Hidden.Should().BeFalse();
    }

    [Fact]
    public void HidingOneOfSeveralSameNamedMarkersLeavesTheOthers()
    {
        WorldMapGump.WMapMarkerFile shops = File("Shops", Marker("Guild Hall", 616, 980), Marker("Guild Hall", 4478, 1126));
        List<HiddenMapMarker> entries = [];
        HiddenMarkers.Hide(entries, shops, shops.Markers[0]);

        shops.Markers[0].Hidden.Should().BeTrue();
        shops.Markers[1].Hidden.Should().BeFalse();

        // The hidden one is renamed away, which leaves the other as the only one of that name.
        WorldMapGump.WMapMarkerFile updated = File("Shops", Marker("Woodcutters' Guild", 616, 980), Marker("Guild Hall", 4478, 1126));
        HiddenMarkers.Apply(entries, updated);

        updated.Markers.Should().NotContain(marker => marker.Hidden);
    }

    [Fact]
    public void TheSameNameInAnotherGroupOrOnAnotherMapIsLeftAlone()
    {
        WorldMapGump.WMapMarkerFile towns = File("Towns", Marker("Yew", 535, 992), Marker("Yew", 535, 992, 1));
        WorldMapGump.WMapMarkerFile other = File("userMarkers", Marker("Yew", 535, 992));
        List<HiddenMapMarker> entries = [];

        HiddenMarkers.Hide(entries, towns, towns.Markers[0]);
        HiddenMarkers.Apply(entries, other);

        towns.Markers[0].Hidden.Should().BeTrue();
        towns.Markers[1].Hidden.Should().BeFalse();
        other.Markers[0].Hidden.Should().BeFalse();
    }

    [Fact]
    public void RestoringTheNearestLeavesTheRestHidden()
    {
        WorldMapGump.WMapMarkerFile quests = File(
            "Quests",
            Marker("Near", 100, 100),
            Marker("Far", 500, 500),
            Marker("Shown", 91, 91),
            Marker("Other map", 90, 90, 1)
        );

        List<HiddenMapMarker> entries = [];
        HiddenMarkers.Hide(entries, quests, quests.Markers[0]);
        HiddenMarkers.Hide(entries, quests, quests.Markers[1]);
        HiddenMarkers.Hide(entries, quests, quests.Markers[3]);

        WorldMapGump.WMapMarker? nearest = HiddenMarkers.FindNearest([quests], 0, 90, 90, out WorldMapGump.WMapMarkerFile? file);

        nearest.Should().BeSameAs(quests.Markers[0]);
        file.Should().BeSameAs(quests);

        HiddenMarkers.Restore(entries, file!, nearest!);

        quests.Markers[0].Hidden.Should().BeFalse();
        quests.Markers[1].Hidden.Should().BeTrue();
        entries.Should().HaveCount(2);
    }

    [Fact]
    public void RestoringAllShowsEverything()
    {
        WorldMapGump.WMapMarkerFile quests = File("Quests", Marker("Wren", 577, 1123), Marker("Abel", 280, 776));
        List<HiddenMapMarker> entries = [];
        HiddenMarkers.Hide(entries, quests, quests.Markers[0]);
        HiddenMarkers.Hide(entries, quests, quests.Markers[1]);

        HiddenMarkers.RestoreAll(entries, [quests]);

        entries.Should().BeEmpty();
        quests.Markers.Should().NotContain(marker => marker.Hidden);
    }
}
