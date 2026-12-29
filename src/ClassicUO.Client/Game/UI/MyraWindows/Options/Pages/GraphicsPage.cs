using ClassicUO.Configuration;
using ClassicUO.Game.UI.MyraWindows.Widgets;
using ClassicUO.Game.UI.MyraWindows.Widgets.Assistant.Filters;

namespace ClassicUO.Game.UI.MyraWindows.Options.Pages;

/// <summary>Options: swapping one picture for another.</summary>
internal static class GraphicsPage
{
    /// <summary>Returns every section of the page.</summary>
    internal static IOptionSource GetContent() =>
        OptionsUi.Page(Graphics());

    private static OptionFragment Graphics()
    {
        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_graphics_graphics", "Graphic Replacements") },
            Option.Custom(GraphicReplacementTabContent.Build, new SearchMetadata(TazLang.Get("options_graphics_replace", "Graphic replacements")))
        );
    }
}
