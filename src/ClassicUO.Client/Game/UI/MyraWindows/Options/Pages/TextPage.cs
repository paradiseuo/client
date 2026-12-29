using ClassicUO.Common;
using ClassicUO.Configuration;
using ClassicUO.Game.UI.Gumps;
using ClassicUO.Game.UI.MyraWindows.Options.Tabs;

namespace ClassicUO.Game.UI.MyraWindows.Options.Pages;

/// <summary>Options: fonts and text sizes.</summary>
internal static class TextPage
{
    /// <summary>Returns every section of the page.</summary>
    internal static IOptionSource GetContent() =>
        OptionsUi.Page(Fonts());

    private static OptionFragment Fonts()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.Vertical(
            FontsTab.CreateFontSelectorFragment(
                TazLang.Get("mog_chattab_fonttab_overheadfont"),
                new Accessor<string>(() => profile.OverheadChatFont),
                new Accessor<int>(() => profile.OverheadChatFontSize)
            ),
            FontsTab.CreateFontSelectorFragment(
                TazLang.Get("mog_chattab_fonttab_journalfont"),
                new Accessor<string>(() => profile.SelectedTTFJournalFont),
                new Accessor<int>(() => profile.SelectedJournalFontSize),
                ResizableJournal.UpdateJournalOptions
            ),
            FontsTab.CreateFontSelectorFragment(
                TazLang.Get("mog_chattab_fonttab_systemchatfont"),
                new Accessor<string>(() => profile.GameWindowSideChatFont),
                new Accessor<int>(() => profile.GameWindowSideChatFontSize)
            )
        );
    }
}
