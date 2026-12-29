using ClassicUO.Common;
using ClassicUO.Configuration;
using ClassicUO.Game.UI.MyraWindows.Widgets;

namespace ClassicUO.Game.UI.MyraWindows.Options.Pages;

/// <summary>Options: clicks, held keys, and controllers.</summary>
internal static class MouseAndKeysPage
{
    /// <summary>Returns every section of the page.</summary>
    internal static IOptionSource GetContent() =>
        OptionsUi.Page(
            Mouse(),
            Keys(),
            Queue(),
            Controller()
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
            ),
            Option.Checkbox(
                TazLang.Get("mog_misctab_experimental_disablerightleftclickautomove"),
                new Accessor<bool>(() => profile.DisableAutoMove),
                search: new SearchMetadata(TazLang.Get("mog_misctab_experimental_disablerightleftclickautomove"),
                    Keywords: [TazLang.Get("mog_kw_automove"), TazLang.Get("mog_kw_click")])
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

    private static OptionFragment Controller()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_mouseandkeys_controller", "Controller") },
            OptionsUi.CheckBoxGroup(
                new PropertyBinder(new Accessor<bool>(() => profile.ControllerEnabled), TazLang.Get("mog_movementtab_controller_enablecontroller")),
                Option.Slider(
                    TazLang.Get("mog_movementtab_controller_mousesensitivity"),
                    1,
                    20,
                    new Accessor<float>(() => profile.ControllerMouseSensativity, f => profile.ControllerMouseSensativity = (int)f),
                    search: new SearchMetadata(TazLang.Get("mog_movementtab_controller_mousesensitivity"), Keywords: [TazLang.Get("mog_kw_controller"), TazLang.Get("mog_kw_sensitivity")])
                )
            ).WithSearch(new SearchMetadata(TazLang.Get("mog_movementtab_controller_label"), Tags: [TazLang.Get("mog_kw_movement")], Keywords: [TazLang.Get("mog_kw_controller")]))
        );
    }
}
