using ClassicUO.Configuration;
using ClassicUO.Game.UI.MyraWindows.Widgets;
using ClassicUO.Game.UI.MyraWindows.Widgets.Assistant;

namespace ClassicUO.Game.UI.MyraWindows.Options.Pages;

/// <summary>Options: every hotkey the client has.</summary>
internal static class HotkeysPage
{
    /// <summary>Returns every section of the page.</summary>
    internal static IOptionSource GetContent() =>
        OptionsUi.Page(Hotkeys());

    private static OptionFragment Hotkeys()
    {
        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_hotkeys_hotkeys", "Hotkeys") },
            Option.Custom(HotkeysTabContent.Build, new SearchMetadata(TazLang.Get("options_tab_hotkeys", "Hotkeys")))
        );
    }
}
