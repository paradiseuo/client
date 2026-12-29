using ClassicUO.Common;
using ClassicUO.Configuration;
using ClassicUO.Game.UI.MyraWindows.Options.Tabs;
using ClassicUO.Game.UI.MyraWindows.Widgets;

namespace ClassicUO.Game.UI.MyraWindows.Options.Pages;

/// <summary>Options: speech, its colors, and what shows overhead.</summary>
internal static class SpeechPage
{
    /// <summary>Returns every section of the page.</summary>
    internal static IOptionSource GetContent() =>
        OptionsUi.Page(
            Speech(),
            Colors(),
            Overhead()
        );

    private static OptionFragment Speech()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_speech_speech", "Speech") },
            Option.Slider(
                TazLang.Get("mog_chattab_speech_speechdelay"),
                0,
                1000,
                new Accessor<int>(() => profile.SpeechDelay),
                search: new SearchMetadata(TazLang.Get("mog_chattab_speech_speechdelay"))
            ),
            Option.Checkbox(
                TazLang.Get("mog_chattab_speech_disablesystemchat"),
                new Accessor<bool>(() => profile.DisableSystemChat),
                search: new SearchMetadata(TazLang.Get("mog_chattab_speech_disablesystemchat"))
            )
        );
    }

    private static OptionFragment Colors()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_speech_colors", "Colors") },
            Option.HuePicker(TazLang.Get("mog_chattab_speech_speechcolor"), new Accessor<ushort>(() => profile.SpeechHue, h => profile.SpeechHue = h),
            new SearchMetadata(TazLang.Get("mog_chattab_speech_speechcolor"))),
            Option.HuePicker(
                TazLang.Get("mog_chattab_speech_yellcolor"),
                new Accessor<ushort>(() => profile.YellHue, h => profile.YellHue = h),
                new SearchMetadata(TazLang.Get("mog_chattab_speech_yellcolor"))
            ),
            Option.HuePicker(TazLang.Get("mog_chattab_speech_partycolor"), new Accessor<ushort>(() => profile.PartyMessageHue), new SearchMetadata(TazLang.Get("mog_chattab_speech_partycolor"))),
            Option.HuePicker(TazLang.Get("mog_chattab_speech_emotecolor"), new Accessor<ushort>(() => profile.EmoteHue), new SearchMetadata(TazLang.Get("mog_chattab_speech_emotecolor"))),
            Option.HuePicker(TazLang.Get("mog_chattab_speech_whispercolor"), new Accessor<ushort>(() => profile.WhisperHue), new SearchMetadata(TazLang.Get("mog_chattab_speech_whispercolor")))
        );
    }

    private static OptionFragment Overhead()
    {
        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_speech_overhead", "Hide Overhead") },
            SpeechTab.CreateMessageTypeCheckboxes()
        );
    }
}
