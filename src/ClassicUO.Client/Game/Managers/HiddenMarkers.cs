#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using ClassicUO.Configuration;
using static ClassicUO.Game.UI.Gumps.WorldMapGump;

namespace ClassicUO.Game.Managers;

/// <summary>
/// Hides and restores single world map markers. The saved entries are the record, and
/// <see cref="WMapMarker.Hidden"/> is the flag drawing reads, so nothing is matched per frame.
/// </summary>
internal static class HiddenMarkers
{
    #region Public methods

    /// <summary>Flags the markers of a newly loaded file that the player has hidden.</summary>
    /// <param name="entries">The player's hidden markers.</param>
    /// <param name="file">The marker file to flag.</param>
    public static void Apply(List<HiddenMapMarker> entries, WMapMarkerFile file)
    {
        List<HiddenMapMarker> groupEntries = entries.FindAll(entry => IsGroup(entry, file));

        foreach (WMapMarker marker in file.Markers)
            marker.Hidden = groupEntries.Exists(entry => Matches(entry, file, marker));
    }

    /// <summary>Hides one marker and records it.</summary>
    /// <param name="entries">The player's hidden markers, added to.</param>
    /// <param name="file">The file the marker belongs to.</param>
    /// <param name="marker">The marker to hide.</param>
    public static void Hide(List<HiddenMapMarker> entries, WMapMarkerFile file, WMapMarker marker)
    {
        entries.Add(new HiddenMapMarker
        {
            Group = file.Name,
            Name = marker.Name ?? string.Empty,
            X = marker.X,
            Y = marker.Y,
            MapId = marker.MapId,
            MatchByName = IsNameUnique(file, marker)
        });

        Apply(entries, file);
    }

    /// <summary>Shows one hidden marker again and drops its record.</summary>
    /// <param name="entries">The player's hidden markers, removed from.</param>
    /// <param name="file">The file the marker belongs to.</param>
    /// <param name="marker">The marker to show.</param>
    public static void Restore(List<HiddenMapMarker> entries, WMapMarkerFile file, WMapMarker marker)
    {
        entries.RemoveAll(entry => IsGroup(entry, file) && Matches(entry, file, marker));
        Apply(entries, file);
    }

    /// <summary>Shows every hidden marker again.</summary>
    /// <param name="entries">The player's hidden markers, emptied.</param>
    /// <param name="files">Every loaded marker file.</param>
    public static void RestoreAll(List<HiddenMapMarker> entries, IEnumerable<WMapMarkerFile> files)
    {
        entries.Clear();

        foreach (WMapMarkerFile file in files)
            Apply(entries, file);
    }

    /// <summary>Finds the hidden marker closest to a spot on a map.</summary>
    /// <param name="files">Every loaded marker file.</param>
    /// <param name="mapId">The map to look on.</param>
    /// <param name="x">World X of the spot.</param>
    /// <param name="y">World Y of the spot.</param>
    /// <param name="nearestFile">The file the marker belongs to.</param>
    /// <returns>The marker, or <c>null</c> when nothing is hidden on that map.</returns>
    public static WMapMarker? FindNearest(
        IEnumerable<WMapMarkerFile> files,
        int mapId,
        int x,
        int y,
        out WMapMarkerFile? nearestFile
    )
    {
        WMapMarker? nearest = null;
        nearestFile = null;
        long nearestDistance = long.MaxValue;

        foreach (WMapMarkerFile file in files)
        {
            foreach (WMapMarker marker in file.Markers)
            {
                if (!marker.Hidden || marker.MapId != mapId)
                    continue;

                long offsetX = marker.X - x;
                long offsetY = marker.Y - y;
                long distance = offsetX * offsetX + offsetY * offsetY;

                if (distance >= nearestDistance)
                    continue;

                nearest = marker;
                nearestFile = file;
                nearestDistance = distance;
            }
        }

        return nearest;
    }

    #endregion

    #region Private methods

    private static bool IsGroup(HiddenMapMarker entry, WMapMarkerFile file) =>
        string.Equals(entry.Group, file.Name, StringComparison.OrdinalIgnoreCase);

    private static bool Matches(HiddenMapMarker entry, WMapMarkerFile file, WMapMarker marker)
    {
        if (entry.MapId != marker.MapId || !string.Equals(entry.Name, marker.Name ?? string.Empty, StringComparison.Ordinal))
            return false;

        return (entry.X == marker.X && entry.Y == marker.Y) || (entry.MatchByName && IsNameUnique(file, marker));
    }

    /// <summary>
    /// Whether no other marker of the file on the same map has this name. Counted per map because a shared-facet line
    /// in a marker file loads as one marker on each of Felucca and Trammel.
    /// </summary>
    private static bool IsNameUnique(WMapMarkerFile file, WMapMarker marker) =>
        !string.IsNullOrEmpty(marker.Name)
        && file.Markers.Count(other => other.MapId == marker.MapId
                                       && string.Equals(other.Name, marker.Name, StringComparison.Ordinal)) == 1;

    #endregion
}
