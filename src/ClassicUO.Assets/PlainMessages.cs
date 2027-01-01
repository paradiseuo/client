#nullable enable

using System.Collections.Generic;

namespace ClassicUO.Assets;

/// <summary>
/// Puts the game's own messages from the UO files in normal English, as the shard's are. Old English is for dialogue, so
/// lines that someone says aren't here.
/// </summary>
public static class PlainMessages
{
    private static readonly Dictionary<int, string> _messages = new()
    {
        [500641] = "Your concentration is disturbed, thus ruining your spell.",
        [501039] = "You cannot resurrect yourself.",
        [501302] = "What do you wish the sign to say?",
        [501802] = "Your spell does not appear to work...",
        [502359] = "You are too encumbered to move.",
        [502391] = "You cannot be resurrected there!",
        [1005561] = "You are a criminal and cannot escape so easily.",
        [1005564] = "You cannot flee during the heat of battle!",
        [1010395] = "The veil of death in this area is too strong and resists your efforts to restore life.",
        [1049665] = "<div align=center>Will you sanctify the resurrection of:</div>",
        [1062049] = "Do you wish to step into the moongate? Continue to enter the gate, Cancel to stay here"
    };

    /// <summary>Replaces the messages, leaving any the files lack.</summary>
    /// <param name="entries">The client's text, by number.</param>
    public static void Apply(Dictionary<int, string> entries)
    {
        foreach ((int number, string text) in _messages)
        {
            if (entries.ContainsKey(number))
                entries[number] = text;
        }
    }
}
