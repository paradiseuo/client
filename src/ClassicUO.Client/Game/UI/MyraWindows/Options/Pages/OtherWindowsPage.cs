using System;
using ClassicUO.Common;
using ClassicUO.Configuration;
using ClassicUO.Game.UI.Gumps;
using ClassicUO.Game.UI.MyraWindows.Widgets;
using ClassicUO.Game.UI.MyraWindows.Widgets.Assistant;

namespace ClassicUO.Game.UI.MyraWindows.Options.Pages;

/// <summary>Options: action bars, shops, and hiding the interface.</summary>
internal static class OtherWindowsPage
{
    /// <summary>Returns every section of the page.</summary>
    internal static IOptionSource GetContent() =>
        OptionsUi.Page(
            ActionBars(),
            Shops(),
            HideWindows()
        );

    private static OptionFragment ActionBars()
    {
        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_otherwindows_actionbars", "Action Bars") },
            Option.Button(TazLang.Get("options_windows_newactionbar", "New Action Bar"), PromptNewActionBar)
        );
    }

    private static OptionFragment Shops()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_otherwindows_shops", "Shops") },
            Option.Checkbox(
                TazLang.Get("mog_gumpstab_enableadvancedshopgump"),
                new Accessor<bool>(() => profile.UseModernShopGump),
                null,
                new SearchMetadata(TazLang.Get("mog_gumpstab_enableadvancedshopgump"), Keywords: [TazLang.Get("mog_kw_modern"), TazLang.Get("mog_kw_advanced"), TazLang.Get("mog_kw_shop"), TazLang.Get("mog_kw_vendor")])
            )
        );
    }

    private static OptionFragment HideWindows()
    {
        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_otherwindows_hidewindows", "Hide Windows") },
            Option.Custom(HudTabContent.Build, new SearchMetadata(TazLang.Get("options_windows_hide", "Hide windows"), Keywords: [TazLang.Get("mog_kw_hide")]))
        );
    }

    private static void PromptNewActionBar() =>
        new PromptPopupWindow(
            TazLang.Get("actionbar_newtitle", "New action bar"),
            TazLang.Get("actionbar_newmessage", "Name for the new action bar:"),
            name => ActionBarGump.Create(World.Instance, name),
            TazLang.Get("uicommons_create", "Create"),
            TazLang.Get("uicommons_cancel", "Cancel")
        );
}
