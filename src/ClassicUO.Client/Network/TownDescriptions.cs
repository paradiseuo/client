#nullable enable

using ClassicUO.Configuration;

namespace ClassicUO.Network;

/// <summary>
/// The shard's own words about each starting town, shown at character creation. The UO files describe shops and history
/// that the shard doesn't have. The wiki's town pages are what these follow.
/// </summary>
internal static class TownDescriptions
{
    /// <summary>Finds a town's description.</summary>
    /// <param name="town">The town's name, as the server sends it.</param>
    /// <param name="stockDescription">What the UO files say, for a town that has no description here.</param>
    /// <returns>The description, as HTML.</returns>
    public static string Get(string town, string? stockDescription) => TazLang.Get(GetKey(town), stockDescription ?? " ");

    /// <summary>The language file's key for a town, such as <c>town_skara_brae</c>.</summary>
    /// <param name="town">The town's name, which the packet pads with zeros.</param>
    /// <returns>The key.</returns>
    internal static string GetKey(string town) => "town_" + town.Trim('\0', ' ').Replace(' ', '_').ToLowerInvariant();
}
