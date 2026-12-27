#nullable enable

using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace ClassicUO.Assets;

/// <summary>
/// Calls player guilds clans in the text of the UO files, so that a guild is always an NPC guild. Only the entries that
/// player guilds use are changed, since the NPC guilds' text says guild as well.
/// </summary>
public static class ClanWording
{
    /// <summary>Every entry about player guilds, from the server's guildstone, deed, menus, and messages.</summary>
    private static readonly int[] _entries =
    [
        501133, 501137, 501138, 501141, 501142, 501145, 501158, 501161, 501163, 501165,
        501166, 501183, 501197, 502131, 1005292, 1010405, 1011065, 1011085, 1011087, 1011092,
        1011093, 1011094, 1011095, 1011099, 1011107, 1011109, 1011112, 1011117, 1011119, 1011121,
        1011122, 1011128, 1011135, 1011136, 1011137, 1011140, 1011147, 1011148, 1011150, 1013023,
        1013026, 1013027, 1013057, 1013058, 1013059, 1013060, 1013061, 1013062, 1013063, 1013064,
        1013065, 1013066, 1013071, 1013072, 1013073, 1018001, 1018003, 1018013, 1018015, 1018018,
        1018019, 1018020, 1018021, 1018022, 1018024, 1018025, 1018028, 1041054, 1041055, 1041233,
        1041429, 1060802, 1062939, 1062940, 1062943, 1062946, 1062953, 1062954, 1062958, 1062965,
        1062969, 1062970, 1062971, 1062972, 1062973, 1062974, 1062975, 1062984, 1062995, 1063000,
        1063001, 1063005, 1063006, 1063007, 1063014, 1063018, 1063027, 1063036, 1063048, 1063049,
        1063050, 1063051, 1063052, 1063053, 1063084, 1063136, 1063144, 1063148, 1063152, 1063156,
        1063157, 1063158, 1063159, 1063238, 1063332, 1063411, 1063424, 1063425, 1063427, 1063433,
        1070698, 1070699, 1070746, 1070758, 1070760, 1070761, 1070763, 1070764, 1070765, 1070766,
        1070769, 1070774, 1070775, 1070777, 1070778, 1070884, 1070885
    ];

    /// <summary>Longer words first, so "guild" doesn't change part of them.</summary>
    private static readonly (string Old, string New)[] _words =
    [
        ("guildmaster", "clan leader"),
        ("guildmember", "clan member"),
        ("guildmate", "clanmate"),
        ("guild", "clan")
    ];

    /// <summary>Rewords the player guild entries, leaving any the files lack.</summary>
    /// <param name="entries">The client's text, by number.</param>
    public static void Apply(Dictionary<int, string> entries)
    {
        foreach (int number in _entries)
        {
            if (entries.TryGetValue(number, out string? text) && text != null)
                entries[number] = Reword(text);
        }
    }

    /// <summary>Replaces the guild words in a line, keeping their capitals.</summary>
    /// <param name="text">The line to reword.</param>
    public static string Reword(string text)
    {
        foreach ((string old, string replacement) in _words)
            text = Regex.Replace(text, old, match => MatchCase(match.Value, replacement), RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        return text;
    }

    private static string MatchCase(string original, string replacement)
    {
        if (original.Equals(original.ToUpperInvariant(), StringComparison.Ordinal))
            return replacement.ToUpperInvariant();

        return char.IsUpper(original[0]) ? char.ToUpperInvariant(replacement[0]) + replacement[1..] : replacement;
    }
}
