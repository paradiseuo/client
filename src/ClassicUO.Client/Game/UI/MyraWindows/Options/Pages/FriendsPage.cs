using ClassicUO.Configuration;
using ClassicUO.Game.Managers;
using ClassicUO.Game.UI.Gumps;
using ClassicUO.Game.UI.MyraWindows.Widgets;
using ClassicUO.Game.UI.MyraWindows.Widgets.Assistant;

namespace ClassicUO.Game.UI.MyraWindows.Options.Pages;

/// <summary>Options: the friends list and the ignore list.</summary>
internal static class FriendsPage
{
    /// <summary>Returns every section of the page.</summary>
    internal static IOptionSource GetContent() =>
        OptionsUi.Page(
            Friends(),
            Ignored()
        );

    private static OptionFragment Friends()
    {
        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_friends_friends", "Friends") },
            Option.Custom(FriendsListTabContent.Build, new SearchMetadata(TazLang.Get("options_tab_friends", "Friends")))
        );
    }

    private static OptionFragment Ignored()
    {
        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_friends_ignored", "Ignored") },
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
