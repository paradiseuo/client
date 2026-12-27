using ClassicUO.Common;
using ClassicUO.Configuration;
using ClassicUO.Game.Data;
using ClassicUO.Game.Managers.EnhancedMap;
using ClassicUO.Game.Managers;
using ClassicUO.Game.Scenes;
using ClassicUO.Game.UI.Gumps;
using ClassicUO.Game.UI.MyraWindows.Widgets.Search;
using ClassicUO.Game.UI.MyraWindows.Widgets;
using ClassicUO.Utility;

namespace ClassicUO.Game.UI.MyraWindows.Options.Pages;

/// <summary>Options page for how the mouse, keys, and controller behave.</summary>
internal static class ControlsPage
{
    /// <summary>Returns every section of the page.</summary>
    internal static IOptionSource GetContent() =>
        OptionsUi.Page(
            Running(),
            Following(),
            Keys(),
            Mouse(),
            BuiltInKeys(),
            Controller()
        );

    private static OptionFragment Running()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_controls_running", "Running and Pathfinding") },
            Option.Checkbox(
                TazLang.Get("mog_movementtab_running_movementkeys"),
                new Accessor<bool>(() => profile.RunWithMovementKeys),
                search: new SearchMetadata(
                    TazLang.Get("mog_movementtab_running_movementkeys"),
                    Keywords: [TazLang.Get("mog_kw_run"), TazLang.Get("mog_kw_wasd"), TazLang.Get("mog_kw_keyboard")]
                )
            ),
            Option.Checkbox(
                TazLang.Get("mog_movementtab_running_rununlesshidden"),
                new Accessor<bool>(() => profile.AlwaysRunUnlessHidden),
                search: new SearchMetadata(TazLang.Get("mog_movementtab_running_rununlesshidden"), Keywords: [TazLang.Get("mog_kw_run"), TazLang.Get("mog_kw_hidden")])
            ),
            Option.Checkbox(
                TazLang.Get("mog_movementtab_autoavoidobstacles"),
                new Accessor<bool>(() => profile.AutoAvoidObstacules),
                search: new SearchMetadata(TazLang.Get("mog_movementtab_autoavoidobstacles"), Keywords: [TazLang.Get("mog_kw_avoid"), TazLang.Get("mog_kw_obstacle")])
            ),
            Option.Checkbox(
                TazLang.Get("mog_movementtab_doors_blockwalkingdoors"),
                new Accessor<bool>(() => profile.BlockDoorMovement),
                search: new SearchMetadata(TazLang.Get("mog_movementtab_doors_blockwalkingdoors"), Keywords: [TazLang.Get("mog_kw_door"), TazLang.Get("mog_kw_block")])
            ),
            OptionsUi.CheckBoxGroup(
                new PropertyBinder(new Accessor<bool>(() => profile.EnablePathfind), TazLang.Get("mog_movementtab_pathfinding_enablepathfinding")),
                Option.Checkbox(
                    TazLang.Get("mog_movementtab_pathfinding_shiftpathfinding"),
                    new Accessor<bool>(() => profile.UseShiftToPathfind),
                    search: new SearchMetadata(TazLang.Get("mog_movementtab_pathfinding_shiftpathfinding"), Keywords: [TazLang.Get("mog_kw_pathfinding"), TazLang.Get("mog_kw_shift")])
                ),
                Option.Checkbox(
                    TazLang.Get("mog_movementtab_pathfinding_singleclickpathfind"),
                    new Accessor<bool>(() => profile.PathfindSingleClick),
                    search: new SearchMetadata(TazLang.Get("mog_movementtab_pathfinding_singleclickpathfind"), Keywords: [TazLang.Get("mog_kw_pathfinding"), TazLang.Get("mog_kw_click")])
                )
            ).WithSearch(new SearchMetadata(TazLang.Get("mog_movementtab_label"), Tags: [TazLang.Get("mog_kw_movement")], Keywords: [TazLang.Get("mog_kw_pathfinding")]))
        );
    }

    private static OptionFragment Following()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("mog_movementtab_autofollow") },
            Option.Slider(
                TazLang.Get("mog_tazuo_autofollowdistance"),
                1,
                10,
                new Accessor<int>(() => profile.AutoFollowDistance),
                search: new SearchMetadata(TazLang.Get("mog_tazuo_autofollowdistance"), Keywords: [TazLang.Get("mog_kw_distance")])
            ),
            Option.Checkbox(
                TazLang.Get("mog_tazuo_disableautofollow"),
                new Accessor<bool>(() => profile.DisableAutoFollowAlt),
                search: new SearchMetadata(TazLang.Get("mog_tazuo_disableautofollow"), Keywords: [TazLang.Get("mog_kw_disable"), TazLang.Get("mog_kw_alt")])
            )
        ).AsSearchGroup()
         .WithSearch(new SearchMetadata(Keywords: [TazLang.Get("mog_kw_auto"), TazLang.Get("mog_kw_follow")]));
    }

    private static OptionFragment Keys()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_controls_keys", "Shift, Alt, and Tab") },
            Option.Checkbox(
                TazLang.Get("mog_general_shiftcontext"),
                new Accessor<bool>(() => profile.HoldShiftForContext),
                search: new SearchMetadata(TazLang.Get("mog_general_shiftcontext"), Keywords: [TazLang.Get("mog_kw_shift"), TazLang.Get("mog_kw_context")])
            ),
            Option.Checkbox(
                TazLang.Get("mog_general_shiftsplit"),
                new Accessor<bool>(() => profile.HoldShiftToSplitStack),
                search: new SearchMetadata(TazLang.Get("mog_general_shiftsplit"), Keywords: [TazLang.Get("mog_kw_shift"), TazLang.Get("mog_kw_split")])
            ),
            Option.Checkbox(
                TazLang.Get("mog_gumpstab_alttomovegumps"),
                new Accessor<bool>(() => profile.HoldAltToMoveGumps),
                null,
                new SearchMetadata(TazLang.Get("mog_gumpstab_alttomovegumps"), Keywords: [TazLang.Get("mog_kw_move"), TazLang.Get("mog_kw_drag"), TazLang.Get("mog_kw_alt")])
            ),
            Option.Checkbox(
                TazLang.Get("mog_gumpstab_altforanchorsgumps"),
                new Accessor<bool>(() => profile.HoldDownKeyAltToCloseAnchored),
                null,
                new SearchMetadata(TazLang.Get("mog_gumpstab_altforanchorsgumps"), Keywords: [TazLang.Get("mog_kw_anchor"), TazLang.Get("mog_kw_alt"), TazLang.Get("mog_kw_close")])
            ),
            Option.Checkbox(
                TazLang.Get("mog_gumpstab_closeentireanchorwithrclick"),
                new Accessor<bool>(() => profile.CloseAllAnchoredGumpsInGroupWithRightClick),
                null,
                new SearchMetadata(TazLang.Get("mog_gumpstab_closeentireanchorwithrclick"), Keywords: [TazLang.Get("mog_kw_anchor"), TazLang.Get("mog_kw_right"), TazLang.Get("mog_kw_rightclick"), TazLang.Get("mog_kw_group")])
            ),
            Option.Checkbox(
                TazLang.Get("mog_gumpstab_enablegumpopacityadjustviaaltscroll"),
                new Accessor<bool>(() => profile.EnableAlphaScrollingOnGumps),
                null,
                new SearchMetadata(
                    TazLang.Get("mog_gumpstab_enablegumpopacityadjustviaaltscroll"),
                    Keywords: [TazLang.Get("mog_kw_alpha"), TazLang.Get("mog_kw_opacity"), TazLang.Get("mog_kw_transparency"), TazLang.Get("mog_kw_scroll"), TazLang.Get("mog_kw_altscroll")]
                )
            ),
            Option.Checkbox(
                TazLang.Get("mog_combattab_combat_holdtabforcombat"),
                new Accessor<bool>(() => profile.HoldDownKeyTab),
                search: new SearchMetadata(TazLang.Get("mog_combattab_combat_holdtabforcombat"), Keywords: [TazLang.Get("mog_kw_tab")])
            )
        );
    }

    private static OptionFragment Mouse()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_controls_mouse", "Mouse") },
            Option.Checkbox(
                TazLang.Get("mog_general_salloseasygrab"),
                new Accessor<bool>(() => profile.SallosEasyGrab),
                TazLang.Get("mog_general_sallostooltip"),
                new SearchMetadata(TazLang.Get("mog_general_salloseasygrab"), Keywords: [TazLang.Get("mog_kw_sallos"), TazLang.Get("mog_kw_grab")])
            ),
            Option.Checkbox(
                TazLang.Get("mog_tazuo_showdragitempreview"),
                new Accessor<bool>(() => ProfileManager.GlobalSettings.ShowDragItemPreview),
                search: new SearchMetadata(TazLang.Get("mog_tazuo_showdragitempreview"), Keywords: [TazLang.Get("mog_kw_drag"), TazLang.Get("mog_kw_item"), TazLang.Get("mog_kw_preview")])
            )
        );
    }

    private static OptionFragment BuiltInKeys()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_controls_builtinkeys", "Built-in Keys") },
            Option.Checkbox(
                TazLang.Get("mog_misctab_experimental_disabledefaultuohotkeys"),
                new Accessor<bool>(() => profile.DisableDefaultHotkeys),
                search: new SearchMetadata(TazLang.Get("mog_misctab_experimental_disabledefaultuohotkeys"),
                    Keywords: [TazLang.Get("mog_kw_hotkey"), TazLang.Get("mog_kw_disable")])
            ),
            Option.Checkbox(
                TazLang.Get("mog_misctab_experimental_disablearrowsnumlockarrowsplayermovement"),
                new Accessor<bool>(() => profile.DisableArrowBtn),
                search: new SearchMetadata(TazLang.Get("mog_misctab_experimental_disablearrowsnumlockarrowsplayermovement"),
                    Keywords: [TazLang.Get("mog_kw_arrow"), TazLang.Get("mog_kw_movement")])
            ),
            Option.Checkbox(
                TazLang.Get("mog_misctab_experimental_disabletabtogglewarmode"),
                new Accessor<bool>(() => profile.DisableTabBtn),
                search: new SearchMetadata(TazLang.Get("mog_misctab_experimental_disabletabtogglewarmode"),
                    Keywords: [TazLang.Get("mog_kw_tab"), TazLang.Get("mog_kw_warmode")])
            ),
            Option.Checkbox(
                TazLang.Get("mog_misctab_experimental_disablectrlqwmessagehistory"),
                new Accessor<bool>(() => profile.DisableCtrlQWBtn),
                search: new SearchMetadata(TazLang.Get("mog_misctab_experimental_disablectrlqwmessagehistory"),
                    Keywords: [TazLang.Get("mog_kw_history"), TazLang.Get("mog_kw_message")])
            ),
            Option.Checkbox(
                TazLang.Get("mog_misctab_experimental_disablerightleftclickautomove"),
                new Accessor<bool>(() => profile.DisableAutoMove),
                search: new SearchMetadata(TazLang.Get("mog_misctab_experimental_disablerightleftclickautomove"),
                    Keywords: [TazLang.Get("mog_kw_automove"), TazLang.Get("mog_kw_click")])
            )
        );
    }

    private static OptionFragment Controller()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("mog_movementtab_controller_label"), LabelLink = "https://tazuo.org/wiki/tazuocontroller-support" },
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
