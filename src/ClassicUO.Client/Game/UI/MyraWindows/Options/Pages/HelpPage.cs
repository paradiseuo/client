using ClassicUO.Configuration;
using ClassicUO.Game.Managers;
using ClassicUO.Game.UI.MyraWindows.Widgets;
using ClassicUO.Utility.Platforms;

namespace ClassicUO.Game.UI.MyraWindows.Options.Pages;

/// <summary>Options: the wiki, help from staff, and looking things up.</summary>
internal static class HelpPage
{
    private const string WIKI_URL = "https://paradiseuo.com/";

    /// <summary>Returns every section of the page.</summary>
    internal static IOptionSource GetContent() =>
        OptionsUi.Page(Help());

    private static OptionFragment Help()
    {
        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_help_help", "Help") },
            Option.Button(TazLang.Get("topbargump_wiki", "Wiki"), () => PlatformHelper.LaunchBrowser(WIKI_URL)),
            Option.Button(TazLang.Get("options_help_askstaff", "Ask Staff for Help"), () => GameActions.RequestHelp()),
            Option.Button(TazLang.Get("topbargump_objectlookup", "Object Lookup"), TargetObjectLookup)
        );
    }

    private static void TargetObjectLookup()
    {
        TargetManager targets = World.Instance.TargetManager;

        if (targets.IsTargeting)
            targets.CancelTarget();

        targets.SetTargeting(CursorTarget.SetTargetClientSide, CursorType.Target, TargetType.Neutral);
    }
}
