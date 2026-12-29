using ClassicUO.Common;
using ClassicUO.Configuration;
using ClassicUO.Game.UI.MyraWindows.Widgets;

namespace ClassicUO.Game.UI.MyraWindows.Options.Pages;

/// <summary>Options: clicks and held keys.</summary>
internal static class MouseAndKeysPage
{
    /// <summary>Returns every section of the page.</summary>
    internal static IOptionSource GetContent() =>
        OptionsUi.Page(
            Mouse(),
            Keys(),
            Queue()
        );

    private static OptionFragment Mouse()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_mouseandkeys_mouse", "Mouse") },
            Option.Checkbox(
                TazLang.Get("assistant_singleclicklasttarg"),
                new Accessor<bool>(() => profile.SingleClickMobileSetsLastTarget)
            ),
            Option.Checkbox(
                TazLang.Get("mog_general_highlightobjects"),
                new Accessor<bool>(() => profile.HighlightGameObjects),
                search: new SearchMetadata(TazLang.Get("mog_general_highlightobjects"), Keywords: [TazLang.Get("mog_kw_highlight")])
            )
        );
    }

    private static OptionFragment Keys()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_mouseandkeys_keys", "Keys") },
            Option.Checkbox(
                TazLang.Get("mog_gumpstab_alttomovegumps"),
                new Accessor<bool>(() => profile.HoldAltToMoveGumps),
                null,
                new SearchMetadata(TazLang.Get("mog_gumpstab_alttomovegumps"), Keywords: [TazLang.Get("mog_kw_move"), TazLang.Get("mog_kw_drag"), TazLang.Get("mog_kw_alt")])
            ),
            Option.Checkbox(
                TazLang.Get("mog_combattab_combat_holdtabforcombat"),
                new Accessor<bool>(() => profile.HoldDownKeyTab),
                search: new SearchMetadata(TazLang.Get("mog_combattab_combat_holdtabforcombat"), Keywords: [TazLang.Get("mog_kw_tab")])
            ),
            Option.Checkbox(
                TazLang.Get("mog_misctab_experimental_disabletabtogglewarmode"),
                new Accessor<bool>(() => profile.DisableTabBtn),
                search: new SearchMetadata(TazLang.Get("mog_misctab_experimental_disabletabtogglewarmode"),
                    Keywords: [TazLang.Get("mog_kw_tab"), TazLang.Get("mog_kw_warmode")])
            )
        );
    }

    private static OptionFragment Queue()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_mouseandkeys_queue", "Queue") },
            Option.Checkbox(
                TazLang.Get("assistant_queueitemmoves"),
                new Accessor<bool>(() => profile.QueueManualItemMoves),
                TazLang.Get("assistant_queueitemmoves_tooltip")
            ),
            Option.Checkbox(
                TazLang.Get("assistant_queueobjectuses"),
                new Accessor<bool>(() => profile.QueueManualItemUses),
                TazLang.Get("assistant_queueobjectuses_tooltip")
            )
        );
    }
}
