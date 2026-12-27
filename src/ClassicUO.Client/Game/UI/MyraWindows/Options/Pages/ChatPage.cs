using ClassicUO.Common;
using ClassicUO.Configuration;
using ClassicUO.Game.Managers.EnhancedMap;
using ClassicUO.Game.Managers;
using ClassicUO.Game.Scenes;
using ClassicUO.Game.UI.Gumps;
using ClassicUO.Game.UI.MyraWindows.Options.Tabs;
using ClassicUO.Game.UI.MyraWindows.Widgets.Search;
using ClassicUO.Game.UI.MyraWindows.Widgets;
using ClassicUO.Utility;

namespace ClassicUO.Game.UI.MyraWindows.Options.Pages;

/// <summary>Options page for speech, its colors, and text over heads.</summary>
internal static class ChatPage
{
    /// <summary>Returns every section of the page.</summary>
    internal static IOptionSource GetContent() =>
        OptionsUi.Page(
            Speech(),
            OtherChat()
        );

    private static OptionFragment Speech() =>
        OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_chat_speech", "Speech") },
            SpeechTab.GetContent()
        );

    private static OptionFragment OtherChat()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_chat_otherchat", "Other") },
            Option.Checkbox(
                TazLang.Get("mog_general_textfade"),
                new Accessor<bool>(() => profile.TextFading),
                search: new SearchMetadata(TazLang.Get("mog_general_textfade"), Keywords: [TazLang.Get("mog_kw_fade"), TazLang.Get("mog_kw_text")])
            ),
            Option.Button(
                TazLang.Get("mog_misctab_manageignorelistbuttonlabel"),
                () =>
                {
                    UIManager.GetGump<IgnoreManagerGump>()?.Dispose();
                    UIManager.Add(new IgnoreManagerGump(World.Instance));
                },
                new SearchMetadata(TazLang.Get("mog_misctab_manageignorelistbuttonlabel"), Keywords: [TazLang.Get("mog_kw_ignore"), TazLang.Get("mog_kw_entity")])
            )
        );
    }
}
