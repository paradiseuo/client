using ClassicUO.Common;
using ClassicUO.Configuration;
using ClassicUO.Game.UI.MyraWindows.Widgets;

namespace ClassicUO.Game.UI.MyraWindows.Options.Pages;

/// <summary>Options: targets, highlights, and fighting.</summary>
internal static class CombatPage
{
    /// <summary>Returns every section of the page.</summary>
    internal static IOptionSource GetContent() =>
        OptionsUi.Page(
            Targets(),
            Highlights(),
            LowHealth(),
            Hands()
        );

    private static OptionFragment Targets()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_combat_targets", "Targets") },
            Option.Checkbox(
                TazLang.Get("mog_general_showtargetindicator"),
                new Accessor<bool>(() => profile.ShowTargetIndicator),
                search: new SearchMetadata(TazLang.Get("mog_general_showtargetindicator"), Keywords: [TazLang.Get("mog_kw_target"), TazLang.Get("mog_kw_indicator")])
            ),
            Option.Checkbox(
                TazLang.Get("mog_general_cursorrange"),
                new Accessor<bool>(() => profile.ShowTargetRangeIndicator),
                search: new SearchMetadata(TazLang.Get("mog_general_cursorrange"), Keywords: [TazLang.Get("mog_kw_cursor"), TazLang.Get("mog_kw_range")])
            ),
            Option.Checkbox(
                TazLang.Get("mog_combattab_combat_enabledpscounter"),
                new Accessor<bool>(() => profile.ShowDPS),
                search: new SearchMetadata(TazLang.Get("mog_combattab_combat_enabledpscounter"), Keywords: [TazLang.Get("mog_kw_dps"), TazLang.Get("mog_kw_damage")])
            )
        );
    }

    private static OptionFragment Highlights()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_combat_highlights", "Highlights") },
            Option.Checkbox(
                TazLang.Get("mog_mobilestab_highlighting_highlightpoisoned"),
                new Accessor<bool>(() => profile.HighlightMobilesByPoisoned),
                search: new SearchMetadata(TazLang.Get("mog_mobilestab_highlighting_highlightpoisoned"), Keywords: [TazLang.Get("mog_kw_highlight"), TazLang.Get("mog_kw_poison")])
            ),
            Option.Checkbox(
                TazLang.Get("mog_mobilestab_highlighting_highlightpara"),
                new Accessor<bool>(() => profile.HighlightMobilesByParalize),
                search: new SearchMetadata(TazLang.Get("mog_mobilestab_highlighting_highlightpara"), Keywords: [TazLang.Get("mog_kw_highlight"), TazLang.Get("mog_kw_paralyze")])
            ),
            Option.Checkbox(
                TazLang.Get("assistant_outlinemobiles"),
                new Accessor<bool>(() => profile.OutlineMobilesNotoriety)
            ),
            Option.ComboBox(
                TazLang.Get("mog_mobilestab_highlighting_auraunderfeet"),
                new Accessor<int>(() => profile.AuraUnderFeetType),
                [
                    TazLang.Get("mog_general_auraoptdisabled"),
                    TazLang.Get("mog_general_aurooptwarmode"),
                    TazLang.Get("mog_general_auraoptctrlshift"),
                    TazLang.Get("mog_general_auraoptalways")
                ],
                search: new SearchMetadata(TazLang.Get("mog_mobilestab_highlighting_auraunderfeet"), Keywords: [TazLang.Get("mog_kw_aura")])
            )
        );
    }

    private static OptionFragment LowHealth()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_combat_lowhealth", "Low Health") },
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
                )
            ).WithSearch(new SearchMetadata(TazLang.Get("mog_tazuo_healthbarindicator"), Keywords: [TazLang.Get("mog_kw_indicator"), TazLang.Get("mog_kw_border")]))
        );
    }

    private static OptionFragment Hands()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_combat_hands", "Hands and Mounts") },
            Option.Checkbox(
                TazLang.Get("assistant_autounequipforspellcasting"),
                new Accessor<bool>(() => profile.AutoUnequipForSpellCasting),
                TazLang.Get("assistant_autounequipforspellcasting_tooltip")
            ),
            Option.Checkbox(
                TazLang.Get("assistant_autounequipforpotions"),
                new Accessor<bool>(() => profile.AutoUnequipForPotions),
                TazLang.Get("assistant_autounequipforpotions_tooltip")
            ),
            Option.Checkbox(
                TazLang.Get("mog_general_disabledismountwarmode"),
                new Accessor<bool>(() => profile.DisableDismountInWarMode),
                search: new SearchMetadata(TazLang.Get("mog_general_disabledismountwarmode"), Keywords: [TazLang.Get("mog_kw_dismount"), TazLang.Get("mog_kw_warmode")])
            )
        );
    }
}
