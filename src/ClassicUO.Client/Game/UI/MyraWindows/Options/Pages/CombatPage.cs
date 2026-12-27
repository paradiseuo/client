using System;
using ClassicUO.Common;
using ClassicUO.Configuration;
using ClassicUO.Game.Managers.EnhancedMap;
using ClassicUO.Game.Managers.Hotkeys;
using ClassicUO.Game.Managers;
using ClassicUO.Game.Scenes;
using ClassicUO.Game.UI.Gumps;
using ClassicUO.Game.UI.MyraWindows.Options.Tabs;
using ClassicUO.Game.UI.MyraWindows.Widgets.Search;
using ClassicUO.Game.UI.MyraWindows.Widgets;
using ClassicUO.Renderer;
using ClassicUO.Utility;
using Microsoft.Xna.Framework;

namespace ClassicUO.Game.UI.MyraWindows.Options.Pages;

/// <summary>Options page for attacking, highlights, damage numbers, and spells.</summary>
internal static class CombatPage
{
    /// <summary>Returns every section of the page.</summary>
    internal static IOptionSource GetContent() =>
        OptionsUi.Page(
            Attacking(),
            Highlights(),
            DamageNumbers(),
            Spells()
        );

    private static OptionFragment Attacking()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_combat_attacking", "Attacking") },
            Option.Checkbox(
                TazLang.Get("mog_combattab_combat_querybeforeattack"),
                new Accessor<bool>(() => profile.EnabledCriminalActionQuery),
                search: new SearchMetadata(TazLang.Get("mog_combattab_combat_querybeforeattack"), Keywords: [TazLang.Get("mog_kw_criminal"), TazLang.Get("mog_kw_query")])
            ),
            Option.Checkbox(
                TazLang.Get("mog_combattab_combat_querybeforebeneficial"),
                new Accessor<bool>(() => profile.EnabledBeneficialCriminalActionQuery),
                search: new SearchMetadata(TazLang.Get("mog_combattab_combat_querybeforebeneficial"), Keywords: [TazLang.Get("mog_kw_beneficial"), TazLang.Get("mog_kw_criminal"), TazLang.Get("mog_kw_query")])
            ),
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
                TazLang.Get("mog_videotab_misc_targetaura"),
                new Accessor<bool>(() => profile.AuraOnMouse),
                search: new SearchMetadata(TazLang.Get("mog_videotab_misc_targetaura"), Keywords: [TazLang.Get("mog_kw_target"), TazLang.Get("mog_kw_aura")])
            ),
            Option.Checkbox(
                TazLang.Get("mog_combattab_combat_enabledpscounter"),
                new Accessor<bool>(() => profile.ShowDPS),
                search: new SearchMetadata(TazLang.Get("mog_combattab_combat_enabledpscounter"), Keywords: [TazLang.Get("mog_kw_dps"), TazLang.Get("mog_kw_damage")])
            ),
            Option.Checkbox(
                TazLang.Get("mog_general_ignorestaminacheck"),
                new Accessor<bool>(() => profile.IgnoreStaminaCheck),
                search: new SearchMetadata(TazLang.Get("mog_general_ignorestaminacheck"), Keywords: [TazLang.Get("mog_kw_stamina"), TazLang.Get("mog_kw_disable")])
            ),
            Option.Checkbox(
                TazLang.Get("mog_general_disabledismountwarmode"),
                new Accessor<bool>(() => profile.DisableDismountInWarMode),
                search: new SearchMetadata(TazLang.Get("mog_general_disabledismountwarmode"), Keywords: [TazLang.Get("mog_kw_dismount"), TazLang.Get("mog_kw_warmode")])
            ),
            Option.Slider(
                TazLang.Get("mog_general_mountdistance"),
                0,
                10,
                new Accessor<int>(() => profile.MountDistance),
                labelOnLeft: true,
                search: new SearchMetadata(TazLang.Get("mog_general_mountdistance"), Keywords: [TazLang.Get("mog_kw_mount"), TazLang.Get("mog_kw_distance")])
            )
        );
    }

    private static OptionFragment Highlights()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_combat_highlights", "Highlights") },
            OptionsUi.CheckBoxGroup(
                new PropertyBinder(new Accessor<bool>(() => profile.HighlightMobilesByPoisoned), TazLang.Get("mog_mobilestab_highlighting_highlightpoisoned")),
                Option.HuePicker(
                    TazLang.Get("mog_general_poisonhighlightcolor"),
                    new Accessor<ushort>(() => profile.PoisonHue, h => profile.PoisonHue = h),
                    new SearchMetadata(TazLang.Get("mog_general_poisonhighlightcolor"), Keywords: [TazLang.Get("mog_kw_poison"), TazLang.Get("mog_kw_hue")])
                )
            ).WithSearch(new SearchMetadata(Keywords: [TazLang.Get("mog_kw_highlight"), TazLang.Get("mog_kw_poison")])),
            OptionsUi.CheckBoxGroup(
                new PropertyBinder(new Accessor<bool>(() => profile.HighlightMobilesByParalize), TazLang.Get("mog_mobilestab_highlighting_highlightpara")),
                Option.HuePicker(
                    TazLang.Get("mog_general_parahighlightcolor"),
                    new Accessor<ushort>(() => profile.ParalyzedHue, h => profile.ParalyzedHue = h),
                    new SearchMetadata(TazLang.Get("mog_general_parahighlightcolor"), Keywords: [TazLang.Get("mog_kw_paralyze"), TazLang.Get("mog_kw_hue")])
                )
            ).WithSearch(new SearchMetadata(Keywords: [TazLang.Get("mog_kw_highlight"), TazLang.Get("mog_kw_paralyze")])),
            OptionsUi.CheckBoxGroup(
                new PropertyBinder(new Accessor<bool>(() => profile.HighlightMobilesByInvul), TazLang.Get("mog_mobilestab_highlighting_highlightinvul")),
                Option.HuePicker(
                    TazLang.Get("mog_general_invulhighlightcolor"),
                    new Accessor<ushort>(() => profile.InvulnerableHue, h => profile.InvulnerableHue = h),
                    new SearchMetadata(TazLang.Get("mog_general_invulhighlightcolor"), Keywords: [TazLang.Get("mog_kw_invulnerable"), TazLang.Get("mog_kw_hue")])
                )
            ).WithSearch(new SearchMetadata(Keywords: [TazLang.Get("mog_kw_highlight"), TazLang.Get("mog_kw_invulnerable")])),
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
            ),
            OptionsUi.CheckBoxGroup(
                new PropertyBinder(new Accessor<bool>(() => profile.PartyAura), TazLang.Get("mog_mobilestab_highlighting_auraforparty")),
                Option.HuePicker(
                    TazLang.Get("mog_general_aurapartycolor"),
                    new Accessor<ushort>(() => profile.PartyAuraHue, h => profile.PartyAuraHue = h),
                    new SearchMetadata(TazLang.Get("mog_general_aurapartycolor"), Keywords: [TazLang.Get("mog_kw_aura"), TazLang.Get("mog_kw_party"), TazLang.Get("mog_kw_hue")])
                )
            ).WithSearch(new SearchMetadata(Keywords: [TazLang.Get("mog_kw_aura"), TazLang.Get("mog_kw_party")]))
        );
    }

    private static OptionFragment DamageNumbers()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
                new VisualContainerProps { LabelText = TazLang.Get("mog_kw_damage"), LabelTooltip = TazLang.Get("mog_mobilestab_hues_damagehuestooltip") },
                Option.HuePicker(
                    TazLang.Get("mog_tazuo_damagetoself"),
                    new Accessor<ushort>(() => profile.DamageHueSelf),
                    new SearchMetadata(TazLang.Get("mog_tazuo_damagetoself"), Keywords: [TazLang.Get("mog_kw_self")])
                ),
                Option.HuePicker(
                    TazLang.Get("mog_tazuo_damagetoothers"),
                    new Accessor<ushort>(() => profile.DamageHueOther),
                    new SearchMetadata(TazLang.Get("mog_tazuo_damagetoothers"), Keywords: [TazLang.Get("mog_kw_other")])
                ),
                Option.HuePicker(
                    TazLang.Get("mog_tazuo_damagetopets"),
                    new Accessor<ushort>(() => profile.DamageHuePet),
                    new SearchMetadata(TazLang.Get("mog_tazuo_damagetopets"), Keywords: [TazLang.Get("mog_kw_pet")])
                ),
                Option.HuePicker(
                    TazLang.Get("mog_tazuo_damagetoallies"),
                    new Accessor<ushort>(() => profile.DamageHueAlly),
                    new SearchMetadata(TazLang.Get("mog_tazuo_damagetoallies"), Keywords: [TazLang.Get("mog_kw_ally")])
                ),
                Option.HuePicker(
                    TazLang.Get("mog_tazuo_damagetolastattack"),
                    new Accessor<ushort>(() => profile.DamageHueLastAttck),
                    new SearchMetadata(TazLang.Get("mog_tazuo_damagetolastattack"), Keywords: [TazLang.Get("mog_kw_last"), TazLang.Get("mog_kw_attack")])
                )
            ).AsSearchGroup()
            .WithSearch(new SearchMetadata(Keywords: [TazLang.Get("mog_kw_damage")]));
    }

    private static OptionFragment Spells() =>
        OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_combat_spells", "Spells") },
            SpellsTab.GetContent()
        );
}
