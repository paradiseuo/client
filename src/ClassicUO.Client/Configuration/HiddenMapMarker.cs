#nullable enable

namespace ClassicUO.Configuration;

/// <summary>One world map marker the player has hidden, saved with the character's profile.</summary>
public sealed class HiddenMapMarker
{
    /// <summary>Name of the marker file the marker came from, without its extension.</summary>
    public string Group { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public int X { get; set; }

    public int Y { get; set; }

    public int MapId { get; set; }

    /// <summary>
    /// Whether the name alone identified the marker when it was hidden, so it stays hidden after it moves. False for
    /// a name that several markers of the group share, which only its position tells apart.
    /// </summary>
    public bool MatchByName { get; set; }
}
