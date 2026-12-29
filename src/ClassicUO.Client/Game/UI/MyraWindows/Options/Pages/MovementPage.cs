using ClassicUO.Common;
using ClassicUO.Configuration;
using ClassicUO.Game.UI.MyraWindows.Widgets;

namespace ClassicUO.Game.UI.MyraWindows.Options.Pages;

/// <summary>Options: walking, pathfinding, and following.</summary>
internal static class MovementPage
{
    /// <summary>Returns every section of the page.</summary>
    internal static IOptionSource GetContent() =>
        OptionsUi.Page(
            Running(),
            Pathfinding(),
            Following()
        );

    private static OptionFragment Running()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_movement_running", "Running") },
            Option.Checkbox(
                TazLang.Get("mog_movementtab_running_movementkeys"),
                new Accessor<bool>(() => profile.RunWithMovementKeys),
                search: new SearchMetadata(
                    TazLang.Get("mog_movementtab_running_movementkeys"),
                    Keywords: [TazLang.Get("mog_kw_run"), TazLang.Get("mog_kw_wasd"), TazLang.Get("mog_kw_keyboard")]
                )
            ),
            Option.Checkbox(
                TazLang.Get("mog_movementtab_usewasdmovement"),
                new Accessor<bool>(() => ProfileManager.GlobalSettings.UseWASDInsteadArrowKeys),
                search: new SearchMetadata(TazLang.Get("mog_movementtab_usewasdmovement"), Keywords: [TazLang.Get("mog_kw_wasd"), TazLang.Get("mog_kw_keyboard")])
            )
        );
    }

    private static OptionFragment Pathfinding()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_movement_pathfinding", "Pathfinding") },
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
            new VisualContainerProps { LabelText = TazLang.Get("options_movement_following", "Following") },
            Option.Slider(
                TazLang.Get("mog_tazuo_autofollowdistance"),
                1,
                10,
                new Accessor<int>(() => profile.AutoFollowDistance),
                search: new SearchMetadata(TazLang.Get("mog_tazuo_autofollowdistance"), Keywords: [TazLang.Get("mog_kw_distance")])
            )
        );
    }
}
