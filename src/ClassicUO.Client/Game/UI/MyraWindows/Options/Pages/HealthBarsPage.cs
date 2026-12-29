using ClassicUO.Common;
using ClassicUO.Common.Enums;
using ClassicUO.Configuration;
using ClassicUO.Game.UI.MyraWindows.Widgets;

namespace ClassicUO.Game.UI.MyraWindows.Options.Pages;

/// <summary>Options: health bars on screen and under creatures.</summary>
internal static class HealthBarsPage
{
    /// <summary>Returns every section of the page.</summary>
    internal static IOptionSource GetContent() =>
        OptionsUi.Page(
            Bars(),
            HealAndCure(),
            Dragging(),
            HealthLine()
        );

    private static OptionFragment Bars()
    {
        Profile profile = ProfileManager.CurrentProfile;
        string openLabel = TazLang.Get("mog_tazuo_automaticallyopenhealthbarsforlastattack");

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_healthbars_bars", "Health Bars") },
            Option.Checkbox(
                TazLang.Get("mog_general_modernhealthbars"),
                new Accessor<bool>(() => profile.CustomBarsToggled),
                search: new SearchMetadata(TazLang.Get("mog_general_modernhealthbars"), Keywords: [TazLang.Get("mog_kw_modern")])
            ),
            Option.ComboBox(TazLang.Get("mog_general_closehpgumpswhen"), new Accessor<int>(() => profile.CloseHealthBarType), [
                    TazLang.Get("mog_general_closehpoptdisable"), TazLang.Get("mog_general_closehpoptoor"),
                    TazLang.Get("mog_general_closehpoptdead"), TazLang.Get("mog_general_closehpoptboth")
                ],
                search: new SearchMetadata(TazLang.Get("mog_general_closehpgumpswhen"), Keywords: [TazLang.Get("mog_kw_close")])
            ),
            Option.Checkbox(
                openLabel,
                new Accessor<bool>(() => profile.OpenHealthBarForLastAttack),
                search: new SearchMetadata(openLabel, Keywords: [TazLang.Get("mog_kw_last"), TazLang.Get("mog_kw_attack")])
            )
        );
    }

    private static OptionFragment HealAndCure()
    {
        Profile profile = ProfileManager.CurrentProfile;
        string healCureAllLabel = TazLang.Get("healthbar_healcureall", "Show heal/cure buttons on all health bars (except invulnerable)");
        string healCurePetsLabel = TazLang.Get("healthbar_healcurepets", "Show heal/cure buttons on pet health bars");
        string quickHealActionLabel = TazLang.Get("healthbar_quickhealaction", "Quick heal action");
        string quickCureActionLabel = TazLang.Get("healthbar_quickcureaction", "Quick cure action");

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_healthbars_healandcure", "Heal and Cure Buttons") },
            Option.Checkbox(
                healCureAllLabel,
                new Accessor<bool>(() => profile.ShowHealCureButtonsAllHealthbars),
                search: new SearchMetadata(healCureAllLabel, Keywords: [TazLang.Get("mog_kw_healthbar"), TazLang.Get("mog_kw_heal")])
            ),
            Option.Checkbox(
                healCurePetsLabel,
                new Accessor<bool>(() => profile.ShowHealCureButtonsPets),
                search: new SearchMetadata(healCurePetsLabel, Keywords: [TazLang.Get("mog_kw_healthbar"), TazLang.Get("mog_kw_heal")])
            ),
            Option.LComboBox(
                quickHealActionLabel,
                new Accessor<HealthBarQuickAction>(() => profile.QuickHealAction),
                "healthbar_quickaction_",
                search: new SearchMetadata(quickHealActionLabel, Keywords: [TazLang.Get("mog_kw_healthbar"), TazLang.Get("mog_kw_heal")])
            ),
            Option.LComboBox(
                quickCureActionLabel,
                new Accessor<HealthBarQuickAction>(() => profile.QuickCureAction),
                "healthbar_quickaction_",
                search: new SearchMetadata(quickCureActionLabel, Keywords: [TazLang.Get("mog_kw_healthbar"), TazLang.Get("mog_kw_cure")])
            )
        );
    }

    private static OptionFragment Dragging()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_healthbars_dragging", "Dragging") },
            OptionsUi.CheckBoxGroup(
                new PropertyBinder(new Accessor<bool>(() => profile.EnableDragSelect), TazLang.Get("mog_general_dragselecthp")),
                Option.Checkbox(
                    TazLang.Get("mog_general_draganchored"),
                    new Accessor<bool>(() => profile.DragSelectAsAnchor),
                    search: new SearchMetadata(TazLang.Get("mog_general_draganchored"), Keywords: [TazLang.Get("mog_kw_drag"), TazLang.Get("mog_kw_select")])
                ),
                Option.ComboBox(
                    TazLang.Get("mog_general_dragkeymod"),
                    new Accessor<int>(() => profile.DragSelectModifierKey),
                    [
                        TazLang.Get("mog_general_sharednone"),
                        TazLang.Get("mog_general_sharedctrl"),
                        TazLang.Get("mog_general_sharedshift"),
                        TazLang.Get("mog_general_sharedalt")
                    ],
                    search: new SearchMetadata(TazLang.Get("mog_general_dragkeymod"), Keywords: [TazLang.Get("mog_kw_drag"), TazLang.Get("mog_kw_modifier")])
                )
            ).WithSearch(new SearchMetadata(TazLang.Get("mog_general_dragselecthp"), Keywords: [TazLang.Get("mog_kw_drag"), TazLang.Get("mog_kw_select")]))
        );
    }

    private static OptionFragment HealthLine()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_healthbars_healthline", "Under Creatures") },
            OptionsUi.CheckBoxGroup(
                new PropertyBinder(new Accessor<bool>(() => profile.ShowMobilesHP), TazLang.Get("mog_mobilestab_highlighting_showmobilehp")),
                Option.ComboBox(
                    TazLang.Get("mog_mobilestab_highlighting_mobilehptype"),
                    new Accessor<int>(() => profile.MobileHPType),
                    [TazLang.Get("mog_general_hptypeperc"), TazLang.Get("mog_general_hptypebar"), TazLang.Get("mog_general_hptypenboth")],
                    search: new SearchMetadata(TazLang.Get("mog_mobilestab_highlighting_mobilehptype"), Keywords: [TazLang.Get("mog_kw_hp"), TazLang.Get("mog_kw_health"), TazLang.Get("mog_kw_type")])
                ),
                Option.ComboBox(
                    TazLang.Get("mog_mobilestab_highlighting_hpshowwhen"),
                    new Accessor<int>(() => profile.MobileHPShowWhen),
                    [TazLang.Get("mog_general_hpshowwhen_always"), TazLang.Get("mog_general_hpshowwhen_less100"), TazLang.Get("mog_general_hpshowwhen_smart")],
                    search: new SearchMetadata(TazLang.Get("mog_mobilestab_highlighting_hpshowwhen"), Keywords: [TazLang.Get("mog_kw_hp"), TazLang.Get("mog_kw_health"), TazLang.Get("mog_kw_show")])
                )
            ).WithSearch(new SearchMetadata(Keywords: [TazLang.Get("mog_kw_hp"), TazLang.Get("mog_kw_health")]))
        );
    }
}
