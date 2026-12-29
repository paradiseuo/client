using ClassicUO.Common;
using ClassicUO.Configuration;
using ClassicUO.Game.Managers;
using ClassicUO.Game.UI.MyraWindows.Options.Tabs;
using ClassicUO.Game.UI.MyraWindows.Widgets;

namespace ClassicUO.Game.UI.MyraWindows.Options.Pages;

/// <summary>Options: stats in the info bar and the window title.</summary>
internal static class InfoBarPage
{
    /// <summary>Returns every section of the page.</summary>
    internal static IOptionSource GetContent() =>
        OptionsUi.Page(
            InfoBar(),
            WindowTitle()
        );

    private static OptionFragment InfoBar()
    {
        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_infobar_infobar", "Info Bar") },
            InfoBarsTab.GetContent()
        );
    }

    private static OptionFragment WindowTitle()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_infobar_windowtitle", "Window Title") },
            Option.Checkbox(
                TazLang.Get("options_infobar_titlestats", "Show hit points, stamina, and mana in the window title"),
                new Accessor<bool>(
                    () => profile.EnableTitleBarStats,
                    enabled =>
                    {
                        profile.EnableTitleBarStats = enabled;

                        if (enabled)
                            TitleBarStatsManager.ForceUpdate();
                        else
                            Client.Game.SetWindowTitle(World.Instance.Player?.Name ?? string.Empty);
                    }
                )
            )
        );
    }
}
