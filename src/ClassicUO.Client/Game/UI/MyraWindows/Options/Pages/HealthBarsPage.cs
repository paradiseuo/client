using ClassicUO.Common;
using ClassicUO.Configuration;
using ClassicUO.Game.Data;
using ClassicUO.Game.UI.MyraWindows.Options.Tabs;
using ClassicUO.Game.UI.MyraWindows.Widgets;

namespace ClassicUO.Game.UI.MyraWindows.Options.Pages;

/// <summary>Options page for health bars, nameplates, and the colors of names.</summary>
internal static class HealthBarsPage
{
    /// <summary>Returns every section of the page.</summary>
    internal static IOptionSource GetContent() =>
        OptionsUi.Page(
            HealthBars(),
            LowHealth(),
            Nameplates(),
            NameColors(),
            Enemies()
        );

    private static OptionFragment HealthBars() =>
        OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_healthbars_healthbars", "Health Bars") },
            HealthBarsTab.GetContent()
        );

    private static OptionFragment LowHealth()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_healthbars_lowhealth", "Low Health Warning") },
            OptionsUi.CheckBoxGroup(
                new PropertyBinder(new Accessor<bool>(() => profile.EnableHealthIndicator), TazLang.Get("mog_tazuo_healthbarindicator"), TazLang.Get("mog_tazuo_healthbarindicatortooltip")),
                Option.Slider(
                    TazLang.Get("mog_tazuo_onlyshowbelowhp"),
                    0,
                    100,
                    new Accessor<float>(
                        () => profile.ShowHealthIndicatorBelow * 100f,
                        value => profile.ShowHealthIndicatorBelow = value / 100f
                    ),
                    search: new SearchMetadata(TazLang.Get("mog_tazuo_onlyshowbelowhp"), Keywords: [TazLang.Get("mog_kw_hp")])
                ),
                Option.Slider(
                    TazLang.Get("mog_tazuo_size"),
                    1,
                    25,
                    new Accessor<float>(() => profile.HealthIndicatorWidth, f => profile.HealthIndicatorWidth = (int)f),
                    search: new SearchMetadata(TazLang.Get("mog_tazuo_size"), Keywords: [TazLang.Get("mog_kw_size")])
                )
            ).WithSearch(new SearchMetadata(TazLang.Get("mog_tazuo_healthbarindicator"), Keywords: [TazLang.Get("mog_kw_indicator"), TazLang.Get("mog_kw_border")]))
        );
    }

    private static OptionFragment Nameplates() =>
        OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_healthbars_nameplates", "Nameplates") },
            NameplatesTab.GetContent()
        );

    private static OptionFragment NameColors()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("mog_mobilestab_hues_huemobilebynotoriety") },
            Option.HuePicker(
                TazLang.Get("mog_combattab_spells_innocentcolor"),
                new Accessor<ushort>(() => profile.InnocentHue),
                new SearchMetadata(TazLang.Get("mog_combattab_spells_innocentcolor"), Keywords: [TazLang.Get("mog_kw_notoriety"), TazLang.Get("mog_kw_innocent")])
            ),
            Option.HuePicker(
                TazLang.Get("mog_combattab_spells_beneficialspell"),
                new Accessor<ushort>(() => profile.BeneficHue),
                new SearchMetadata(TazLang.Get("mog_combattab_spells_beneficialspell"), Keywords: [TazLang.Get("mog_kw_notoriety"), TazLang.Get("mog_kw_beneficial")])
            ),
            Option.HuePicker(
                TazLang.Get("mog_combattab_spells_friendcolor"),
                new Accessor<ushort>(() => profile.FriendHue),
                new SearchMetadata(TazLang.Get("mog_combattab_spells_friendcolor"), Keywords: [TazLang.Get("mog_kw_notoriety"), TazLang.Get("mog_kw_friend")])
            ),
            Option.HuePicker(
                TazLang.Get("mog_combattab_spells_harmfulspell"),
                new Accessor<ushort>(() => profile.HarmfulHue),
                new SearchMetadata(TazLang.Get("mog_combattab_spells_harmfulspell"), Keywords: [TazLang.Get("mog_kw_notoriety"), TazLang.Get("mog_kw_harmful")])
            ),
            Option.HuePicker(
                TazLang.Get("mog_combattab_spells_criminal"),
                new Accessor<ushort>(() => profile.CriminalHue),
                new SearchMetadata(TazLang.Get("mog_combattab_spells_criminal"), Keywords: [TazLang.Get("mog_kw_notoriety"), TazLang.Get("mog_kw_criminal")])
            ),
            Option.HuePicker(
                TazLang.Get("mog_combattab_spells_neutralspell"),
                new Accessor<ushort>(() => profile.NeutralHue),
                new SearchMetadata(TazLang.Get("mog_combattab_spells_neutralspell"), Keywords: [TazLang.Get("mog_kw_notoriety"), TazLang.Get("mog_kw_neutral")])
            ),
            Option.HuePicker(
                TazLang.Get("mog_combattab_spells_canbeattackedhue"),
                new Accessor<ushort>(() => profile.CanAttackHue),
                new SearchMetadata(TazLang.Get("mog_combattab_spells_canbeattackedhue"), Keywords: [TazLang.Get("mog_kw_notoriety"), TazLang.Get("mog_kw_attack")])
            ),
            Option.HuePicker(
                TazLang.Get("mog_combattab_spells_murderer"),
                new Accessor<ushort>(() => profile.MurdererHue),
                new SearchMetadata(TazLang.Get("mog_combattab_spells_murderer"), Keywords: [TazLang.Get("mog_kw_notoriety"), TazLang.Get("mog_kw_murderer")])
            ),
            Option.HuePicker(
                TazLang.Get("mog_combattab_spells_enemy"),
                new Accessor<ushort>(() => profile.EnemyHue),
                new SearchMetadata(TazLang.Get("mog_combattab_spells_enemy"), Keywords: [TazLang.Get("mog_kw_notoriety"), TazLang.Get("mog_kw_enemy")])
            )
        ).WithSearch(new SearchMetadata(Tags: [TazLang.Get("mog_kw_mobile"), TazLang.Get("mog_kw_notoriety")]));
    }

    private static OptionFragment Enemies()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_healthbars_enemies", "Enemies") },
            Option.Checkbox(
                TazLang.Get("mog_general_disablegrayenemies"),
                new Accessor<bool>(() => profile.DisableGrayEnemies),
                search: new SearchMetadata(TazLang.Get("mog_general_disablegrayenemies"), Keywords: [TazLang.Get("mog_kw_enemy"), TazLang.Get("mog_kw_disable")])
            )
        );
    }
}
