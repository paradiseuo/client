using ClassicUO.Common;
using ClassicUO.Common.Enums;
using ClassicUO.Configuration;
using ClassicUO.Game.Managers;
using ClassicUO.Game.UI.Gumps;
using ClassicUO.Game.UI.Gumps.GridContainers;
using ClassicUO.Game.UI.Gumps.GridHighLight;
using ClassicUO.Game.UI.MyraWindows.Widgets;

namespace ClassicUO.Game.UI.MyraWindows.Options.Pages;

/// <summary>Options: bags, corpses, and grid containers.</summary>
internal static class ContainersPage
{
    /// <summary>Returns every section of the page.</summary>
    internal static IOptionSource GetContent() =>
        OptionsUi.Page(
            Style(),
            Grid(),
            Original()
        );

    private static OptionFragment Style()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_containers_style", "Style") },
            Option.LComboBox(
                TazLang.Get("mog_general_containerstyle"),
                new Accessor<ContainerStyle>(() => profile.ContainerStyle, v => profile.ContainerStyle = v),
                "mog_containerstyleopt_",
                search: new SearchMetadata(TazLang.Get("mog_general_containerstyle"), Keywords: [TazLang.Get("mog_kw_container"), TazLang.Get("mog_kw_style")])
            ),
            Option.LComboBox(
                TazLang.Get("mog_tazuo_corpsecontainerstyle"),
                new Accessor<CorpseContainerStyle>(() => profile.CorpseContainerStyle, v => profile.CorpseContainerStyle = v),
                "mog_tazuo_corpsestyleopt_",
                TazLang.Get("mog_tazuo_tooltipcorpsecontainerstyle"),
                search: new SearchMetadata(TazLang.Get("mog_tazuo_corpsecontainerstyle"), Keywords: [TazLang.Get("mog_kw_corpse"), TazLang.Get("mog_kw_style"), TazLang.Get("mog_kw_container")])
            ),
            Option.Checkbox(
                TazLang.Get("mog_general_autoopencorpse"),
                new Accessor<bool>(() => profile.AutoOpenCorpses),
                search: new SearchMetadata(TazLang.Get("mog_general_autoopencorpse"), [TazLang.Get("mog_kw_misc")], [TazLang.Get("mog_kw_corpse")])
            )
        );
    }

    private static OptionFragment Grid()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_containers_grid", "Grid Containers") },
            Option.ComboBox(
                TazLang.Get("gridcontainer_defaultview", "Default container view"),
                new Accessor<int>(
                    () => profile.GridContainerViewMode,
                    i =>
                    {
                        profile.GridContainerViewMode = i;
                        GridContainer.UpdateAllGridContainers();
                    }
                ),
                [TazLang.Get("gridcontainer_view_grid_short", "Grid"), TazLang.Get("gridcontainer_view_list_short", "List")],
                search: new SearchMetadata(TazLang.Get("gridcontainer_defaultview", "Default container view"), Keywords: [TazLang.Get("mog_kw_view"), TazLang.Get("mog_kw_grid")])
            ),
            Option.Checkbox(
                TazLang.Get("mog_tazuo_enablecontainerpreview"),
                new Accessor<bool>(() => profile.GridEnableContPreview),
                TazLang.Get("mog_tazuo_tooltippreview"),
                search: new SearchMetadata(TazLang.Get("mog_tazuo_enablecontainerpreview"), Keywords: [TazLang.Get("mog_kw_preview")])
            ),
            Option.Slider(
                TazLang.Get("mog_tazuo_gridcontainerscale"),
                50,
                200,
                new Accessor<float>(() => profile.GridContainersScale, f => profile.GridContainersScale = (byte)f),
                search: new SearchMetadata(TazLang.Get("mog_tazuo_gridcontainerscale"), Keywords: [TazLang.Get("mog_kw_scale"), TazLang.Get("mog_kw_size")])
            ),
            Option.Slider(
                TazLang.Get("mog_tazuo_defaultgridrows"),
                1,
                20,
                new Accessor<int>(() => profile.Grid_DefaultRows),
                search: new SearchMetadata(TazLang.Get("mog_tazuo_defaultgridrows"), Keywords: [TazLang.Get("mog_kw_row")])
            ),
            Option.Slider(
                TazLang.Get("mog_tazuo_defaultgridcolumns"),
                1,
                20,
                new Accessor<int>(() => profile.Grid_DefaultColumns),
                search: new SearchMetadata(TazLang.Get("mog_tazuo_defaultgridcolumns"), Keywords: [TazLang.Get("mog_kw_column")])
            ),
            Option.Slider(
                TazLang.Get("mog_tazuo_containeropacity"),
                0,
                100,
                new Accessor<float>(() => profile.ContainerOpacity, f =>
                {
                    profile.ContainerOpacity = (byte)f;
                    GridContainer.UpdateAllGridContainers();
                }),
                search: new SearchMetadata(TazLang.Get("mog_tazuo_containeropacity"), Keywords: [TazLang.Get("mog_kw_opacity")])
            ),
            Option.Checkbox(
                TazLang.Get("mog_tazuo_usecontainershue"),
                new Accessor<bool>(
                    () => profile.Grid_UseContainerHue,
                    b =>
                    {
                        profile.Grid_UseContainerHue = b;
                        GridContainer.UpdateAllGridContainers();
                    }
                ),
                search: new SearchMetadata(TazLang.Get("mog_tazuo_usecontainershue"), Keywords: [TazLang.Get("mog_kw_hue")])
            ),
            Option.Checkbox(
                TazLang.Get("mog_tazuo_highlightlowcontrastitems"),
                new Accessor<bool>(() => profile.GridHighlightLowContrastItems),
                search: new SearchMetadata(TazLang.Get("mog_tazuo_highlightlowcontrastitems"), Keywords: [TazLang.Get("mog_kw_highlight"), TazLang.Get("mog_kw_low"), TazLang.Get("mog_kw_contrast"), TazLang.Get("mog_kw_item")])
            ),
            Option.Button(
                TazLang.Get("mog_tazuo_gridhighlightsettings"),
                () => GridHighlightMenu.Open(World.Instance),
                search: new SearchMetadata(TazLang.Get("mog_tazuo_gridhighlightsettings"), Keywords: [TazLang.Get("mog_kw_highlight"), TazLang.Get("mog_kw_setting")])
            )
        );
    }

    private static OptionFragment Original()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_containers_original", "Original Containers") },
            Option.Slider(
                TazLang.Get("mog_containers_containerscale"),
                Constants.MIN_CONTAINER_SIZE_PERC,
                Constants.MAX_CONTAINER_SIZE_PERC,
                new Accessor<float>(() => profile.ContainersScale, f =>
                {
                    profile.ContainersScale = (byte)f;
                    UIManager.ContainerScale = (byte)f / 100f;
                    UIManager.ForEach<ContainerGump>(c => c.RequestUpdateContents());
                }),
                search: new SearchMetadata(TazLang.Get("mog_containers_containerscale"), Keywords: [TazLang.Get("mog_kw_scale"), TazLang.Get("mog_kw_size")])
            ),
            Option.Checkbox(
                TazLang.Get("mog_containers_highlightcontainerongroundwhenmouseisoveracontainergump"),
                new Accessor<bool>(() => profile.HighlightContainerWhenSelected),
                search: new SearchMetadata(
                    TazLang.Get("mog_containers_highlightcontainerongroundwhenmouseisoveracontainergump"),
                    Keywords: [TazLang.Get("mog_kw_highlight"), TazLang.Get("mog_kw_ground"), TazLang.Get("mog_kw_mouse"), TazLang.Get("mog_kw_over")]
                )
            )
        );
    }
}
