using ClassicUO.Common;
using ClassicUO.Configuration;
using ClassicUO.Game.UI.MyraWindows.Widgets;
using ClassicUO.Game.UI.MyraWindows.Widgets.Assistant.Filters;

namespace ClassicUO.Game.UI.MyraWindows.Options.Pages;

/// <summary>Options: roofs, plants, houses, and seasons.</summary>
internal static class WorldPage
{
    /// <summary>Returns every section of the page.</summary>
    internal static IOptionSource GetContent() =>
        OptionsUi.Page(
            Scenery(),
            Spells(),
            Season()
        );

    private static OptionFragment Scenery()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_world_scenery", "Scenery") },
            Option.Checkbox(
                TazLang.Get("mog_gameplaytab_terrain_hideroof"),
                new Accessor<bool>(() => !profile.DrawRoofs, hide => profile.DrawRoofs = !hide),
                search: new SearchMetadata(TazLang.Get("mog_gameplaytab_terrain_hideroof"), Keywords: [TazLang.Get("mog_kw_roof")])
            ),
            Option.Checkbox(
                TazLang.Get("mog_gameplaytab_terrain_treestostump"),
                new Accessor<bool>(() => profile.TreeToStumps),
                search: new SearchMetadata(TazLang.Get("mog_gameplaytab_terrain_treestostump"), Keywords: [TazLang.Get("mog_kw_tree"), TazLang.Get("mog_kw_stump")])
            ),
            Option.Checkbox(
                TazLang.Get("mog_gameplaytab_terrain_hidevegetation"),
                new Accessor<bool>(() => profile.HideVegetation),
                search: new SearchMetadata(TazLang.Get("mog_gameplaytab_terrain_hidevegetation"), Keywords: [TazLang.Get("mog_kw_vegetation")])
            ),
            OptionsUi.CheckBoxGroup(
                new PropertyBinder(new Accessor<bool>(() => ProfileManager.GlobalSettings.UseCircleOfTransparency), TazLang.Get("mog_general_enablecot")),
                Option.Slider(
                    TazLang.Get("mog_general_cotdistance"),
                    Constants.MIN_CIRCLE_OF_TRANSPARENCY_RADIUS,
                    Constants.MAX_CIRCLE_OF_TRANSPARENCY_RADIUS,
                    new Accessor<float>(() => ProfileManager.GlobalSettings.CircleOfTransparencyRadius, f => ProfileManager.GlobalSettings.CircleOfTransparencyRadius = (int)f),
                    search: new SearchMetadata(TazLang.Get("mog_general_cotdistance"), Keywords: [TazLang.Get("mog_kw_cot"), TazLang.Get("mog_kw_distance")])
                )
            ).WithSearch(new SearchMetadata(TazLang.Get("mog_videotab_misc_label"), [TazLang.Get("mog_kw_misc")], [TazLang.Get("mog_kw_cot"), TazLang.Get("mog_kw_circle")])),
            Option.Checkbox(
                TazLang.Get("mog_misctab_enablehousetransparency"),
                new Accessor<bool>(() => profile.ForceHouseTransparency),
                search: new SearchMetadata(TazLang.Get("mog_misctab_enablehousetransparency"), [TazLang.Get("mog_kw_misc")], [TazLang.Get("mog_kw_house"), TazLang.Get("mog_kw_transparency")])
            )
        );
    }

    private static OptionFragment Spells()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_world_spells", "Field Spells") },
            Option.ComboBox(
                TazLang.Get("mog_gameplaytab_terrain_magicfieldtype"),
                new Accessor<int>(() => profile.FieldsType),
                [TazLang.Get("mog_general_magicfieldopt_normal"), TazLang.Get("mog_general_magicfieldopt_static"), TazLang.Get("mog_general_magicfieldopt_tile")],
                search: new SearchMetadata(TazLang.Get("mog_gameplaytab_terrain_magicfieldtype"), Keywords: [TazLang.Get("mog_kw_magic"), TazLang.Get("mog_kw_field")])
            )
        );
    }

    private static OptionFragment Season()
    {
        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_world_season", "Season") },
            Option.Custom(SeasonFilterTabContent.Build, new SearchMetadata(TazLang.Get("options_world_season", "Season"), Keywords: [TazLang.Get("mog_kw_filter")]))
        );
    }
}
