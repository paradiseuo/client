using System;
using System.Collections.Generic;
using System.Linq;
using ClassicUO.Common;
using ClassicUO.Configuration;
using ClassicUO.Game.Data;
using ClassicUO.Game.UI.MyraWindows.Widgets;
using Myra.Graphics2D;
using Myra.Graphics2D.UI;
using Myra.Graphics2D.UI.WrapPanel;

namespace ClassicUO.Game.UI.MyraWindows.Options.Tabs;

/// <summary>Options tab source for speech text, chat-gradient, and overhead text display settings</summary>
internal static class SpeechTab
{

    /// <summary>A checkbox for each kind of message, to keep it off the screen.</summary>
    internal static OptionFragment CreateMessageTypeCheckboxes()
    {
        Profile profile = ProfileManager.CurrentProfile;

        // Guild and alliance chat are hidden, as in HiddenOptions.
        MessageType[] messageTypes = Enum.GetValues<MessageType>()
            .Where(type => type is not (MessageType.Guild or MessageType.Alliance))
            .ToArray();

        var options = new List<OptionContent>(messageTypes.Length);

        foreach (MessageType mType in messageTypes)
            options.Add(
                Option.Checkbox(
                    LocalizeMessageType(mType),
                    new Accessor<bool>(
                        () => MessageTypeFilter.IsEnabled(profile.DisabledOverheadMessageTypes, mType),
                        enabled => profile.DisabledOverheadMessageTypes =
                            MessageTypeFilter.SetEnabled(profile.DisabledOverheadMessageTypes, mType, enabled)
                    ),
                    mType.ToString()
                )
            );

        return new OptionFragment(
            () =>
            {
                var panel = new WrapPanel
                {
                    Orientation = Orientation.Vertical,
                    Aligned = true,
                    UniformSizing = true,
                    VerticalSpacing = MyraStyle.STANDARD_SPACING,
                    VerticalAlignment = VerticalAlignment.Top,
                    Margin = new Thickness(MyraStyle.STANDARD_SPACING, 10, MyraStyle.STANDARD_SPACING, 10),
                    MaxHeight = 300
                };

                panel.AddRange(options.Select(c => c.Render()).ToArray());

                return panel;
            },
            options
        );
    }

    private static string LocalizeMessageType(MessageType mType)
    {
        string mTypeString = Enum.GetName(mType);
        string tazLangLoc = TazLang.Get(mTypeString);

        if (!string.IsNullOrWhiteSpace(tazLangLoc))
            return tazLangLoc;

        return mTypeString switch
        {
            "Regular" => TazLang.Get("mog_chattab_speech_messagetyperegular"),
            "System" => TazLang.Get("mog_chattab_speech_messagetypesystem"),
            "Emote" => TazLang.Get("mog_chattab_speech_messagetypeemote"),
            "Limit3Spell" => TazLang.Get("mog_chattab_speech_messagetypelimit3spell"),
            "Label" => TazLang.Get("mog_chattab_speech_messagetypelabel"),
            "Focus" => TazLang.Get("mog_chattab_speech_messagetypefocus"),
            "Whisper" => TazLang.Get("mog_chattab_speech_messagetypewhisper"),
            "Yell" => TazLang.Get("mog_chattab_speech_messagetypeyell"),
            "Spell" => TazLang.Get("mog_chattab_speech_messagetypespell"),
            "Guild" => TazLang.Get("mog_chattab_speech_messagetypeguild"),
            "Alliance" => TazLang.Get("mog_chattab_speech_messagetypealliance"),
            "Command" => TazLang.Get("mog_chattab_speech_messagetypecommand"),
            "Encoded" => TazLang.Get("mog_chattab_speech_messagetypeencoded"),
            "ChatSystem" => TazLang.Get("mog_chattab_speech_messagetypechatsystem"),
            "Damage" => TazLang.Get("mog_chattab_speech_messagetypedamage"),
            "Discord" => TazLang.Get("mog_chattab_speech_messagetypediscord"),
            "Party" => TazLang.Get("mog_chattab_speech_messagetypeparty"),
            _ => mType.ToString()
        };
    }
}
