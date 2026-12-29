using ClassicUO.Configuration;
using ClassicUO.Game.UI.MyraWindows.Widgets;
using ClassicUO.Game.UI.MyraWindows.Widgets.Assistant.ItemDatabase;

namespace ClassicUO.Game.UI.MyraWindows.Options.Pages;

/// <summary>Options: finding items seen before.</summary>
internal static class ItemDatabasePage
{
    /// <summary>Returns every section of the page.</summary>
    internal static IOptionSource GetContent() =>
        OptionsUi.Page(Database());

    private static OptionFragment Database()
    {
        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_itemdatabase_database", "Item Database") },
            Option.Custom(ItemDatabaseTabContent.Build, new SearchMetadata(TazLang.Get("assistantwindow_tab_itemdatabase", "Item Database")))
        );
    }
}
