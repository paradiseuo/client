using System;
using ClassicUO.Common;
using ClassicUO.Configuration;
using ClassicUO.Game.Managers;
using ClassicUO.Game.Managers.EnhancedMap;
using ClassicUO.Game.Processes;
using ClassicUO.Game.UI.Controls;
using ClassicUO.Game.UI.Gumps;
using ClassicUO.Game.UI.Gumps.GridContainers;
using ClassicUO.Game.UI.MyraWindows.Options.Tabs;
using ClassicUO.Game.UI.MyraWindows.Options.Tabs.VisualEffects;
using ClassicUO.Game.UI.MyraWindows.Widgets;
using ClassicUO.Game.UI.MyraWindows.Widgets.Assistant;
using ClassicUO.Game.UI.MyraWindows.Widgets.Assistant.Filters;
using ClassicUO.Game.UI.MyraWindows.Widgets.Assistant.Skills;
using ClassicUO.Game.UI.MyraWindows.Widgets.Search;
using Microsoft.Xna.Framework;

namespace ClassicUO.Game.UI.MyraWindows.Options.Pages;

/// <summary>Settings that every player has the default of, from the pages as they were on 2026-12-29.</summary>
internal static partial class HiddenOptions
{
    /// <summary>Returns the settings hidden when the pages became many small tabs.</summary>
    private static OptionFragment Locked() =>
        OptionsUi.Page(
            AdvancedSearchResults(),
            AdvancedOther(),
            AdvancedPlayerPosition(),
            ChatOtherChat(),
            CombatAttacking(),
            CombatHighlights(),
            CombatDamageNumbers(),
            ContainersOpeningCorpses(),
            ContainersGrid(),
            ContainersGridLook(),
            ContainersGridHighlights(),
            ContainersGridBands(),
            ContainersOriginalContainers(),
            ControlsRunning(),
            ControlsFollowing(),
            ControlsKeys(),
            ControlsMouse(),
            ControlsBuiltInKeys(),
            DisplayFrameRate(),
            DisplayGameWindow(),
            DisplayLightAndWeather(),
            DisplayScenery(),
            DisplayHouses(),
            DisplayCharacters(),
            DisplayDying(),
            GeneralSound(),
            GeneralMovement(),
            HealthBarsLowHealth(),
            HealthBarsNameColors(),
            HealthBarsEnemies(),
            WindowsGameWindows(),
            WindowsModernPaperdollLook(),
            WindowsSkillAndStatMessages(),
            WindowsJournal(),
            WindowsSwapOnDrop(),
            HealthBarsMain(),
            HealthBarsHealthBars(),
            HealthBarsLastAttack(),
            HealthBarsDrag(),
            NameplatesLeftSide(),
            NameplatesRightSide(),
            SpeechContent(),
            SpeechDelay(),
            SpeechActivation(),
            SpeechOverheadDisplay(),
            Spells(),
            Editors()
        );

    private static OptionFragment AdvancedSearchResults()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_locked_advancedsearchresults", "Advanced Search Results") },
            OptionsUi.VisualContainer(
                new VisualContainerProps { LabelText = TazLang.Get("optsearch_section_label") },
                Option.LComboBox(
                    TazLang.Get("optsearch_inline_label"),
                    new Accessor<SearchInlineMode>(
                        () => profile.OptionsSearchInlineMode,
                        mode =>
                        {
                            profile.OptionsSearchInlineMode = mode;
                            // Results already on screen won't re-measure on their own. Deferred
                            // because this combo can be one of them: re-presenting the list from
                            // inside SelectedIndexChanged would destroy the widget dispatching it,
                            // while the desktop still holds its open dropdown.
                            UIManager.ForEach<OptionsWindow>(window => window.Defer(window.RefreshInlinePresentation));
                        }
                    ),
                    optionLocalizationPrefix: "optsearch_inline_",
                    tooltip: TazLang.Get("optsearch_inline_tooltip"),
                    search: new SearchMetadata(TazLang.Get("optsearch_inline_label"), Keywords: [TazLang.Get("optsearch_kw_search")])
                ),
                Option.Checkbox(
                    TazLang.Get("optsearch_attribution_label"),
                    new Accessor<bool>(
                        () => profile.OptionsSearchShowAttribution,
                        show =>
                        {
                            profile.OptionsSearchShowAttribution = show;

                            // Each result row reads attribution once, when it is built, so the rows
                            // on screen have to be rebuilt. Deferred because this checkbox can be
                            // one of them: rebuilding the list from inside its own click handler
                            // would destroy the widget currently dispatching the event.
                            UIManager.ForEach<OptionsWindow>(window => window.Defer(window.RefreshSearchResults));
                        }
                    ),
                    tooltip: TazLang.Get("optsearch_attribution_tooltip"),
                    search: new SearchMetadata(TazLang.Get("optsearch_attribution_label"), Keywords: [TazLang.Get("optsearch_kw_search")])
                )
            ).WithSearch(
                new SearchMetadata(TazLang.Get("optsearch_section_label"), Keywords: [TazLang.Get("optsearch_kw_search")])
            )
        );
    }

    private static OptionFragment AdvancedOther()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_locked_advancedother", "Advanced Other") },
            Option.Checkbox(
                TazLang.Get("mog_general_hidescreenshotmessage"),
                new Accessor<bool>(() => profile.HideScreenshotStoredInMessage),
                search: new SearchMetadata(TazLang.Get("mog_general_hidescreenshotmessage"), Keywords: [TazLang.Get("mog_misctab_labelscreenshot")])
            ),
            Option.Checkbox(
                TazLang.Get("mog_general_outrangecolor"),
                new Accessor<bool>(() => profile.NoColorObjectsOutOfRange),
                search: new SearchMetadata(TazLang.Get("mog_general_outrangecolor"), Keywords: [TazLang.Get("mog_kw_range"), TazLang.Get("mog_kw_color")])
            ),
            Option.Button(
                TazLang.Get("enhancedmap_open_settings", "EnhancedMap settings"),
                EnhancedMapManager.OpenSettingsWindow,
                new SearchMetadata(
                    TazLang.Get("enhancedmap_settings_title", "EnhancedMap"),
                    Keywords: [TazLang.Get("mog_kw_misc"), "enhancedmap", "map", "shared", "tracker"]
                )
            )
        );
    }

    private static OptionFragment AdvancedPlayerPosition()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_locked_advancedplayerposition", "Advanced Player Position") },
            OptionsUi.VisualContainer(
                new VisualContainerProps { LabelText = TazLang.Get("mog_videotab_misc_perspective") },
                Option.Slider(
                    TazLang.Get("mog_videotab_misc_playerpositionoffsetx"),
                    -20,
                    20,
                    new Accessor<float>(() => profile.PlayerOffset.X, newValue =>
                    {
                        profile.PlayerOffset = new Point((int)newValue, profile.PlayerOffset.Y);
                    }),
                    true,
                    search: new SearchMetadata(TazLang.Get("mog_videotab_misc_playerpositionoffsetx"), Keywords: [TazLang.Get("mog_kw_x")])
                ),
                Option.Slider(
                    TazLang.Get("mog_videotab_misc_playerpositionoffsety"),
                    -20,
                    20,
                    new Accessor<float>(() => profile.PlayerOffset.Y, newValue =>
                    {
                        profile.PlayerOffset = new Point(profile.PlayerOffset.X, (int)newValue);
                    }),
                    true,
                    search: new SearchMetadata(TazLang.Get("mog_videotab_misc_playerpositionoffsety"), Keywords: [TazLang.Get("mog_kw_y")])
                )
            )
        );
    }

    private static OptionFragment ChatOtherChat()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_locked_chatotherchat", "Chat Other Chat") },
            Option.Checkbox(
                TazLang.Get("mog_general_textfade"),
                new Accessor<bool>(() => profile.TextFading),
                search: new SearchMetadata(TazLang.Get("mog_general_textfade"), Keywords: [TazLang.Get("mog_kw_fade"), TazLang.Get("mog_kw_text")])
            )
        );
    }

    private static OptionFragment CombatAttacking()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_locked_combatattacking", "Combat Attacking") },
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
                TazLang.Get("mog_videotab_misc_targetaura"),
                new Accessor<bool>(() => profile.AuraOnMouse),
                search: new SearchMetadata(TazLang.Get("mog_videotab_misc_targetaura"), Keywords: [TazLang.Get("mog_kw_target"), TazLang.Get("mog_kw_aura")])
            ),
            Option.Checkbox(
                TazLang.Get("mog_general_ignorestaminacheck"),
                new Accessor<bool>(() => profile.IgnoreStaminaCheck),
                search: new SearchMetadata(TazLang.Get("mog_general_ignorestaminacheck"), Keywords: [TazLang.Get("mog_kw_stamina"), TazLang.Get("mog_kw_disable")])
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

    private static OptionFragment CombatHighlights()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_locked_combathighlights", "Combat Highlights") },
            Option.HuePicker(
                TazLang.Get("mog_general_poisonhighlightcolor"),
                new Accessor<ushort>(() => profile.PoisonHue, h => profile.PoisonHue = h),
                new SearchMetadata(TazLang.Get("mog_general_poisonhighlightcolor"), Keywords: [TazLang.Get("mog_kw_poison"), TazLang.Get("mog_kw_hue")])
            ),
            Option.HuePicker(
                TazLang.Get("mog_general_parahighlightcolor"),
                new Accessor<ushort>(() => profile.ParalyzedHue, h => profile.ParalyzedHue = h),
                new SearchMetadata(TazLang.Get("mog_general_parahighlightcolor"), Keywords: [TazLang.Get("mog_kw_paralyze"), TazLang.Get("mog_kw_hue")])
            ),
            OptionsUi.CheckBoxGroup(
                new PropertyBinder(new Accessor<bool>(() => profile.HighlightMobilesByInvul), TazLang.Get("mog_mobilestab_highlighting_highlightinvul")),
                Option.HuePicker(
                    TazLang.Get("mog_general_invulhighlightcolor"),
                    new Accessor<ushort>(() => profile.InvulnerableHue, h => profile.InvulnerableHue = h),
                    new SearchMetadata(TazLang.Get("mog_general_invulhighlightcolor"), Keywords: [TazLang.Get("mog_kw_invulnerable"), TazLang.Get("mog_kw_hue")])
                )
            ).WithSearch(new SearchMetadata(Keywords: [TazLang.Get("mog_kw_highlight"), TazLang.Get("mog_kw_invulnerable")])),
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

    private static OptionFragment CombatDamageNumbers()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_locked_combatdamagenumbers", "Combat Damage Numbers") },
            OptionsUi.VisualContainer(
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
            .WithSearch(new SearchMetadata(Keywords: [TazLang.Get("mog_kw_damage")]))
        );
    }

    private static OptionFragment ContainersOpeningCorpses()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_locked_containersopeningcorpses", "Containers Opening Corpses") },
            Option.Slider(
                TazLang.Get("mog_general_corpseopendistance"),
                0,
                5,
                new Accessor<float>(() => profile.AutoOpenCorpseRange, f => profile.AutoOpenCorpseRange = (int)f),
                search: new SearchMetadata(TazLang.Get("mog_general_corpseopendistance"),
                    Keywords: [TazLang.Get("mog_kw_corpse"), TazLang.Get("mog_kw_distance")])
            ),
            Option.ComboBox(
                TazLang.Get("mog_general_corpseopenoptions"),
                new Accessor<int>(() => profile.CorpseOpenOptions),
                [
                    TazLang.Get("mog_general_corpseoptnone"), TazLang.Get("mog_general_corpseoptnottarg"), TazLang.Get("mog_general_corpseoptnothiding"),
                    TazLang.Get("mog_general_corpseoptboth")
                ],
                search: new SearchMetadata(TazLang.Get("mog_general_corpseopenoptions"), Keywords: [TazLang.Get("mog_kw_corpse"), TazLang.Get("mog_kw_type")])
            ),
            Option.Checkbox(
                TazLang.Get("mog_mobilestab_misc_donotreopencorpses"),
                new Accessor<bool>(() => ProfileManager.ServerSettings.DoNotReopenCorpses),
                search: new SearchMetadata(TazLang.Get("mog_mobilestab_misc_donotreopencorpses"), Keywords: [TazLang.Get("mog_kw_corpse"), TazLang.Get("mog_kw_reopen"), TazLang.Get("mog_kw_open")])
            )
        );
    }

    private static OptionFragment ContainersGrid()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_locked_containersgrid", "Containers Grid") },
            Option.Checkbox(
                TazLang.Get("mog_tazuo_gridcontainersdefaulttooldstyleview"),
                new Accessor<bool>(() => profile.GridContainersDefaultToOldStyleView),
                search: new SearchMetadata(TazLang.Get("mog_tazuo_gridcontainersdefaulttooldstyleview"), Keywords: [TazLang.Get("mog_kw_old"), TazLang.Get("mog_kw_style"), TazLang.Get("mog_kw_view")])
            ),
            Option.Checkbox(
                TazLang.Get("mog_tazuo_makeanchorable"),
                new Accessor<bool>(
                    () => profile.EnableGridContainerAnchor,
                    b =>
                    {
                        profile.EnableGridContainerAnchor = b;
                        GridContainer.UpdateAllGridContainers();
                    }
                ),
                TazLang.Get("mog_tazuo_tooltipgridanchor"),
                search: new SearchMetadata(TazLang.Get("mog_tazuo_makeanchorable"), Keywords: [TazLang.Get("mog_kw_anchor")])
            ),
            Option.Checkbox(
                TazLang.Get("mog_tazuo_griddisabletargeting"),
                new Accessor<bool>(() => profile.DisableTargetingGridContainers),
                search: new SearchMetadata(TazLang.Get("mog_tazuo_griddisabletargeting"), Keywords: [TazLang.Get("mog_kw_targeting"), TazLang.Get("mog_kw_disable")])
            )
        );
    }

    private static OptionFragment ContainersGridLook()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_locked_containersgridlook", "Containers Grid Look") },
            Option.ComboBox(
                TazLang.Get("mog_tazuo_containerstyle"),
                new Accessor<int>(
                    () => profile.Grid_BorderStyle,
                    i =>
                    {
                        profile.Grid_BorderStyle = i;
                        GridContainer.UpdateAllGridContainers();
                    }
                ),
                Enum.GetNames<BorderStyle>(),
                search: new SearchMetadata(TazLang.Get("mog_tazuo_containerstyle"), Keywords: [TazLang.Get("mog_kw_style"), TazLang.Get("mog_kw_border")])
            ),
            Option.Checkbox(
                TazLang.Get("mog_tazuo_alsoscaleitems"),
                new Accessor<bool>(() => profile.GridContainerScaleItems),
                search: new SearchMetadata(TazLang.Get("mog_tazuo_alsoscaleitems"), Keywords: [TazLang.Get("mog_kw_scale"), TazLang.Get("mog_kw_item")])
            ),
            Option.LComboBox(
                TazLang.Get("mog_tazuo_lowcontrasthighlightstyle"),
                new Accessor<LowContrastHighlightStyle>(
                    () => (LowContrastHighlightStyle)profile.GridHighlightLowContrastItemsStyle,
                    newValue => profile.GridHighlightLowContrastItemsStyle = (int)newValue
                ),
                search: new SearchMetadata(TazLang.Get("mog_tazuo_lowcontrasthighlightstyle"), Keywords: [TazLang.Get("mog_kw_style")])
            ),
            Option.Slider(
                TazLang.Get("mog_tazuo_minimumitemcontrast"),
                (byte)1,
                (byte)10,
                new Accessor<byte>(() => profile.GridHighlightLowContrastMinimum, value => profile.GridHighlightLowContrastMinimum = value),
                search: new SearchMetadata(TazLang.Get("mog_tazuo_minimumitemcontrast"), Keywords: [TazLang.Get("mog_kw_low"), TazLang.Get("mog_kw_contrast"), TazLang.Get("mog_kw_item")])
            ),
            Option.Slider(
                TazLang.Get("mog_tazuo_griditemborderopacity"),
                0,
                100,
                new Accessor<float>(() => profile.GridBorderAlpha, f =>
                {
                    profile.GridBorderAlpha = (byte)f;
                    GridItem.StaticGridContainerSettingUpdated();
                }),
                search: new SearchMetadata(TazLang.Get("mog_tazuo_griditemborderopacity"), Keywords: [TazLang.Get("mog_kw_border"), TazLang.Get("mog_kw_opacity")])
            ),
            Option.HuePicker(
                TazLang.Get("mog_tazuo_bordercolor"),
                new Accessor<ushort>(() => profile.GridBorderHue, h =>
                {
                    profile.GridBorderHue = h;
                    GridItem.StaticGridContainerSettingUpdated();
                }),
                search: new SearchMetadata(TazLang.Get("mog_tazuo_bordercolor"), Keywords: [TazLang.Get("mog_kw_border"), TazLang.Get("mog_kw_color")])
            ),
            Option.HuePicker(
                TazLang.Get("mog_tazuo_backgroundcolor"),
                new Accessor<ushort>(
                    () => profile.AltGridContainerBackgroundHue,
                    h =>
                    {
                        profile.AltGridContainerBackgroundHue = h;
                        GridContainer.UpdateAllGridContainers();
                    }
                ),
                new SearchMetadata(TazLang.Get("mog_tazuo_backgroundcolor"), Keywords: [TazLang.Get("mog_kw_background"), TazLang.Get("mog_kw_color")])
            ),
            Option.Checkbox(
                TazLang.Get("mog_tazuo_hideborders"),
                new Accessor<bool>(
                    () => profile.Grid_HideBorder,
                    b =>
                    {
                        profile.Grid_HideBorder = b;
                        GridContainer.UpdateAllGridContainers();
                    }
                ),
                search: new SearchMetadata(TazLang.Get("mog_tazuo_hideborders"), Keywords: [TazLang.Get("mog_kw_hide"), TazLang.Get("mog_kw_border")])
            )
        );
    }

    private static OptionFragment ContainersGridHighlights()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_locked_containersgridhighlights", "Containers Grid Highlights") },
            Option.Slider(
                TazLang.Get("mog_tazuo_gridhighlightsize"),
                1,
                5,
                new Accessor<int>(() => profile.GridHighlightSize),
                search: new SearchMetadata(TazLang.Get("mog_tazuo_gridhighlightsize"), Keywords: [TazLang.Get("mog_kw_highlight"), TazLang.Get("mog_kw_size")])
            ),
            Option.Checkbox(
                TazLang.Get("mog_tazuo_gridhighlightproperties"),
                new Accessor<bool>(() => profile.GridHighlightProperties),
                search: new SearchMetadata(TazLang.Get("mog_tazuo_gridhighlightproperties"), Keywords: [TazLang.Get("mog_kw_highlight"), TazLang.Get("mog_kw_property")])
            ),
            Option.Checkbox(
                TazLang.Get("mog_tazuo_gridhighlightshowrulename"),
                new Accessor<bool>(() => profile.GridHighlightShowRuleName),
                search: new SearchMetadata(TazLang.Get("mog_tazuo_gridhighlightshowrulename"), Keywords: [TazLang.Get("mog_kw_highlight"), TazLang.Get("mog_kw_rule"), TazLang.Get("mog_kw_name")])
            )
        );
    }

    private static OptionFragment ContainersGridBands()
    {
        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_locked_containersgridbands", "Containers Grid Bands") },
            OptionsUi.VisualContainer(
                new VisualContainerProps { LabelText = TazLang.Get("gridbands_section", "Grid Container Bands") },
                Option.Button(
                    TazLang.Get("gridbands_configure", "Configure bands"),
                    () => GridContainerBandsMenu.Open(World.Instance),
                    search: new SearchMetadata(TazLang.Get("gridbands_configure", "Configure bands"), Keywords: [TazLang.Get("mog_kw_grid"), TazLang.Get("gridbands_kw", "bands")])
                )
            )
        );
    }

    private static OptionFragment ContainersOriginalContainers()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_locked_containersoriginalcontainers", "Containers Original Containers") },
            Option.Checkbox(
                TazLang.Get("mog_containers_doubleclicktolootitemsinsidecontainers"),
                new Accessor<bool>(() => profile.DoubleClickToLootInsideContainers),
                search: new SearchMetadata(TazLang.Get("mog_containers_doubleclicktolootitemsinsidecontainers"), Keywords: [TazLang.Get("mog_kw_double"), TazLang.Get("mog_kw_click"), TazLang.Get("mog_kw_loot")])
            ),
            Option.Checkbox(
                TazLang.Get("mog_containers_relativedraganddropitemsincontainers"),
                new Accessor<bool>(() => profile.RelativeDragAndDropItems),
                search: new SearchMetadata(TazLang.Get("mog_containers_relativedraganddropitemsincontainers"), Keywords: [TazLang.Get("mog_kw_relative"), TazLang.Get("mog_kw_drag"), TazLang.Get("mog_kw_drop")])
            ),
            Option.Checkbox(
                TazLang.Get("mog_containers_recolorcontainergumpbywithcontainerhue"),
                new Accessor<bool>(() => profile.HueContainerGumps),
                search: new SearchMetadata(TazLang.Get("mog_containers_recolorcontainergumpbywithcontainerhue"), Keywords: [TazLang.Get("mog_kw_recolor"), TazLang.Get("mog_kw_hue")])
            ),
            OptionsUi.CheckBoxGroup(
                new PropertyBinder(new Accessor<bool>(() => profile.OverrideContainerLocation), TazLang.Get("mog_containers_overridecontainergumplocations")),
                Option.ComboBox(
                    TazLang.Get("mog_containers_overrideposition"),
                    new Accessor<int>(() => profile.OverrideContainerLocationSetting),
                    [
                        TazLang.Get("mog_containers_positionopt_nearcontainer"),
                        TazLang.Get("mog_containers_positionopt_topright"),
                        TazLang.Get("mog_containers_positionopt_lastdraggedposition"),
                        TazLang.Get("mog_containers_remembereachcontainer")
                    ],
                    search: new SearchMetadata(TazLang.Get("mog_containers_overrideposition"), Keywords: [TazLang.Get("mog_kw_position")])
                )
            ).WithSearch(new SearchMetadata(TazLang.Get("mog_containers_labeloriginalcontainers"), Tags: [TazLang.Get("mog_kw_container")], Keywords: [TazLang.Get("mog_kw_container"), TazLang.Get("mog_kw_override"), TazLang.Get("mog_kw_location")])),
            Option.Checkbox(
                TazLang.Get("mog_containers_alsoscaleitems"),
                new Accessor<bool>(() => profile.ScaleItemsInsideContainers),
                search: new SearchMetadata(TazLang.Get("mog_containers_alsoscaleitems"), Keywords: [TazLang.Get("mog_kw_scale"), TazLang.Get("mog_kw_item")])
            ),
            Option.ComboBox(
                TazLang.Get("mog_containers_characterbackpackstyle"),
                new Accessor<int>(() => profile.BackpackStyle),
                [
                    TazLang.Get("mog_containers_backpackopt_default"),
                    TazLang.Get("mog_containers_backpackopt_suede"),
                    TazLang.Get("mog_containers_backpackopt_polarbear"),
                    TazLang.Get("mog_containers_backpackopt_ghoulskin")
                ],
                search: new SearchMetadata(
                    TazLang.Get("mog_containers_characterbackpackstyle"),
                    Keywords: [TazLang.Get("mog_kw_container"), TazLang.Get("mog_kw_style"), TazLang.Get("mog_kw_character")]
                )
            )
        );
    }

    private static OptionFragment ControlsRunning()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_locked_controlsrunning", "Controls Running") },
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
            )
        );
    }

    private static OptionFragment ControlsFollowing()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_locked_controlsfollowing", "Controls Following") },
            Option.Checkbox(
                TazLang.Get("mog_tazuo_disableautofollow"),
                new Accessor<bool>(() => profile.DisableAutoFollowAlt),
                search: new SearchMetadata(TazLang.Get("mog_tazuo_disableautofollow"), Keywords: [TazLang.Get("mog_kw_disable"), TazLang.Get("mog_kw_alt")])
            )
        );
    }

    private static OptionFragment ControlsKeys()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_locked_controlskeys", "Controls Keys") },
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
            )
        );
    }

    private static OptionFragment ControlsMouse()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_locked_controlsmouse", "Controls Mouse") },
            OptionsUi.VisualContainer(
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
            )
        );
    }

    private static OptionFragment ControlsBuiltInKeys()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_locked_controlsbuiltinkeys", "Controls Built In Keys") },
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
                TazLang.Get("mog_misctab_experimental_disablectrlqwmessagehistory"),
                new Accessor<bool>(() => profile.DisableCtrlQWBtn),
                search: new SearchMetadata(TazLang.Get("mog_misctab_experimental_disablectrlqwmessagehistory"),
                    Keywords: [TazLang.Get("mog_kw_history"), TazLang.Get("mog_kw_message")])
            )
        );
    }

    private static OptionFragment DisplayFrameRate()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_locked_displayframerate", "Display Frame Rate") },
            Option.HuePicker(
                TazLang.Get("mog_tazuo_maingamewindowbackground"),
                new Accessor<ushort>(
                    () => profile.MainWindowBackgroundHue,
                    newValue =>
                    {
                        profile.MainWindowBackgroundHue = newValue;
                        GameController.UpdateBackgroundHueShader();
                    }
                ),
                new SearchMetadata(TazLang.Get("mog_tazuo_maingamewindowbackground"), Keywords: [TazLang.Get("mog_kw_main"), TazLang.Get("mog_kw_window"), TazLang.Get("mog_kw_background"), TazLang.Get("mog_kw_hue")])
            )
        );
    }

    private static OptionFragment DisplayGameWindow()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_locked_displaygamewindow", "Display Game Window") },
            OptionsUi.VisualContainer(
                new VisualContainerProps { LabelText = TazLang.Get("options_display_gamewindow", "Game Window") },
                Option.Checkbox(
                    TazLang.Get("mog_videotab_gamewindow_fullsizeviewport"),
                    new Accessor<bool>(() => profile.GameWindowFullSize, b =>
                    {
                        profile.GameWindowFullSize = b;
                        WorldViewportGump viewport = WorldViewportGump.Instance;
                        if (viewport == null) return;
                        if (b)
                        {
                            viewport.FillWindow();
                            profile.GameWindowPosition = new Point(0, 0);
                        }
                        else
                        {
                            viewport.ResizeGameWindow(new Point(600, 480));
                            viewport.SetGameWindowPosition(new Point(25, 25));
                            profile.GameWindowPosition = new Point(25, 25);
                        }
                        viewport.OnWindowResized();
                    }),
                    search: new SearchMetadata(TazLang.Get("mog_videotab_gamewindow_fullsizeviewport"), Keywords: [TazLang.Get("mog_kw_full"), TazLang.Get("mog_kw_size")])
                ),
                Option.Checkbox(
                    TazLang.Get("video_borderless_window", "Borderless window (no title bar)"),
                    new Accessor<bool>(
                        () => profile.BorderlessWindow,
                        newValue =>
                        {
                            profile.BorderlessWindow = newValue;
                            if (!profile.WindowBorderless)
                                Client.Game.SetWindowBordered(!newValue);
                        }
                    ),
                    search: new SearchMetadata(TazLang.Get("video_borderless_window", "Borderless window (no title bar)"), Keywords: [TazLang.Get("mog_kw_borderless"), TazLang.Get("mog_kw_window")])
                ),
                Option.Checkbox(
                    TazLang.Get("mog_videotab_gamewindow_lockviewport"),
                    new Accessor<bool>(() => profile.GameWindowLock),
                    search: new SearchMetadata(TazLang.Get("mog_videotab_gamewindow_lockviewport"), Keywords: [TazLang.Get("mog_kw_lock")])
                ),
                Option.Slider(
                    TazLang.Get("mog_videotab_gamewindow_viewportx"),
                    0,
                    ScaleHelper.LogicalWindowWidth,
                    new Accessor<float>(() => profile.GameWindowPosition.X, f =>
                    {
                        profile.GameWindowPosition = new Point((int)f, profile.GameWindowPosition.Y);
                        WorldViewportGump.Instance?.SetGameWindowPosition(profile.GameWindowPosition);
                    }),
                    search: new SearchMetadata(TazLang.Get("mog_videotab_gamewindow_viewportx"), Keywords: [TazLang.Get("mog_kw_x")])
                ),
                Option.Slider(
                    TazLang.Get("mog_videotab_gamewindow_viewporty"),
                    0,
                    ScaleHelper.LogicalWindowHeight,
                    new Accessor<float>(() => profile.GameWindowPosition.Y, f =>
                    {
                        profile.GameWindowPosition = new Point(profile.GameWindowPosition.X, (int)f);
                        WorldViewportGump.Instance?.SetGameWindowPosition(profile.GameWindowPosition);
                    }),
                    search: new SearchMetadata(TazLang.Get("mog_videotab_gamewindow_viewporty"), Keywords: [TazLang.Get("mog_kw_y")])
                ),
                Option.Slider(
                    TazLang.Get("mog_videotab_gamewindow_viewportw"),
                    0,
                    ScaleHelper.LogicalWindowWidth,
                    new Accessor<float>(() => profile.GameWindowSize.X, f =>
                    {
                        profile.GameWindowSize = new Point((int)f, profile.GameWindowSize.Y);
                        WorldViewportGump.Instance?.ResizeGameWindow(profile.GameWindowSize);
                    }),
                    search: new SearchMetadata(TazLang.Get("mog_videotab_gamewindow_viewportw"), Keywords: [TazLang.Get("mog_kw_width")])
                ),
                Option.Slider(
                    TazLang.Get("mog_videotab_gamewindow_viewporth"),
                    0,
                    ScaleHelper.LogicalWindowHeight,
                    new Accessor<float>(() => profile.GameWindowSize.Y, f =>
                    {
                        profile.GameWindowSize = new Point(profile.GameWindowSize.X, (int)f);
                        WorldViewportGump.Instance?.ResizeGameWindow(profile.GameWindowSize);
                    }),
                    search: new SearchMetadata(TazLang.Get("mog_videotab_gamewindow_viewporth"), Keywords: [TazLang.Get("mog_kw_height")])
                ),
                Option.Checkbox(
                    TazLang.Get("mog_videotab_zoom_overheadsscale"),
                    new Accessor<bool>(() => profile.OverheadsScaleWithZoom),
                    search: new SearchMetadata(TazLang.Get("mog_videotab_zoom_overheadsscale"), Keywords: [TazLang.Get("mog_kw_zoom"), TazLang.Get("mog_kw_scale")])
                )
            )
        );
    }

    private static OptionFragment DisplayLightAndWeather()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_locked_displaylightandweather", "Display Light And Weather") },
            Option.Checkbox(
                TazLang.Get("mog_videotab_lighting_coloredlight"),
                new Accessor<bool>(() => profile.UseColoredLights),
                search: new SearchMetadata(TazLang.Get("mog_videotab_lighting_coloredlight"), Keywords: [TazLang.Get("mog_kw_color"), TazLang.Get("mog_kw_light")])
            ),
            Option.Checkbox(
                TazLang.Get("mog_videotab_shadows_rocktreeshadows"),
                new Accessor<bool>(() => profile.ShadowsStatics),
                search: new SearchMetadata(TazLang.Get("mog_videotab_shadows_rocktreeshadows"), Keywords: [TazLang.Get("mog_kw_static"), TazLang.Get("mog_kw_rock"), TazLang.Get("mog_kw_tree")])
            ),
            Option.Slider(
                TazLang.Get("mog_videotab_shadows_terrainshadowlevel"),
                Constants.MIN_TERRAIN_SHADOWS_LEVEL,
                Constants.MAX_TERRAIN_SHADOWS_LEVEL,
                new Accessor<float>(() => profile.TerrainShadowsLevel, f => profile.TerrainShadowsLevel = (int)f),
                search: new SearchMetadata(TazLang.Get("mog_videotab_shadows_terrainshadowlevel"), Keywords: [TazLang.Get("mog_kw_terrain")])
            )
        );
    }

    private static OptionFragment DisplayScenery()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_locked_displayscenery", "Display Scenery") },
            Option.Checkbox(
                TazLang.Get("mog_gameplaytab_terrain_treestostumpradius"),
                new Accessor<bool>(() => profile.TreeToStumpsWithinRadius),
                search: new SearchMetadata(TazLang.Get("mog_gameplaytab_terrain_treestostumpradius"), Keywords: [TazLang.Get("mog_kw_tree"), TazLang.Get("mog_kw_stump")])
            ),
            Option.ComboBox(
                TazLang.Get("mog_general_cottype"),
                new Accessor<int>(() => ProfileManager.GlobalSettings.CircleOfTransparencyType),
                [TazLang.Get("mog_general_cottypeoptfull"), TazLang.Get("mog_general_cottypeoptgrad"), TazLang.Get("mog_general_cottypeoptmodern")],
                search: new SearchMetadata(TazLang.Get("mog_general_cottype"), Keywords: [TazLang.Get("mog_kw_cot"), TazLang.Get("mog_kw_type")])
            ),
            Option.Checkbox(
                TazLang.Get("mog_general_objfade"),
                new Accessor<bool>(() => profile.UseObjectsFading),
                search: new SearchMetadata(TazLang.Get("mog_general_objfade"), Keywords: [TazLang.Get("mog_kw_fade"), TazLang.Get("mog_kw_object")])
            ),
            Option.Checkbox(
                TazLang.Get("mog_general_showhousecontent"),
                new Accessor<bool>(() => profile.ShowHouseContent),
                TazLang.Get("mog_general_clientversionlimitedtooltip"),
                new SearchMetadata(TazLang.Get("mog_general_showhousecontent"), Keywords: [TazLang.Get("mog_kw_house"), TazLang.Get("mog_kw_content")])
            ),
            Option.Checkbox(
                TazLang.Get("mog_general_smoothboat"),
                new Accessor<bool>(() => profile.UseSmoothBoatMovement),
                TazLang.Get("mog_general_clientversionlimitedtooltip"),
                new SearchMetadata(TazLang.Get("mog_general_smoothboat"), Keywords: [TazLang.Get("mog_kw_boat"), TazLang.Get("mog_kw_smooth")])
            )
        );
    }

    private static OptionFragment DisplayHouses()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_locked_displayhouses", "Display Houses") },
            Option.Slider(
                TazLang.Get("uicommons_opacity"),
                0,
                255,
                new Accessor<float>(() => profile.ForcedHouseTransparency, newValue => { profile.ForcedHouseTransparency = (byte)newValue; }),
                search: new SearchMetadata(TazLang.Get("uicommons_opacity"), Keywords: [TazLang.Get("mog_kw_house"), TazLang.Get("mog_kw_opacity")])
            ),
            Option.HuePicker(
                TazLang.Get("uicommons_hue"),
                new Accessor<ushort>(() => profile.ForcedTransparencyHouseTileHue, h => profile.ForcedTransparencyHouseTileHue = h),
                new SearchMetadata(TazLang.Get("uicommons_hue"), Keywords: [TazLang.Get("mog_kw_house"), TazLang.Get("mog_kw_hue")])
            )
        );
    }

    private static OptionFragment DisplayCharacters()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_locked_displaycharacters", "Display Characters") },
            OptionsUi.VisualContainer(
                new VisualContainerProps { LabelText = TazLang.Get("mog_mobilestab_hues_playervisibility") },
                Option.Slider(
                    TazLang.Get("mog_tazuo_hiddenplayeropacity"),
                    0,
                    100,
                    new Accessor<byte>(() => profile.HiddenBodyAlpha),
                    search: new SearchMetadata(TazLang.Get("mog_tazuo_hiddenplayeropacity"), Keywords: [TazLang.Get("mog_kw_hidden")])
                ),
                Option.Slider(
                    TazLang.Get("mog_tazuo_regularplayeropacity"),
                    0,
                    100,
                    new Accessor<int>(() => profile.PlayerConstantAlpha),
                    search: new SearchMetadata(
                        TazLang.Get("mog_tazuo_regularplayeropacity"),
                        Keywords:
                        [
                            TazLang.Get("mog_kw_opacity"),
                            TazLang.Get("mog_kw_alpha"),
                            TazLang.Get("mog_kw_transparency"),
                            TazLang.Get("mog_kw_player")
                        ]
                    )
                ),
                Option.HuePicker(
                    TazLang.Get("mog_tazuo_hiddenplayerhue"),
                    new Accessor<ushort>(() => profile.HiddenBodyHue),
                    new SearchMetadata(TazLang.Get("mog_tazuo_hiddenplayerhue"), Keywords: [TazLang.Get("mog_kw_hue")])
                ),
                Option.Checkbox(
                    TazLang.Get("mog_tazuo_overridepartymemberhues"),
                    new Accessor<bool>(() => profile.OverridePartyAndGuildHue),
                    search: new SearchMetadata(TazLang.Get("mog_tazuo_overridepartymemberhues"), Keywords: [TazLang.Get("mog_kw_party")])
                )
            ).AsSearchGroup()
            .WithSearch(new SearchMetadata(Keywords: [TazLang.Get("mog_kw_player"), TazLang.Get("mog_kw_opacity"), TazLang.Get("mog_kw_hidden")]))
        );
    }

    private static OptionFragment DisplayDying()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_locked_displaydying", "Display Dying") },
            Option.Checkbox(
                TazLang.Get("mog_videotab_misc_enabledeathscreen"),
                new Accessor<bool>(() => profile.EnableDeathScreen),
                search: new SearchMetadata(TazLang.Get("mog_videotab_misc_enabledeathscreen"), Keywords: [TazLang.Get("mog_kw_death")])
            )
        );
    }

    private static OptionFragment GeneralSound()
    {
        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_locked_generalsound", "General Sound") },
            OptionsUi.CheckBoxGroup(
                new PropertyBinder(new Accessor<bool>(() => Settings.GlobalSettings.LoginMusic), TazLang.Get("mog_sound_loginmusic")),
                Option.Slider(
                    TazLang.Get("mog_sound_sharedvolume"),
                    0,
                    100,
                    new Accessor<int>(() => Settings.GlobalSettings.LoginMusicVolume),
                    search: new SearchMetadata(TazLang.Get("mog_sound_sharedvolume"), Keywords: [TazLang.Get("mog_kw_login"), TazLang.Get("mog_kw_volume")])
                )
            ).WithSearch(new SearchMetadata(TazLang.Get("mog_sound_loginmusic"), Keywords: [TazLang.Get("mog_kw_login"), TazLang.Get("mog_kw_music")]))
        );
    }

    private static OptionFragment GeneralMovement()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_locked_generalmovement", "General Movement") },
            Option.Checkbox(
                TazLang.Get("mog_movementtab_running_alwaysrun"),
                new Accessor<bool>(() => profile.AlwaysRun),
                search: new SearchMetadata(TazLang.Get("mog_movementtab_running_alwaysrun"), Keywords: [TazLang.Get("mog_kw_run")])
            ),
            OptionsUi.CheckBoxGroup(
                new PropertyBinder(new Accessor<bool>(() => profile.AutoOpenDoors), TazLang.Get("mog_movementtab_doors_autoopendoors")),
                Option.Checkbox(
                    TazLang.Get("mog_movementtab_doors_autoopenpathfinding"),
                    new Accessor<bool>(() => profile.SmoothDoors),
                    search: new SearchMetadata(TazLang.Get("mog_movementtab_doors_autoopenpathfinding"), Keywords: [TazLang.Get("mog_kw_door"), TazLang.Get("mog_kw_pathfinding")])
                ),
                Option.Checkbox(
                    TazLang.Get("mog_movementtab_doors_autoopenhidden"),
                    new Accessor<bool>(() => profile.AutoOpenDoorsIfHidden),
                    search: new SearchMetadata(TazLang.Get("mog_movementtab_doors_autoopenhidden"), Keywords: [TazLang.Get("mog_kw_door"), TazLang.Get("mog_kw_hidden")])
                ),
                Option.Checkbox(
                    TazLang.Get("mog_movementtab_doors_autoclosedoors"),
                    new Accessor<bool>(() => ProfileManager.GlobalSettings.AutoCloseDoors),
                    search: new SearchMetadata(TazLang.Get("mog_movementtab_doors_autoclosedoors"), Keywords: [TazLang.Get("mog_kw_door")])
                )
            ).WithSearch(new SearchMetadata(TazLang.Get("mog_movementtab_label"), Tags: [TazLang.Get("mog_kw_movement")], Keywords: [TazLang.Get("mog_kw_door")]))
        );
    }

    private static OptionFragment HealthBarsLowHealth()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_locked_healthbarslowhealth", "Health Bars Low Health") },
            Option.Slider(
                TazLang.Get("mog_tazuo_size"),
                1,
                25,
                new Accessor<float>(() => profile.HealthIndicatorWidth, f => profile.HealthIndicatorWidth = (int)f),
                search: new SearchMetadata(TazLang.Get("mog_tazuo_size"), Keywords: [TazLang.Get("mog_kw_size")])
            )
        );
    }

    private static OptionFragment HealthBarsNameColors()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_locked_healthbarsnamecolors", "Health Bars Name Colors") },
            OptionsUi.VisualContainer(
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
            ).WithSearch(new SearchMetadata(Tags: [TazLang.Get("mog_kw_mobile"), TazLang.Get("mog_kw_notoriety")]))
        );
    }

    private static OptionFragment HealthBarsEnemies()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_locked_healthbarsenemies", "Health Bars Enemies") },
            OptionsUi.VisualContainer(
                new VisualContainerProps { LabelText = TazLang.Get("options_healthbars_enemies", "Enemies") },
                Option.Checkbox(
                    TazLang.Get("mog_general_disablegrayenemies"),
                    new Accessor<bool>(() => profile.DisableGrayEnemies),
                    search: new SearchMetadata(TazLang.Get("mog_general_disablegrayenemies"), Keywords: [TazLang.Get("mog_kw_enemy"), TazLang.Get("mog_kw_disable")])
                )
            )
        );
    }

    private static OptionFragment WindowsGameWindows()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_locked_windowsgamewindows", "Windows Game Windows") },
            Option.LComboBox<StatusGumpStyle>(
                TazLang.Get("mog_gumpstab_statusgumpstyle"),
                new Accessor<StatusGumpStyle>(
                    () => profile.StatusGumpStyle,
                    v =>
                    {
                        profile.StatusGumpStyle = v;
                        StatusGumpBase.ReplaceStatusGump();
                    }
                ),
                "mog_gumpstab_statusgumpstyle_",
                search: new SearchMetadata(
                    TazLang.Get("mog_gumpstab_statusgumpstyle"),
                    Keywords: [TazLang.Get("mog_kw_status"), TazLang.Get("mog_kw_old"), TazLang.Get("mog_kw_modern"), TazLang.Get("mog_kw_vertical"), TazLang.Get("mog_kw_horizontal"), TazLang.Get("mog_kw_gump")]
                )
            ),
            Option.Checkbox(
                TazLang.Get("mog_gumpstab_partyinvitegump"),
                new Accessor<bool>(() => profile.PartyInviteGump),
                null,
                new SearchMetadata(TazLang.Get("mog_gumpstab_partyinvitegump"), Keywords: [TazLang.Get("mog_kw_party"), TazLang.Get("mog_kw_invite")])
            ),
            Option.Checkbox(
                TazLang.Get("mog_gumpstab_usemoderncolorpicker"),
                new Accessor<bool>(() => ProfileManager.GlobalSettings.UseModernColorPicker),
                null,
                new SearchMetadata(TazLang.Get("mog_gumpstab_usemoderncolorpicker"), Keywords: [TazLang.Get("mog_kw_modern"), TazLang.Get("mog_kw_color"), TazLang.Get("mog_kw_colour"), TazLang.Get("mog_kw_picker")])
            )
        );
    }

    private static OptionFragment WindowsModernPaperdollLook()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_locked_windowsmodernpaperdolllook", "Windows Modern Paperdoll Look") },
            OptionsUi.VisualContainer(
                new VisualContainerProps { LabelText = TazLang.Get("mog_tazuo_modernpaperdoll"), LabelLink = "https://tazuo.org/wiki/alternate-paperdoll/" },
                OptionsUi.CheckBoxGroup(
                    new PropertyBinder(new Accessor<bool>(() => profile.UseModernPaperdoll), TazLang.Get("mog_tazuo_enablemodernpaperdoll")),
                    Option.HuePicker(
                        TazLang.Get("mog_tazuo_paperdollhue"),
                        new Accessor<ushort>(() => profile.ModernPaperDollHue, newHue =>
                        {
                            profile.ModernPaperDollHue = newHue;
                            ModernPaperdoll.UpdateAllOptions();
                        }),
                        new SearchMetadata(TazLang.Get("mog_tazuo_paperdollhue"), Keywords: [TazLang.Get("mog_kw_hue"), TazLang.Get("mog_kw_color")])
                    ),
                    Option.HuePicker(
                        TazLang.Get("mog_tazuo_durabilitybarhue"),
                        new Accessor<ushort>(() => profile.ModernPaperDollDurabilityHue, newHue =>
                        {
                            profile.ModernPaperDollDurabilityHue = newHue;
                            ModernPaperdoll.UpdateAllOptions();
                        }),
                        new SearchMetadata(TazLang.Get("mog_tazuo_durabilitybarhue"), Keywords: [TazLang.Get("mog_kw_durability"), TazLang.Get("mog_kw_bar"), TazLang.Get("mog_kw_hue"), TazLang.Get("mog_kw_color")])
                    ),
                    Option.Slider(
                        TazLang.Get("mog_tazuo_showdurabilitybarbelow"),
                        1,
                        100,
                        new Accessor<float>(() => profile.ModernPaperDoll_DurabilityPercent, f => profile.ModernPaperDoll_DurabilityPercent = (int)f),
                        search: new SearchMetadata(TazLang.Get("mog_tazuo_showdurabilitybarbelow"), Keywords: [TazLang.Get("mog_kw_durability"), TazLang.Get("mog_kw_bar"), TazLang.Get("mog_kw_below")])
                    ),
                    Option.Checkbox(
                        TazLang.Get("mog_tazuo_paperdollanchor"),
                        new Accessor<bool>(() => profile.ModernPaperdollAnchorEnabled, newValue =>
                        {
                            profile.ModernPaperdollAnchorEnabled = newValue;
                            ModernPaperdoll.UpdateAllOptions();
                        }),
                        search: new SearchMetadata(TazLang.Get("mog_tazuo_paperdollanchor"), Keywords: [TazLang.Get("mog_kw_anchor")])
                    )
                ).WithSearch(new SearchMetadata(Tags: [TazLang.Get("mog_kw_paperdoll")], Keywords: [TazLang.Get("mog_kw_enable")]))
            )
        );
    }

    private static OptionFragment WindowsSkillAndStatMessages()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_locked_windowsskillandstatmessages", "Windows Skill And Stat Messages") },
            Option.Checkbox(
                TazLang.Get("mog_general_showstatschangedmsg"),
                new Accessor<bool>(() => profile.ShowStatsChangedMessage),
                search: new SearchMetadata(TazLang.Get("mog_general_showstatschangedmsg"), Keywords: [TazLang.Get("mog_kw_stats"), TazLang.Get("mog_kw_changed")])
            ),
            Option.Checkbox(
                TazLang.Get("mog_general_showskillschangedmsg"),
                new Accessor<bool>(() => profile.ShowSkillsChangedMessage),
                search: new SearchMetadata(TazLang.Get("mog_general_showskillschangedmsg"), [TazLang.Get("mog_kw_misc")], [TazLang.Get("mog_kw_skills")])
            ),
            Option.InputField(
                TazLang.Get("uicommons_format"),
                new Accessor<string>(() => profile.SkillBarFormat, s => profile.SkillBarFormat = s),
                TazLang.Get("mog_misctab_skillprogressbarformattooltip"),
                new SearchMetadata(TazLang.Get("uicommons_format"), Keywords: [TazLang.Get("mog_kw_skill"), TazLang.Get("mog_kw_format")])
            )
        );
    }

    private static OptionFragment WindowsJournal()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_locked_windowsjournal", "Windows Journal") },
            Option.Slider(
                TazLang.Get("mog_chattab_journal_maxjournalentries"),
                100,
                2000,
                new Accessor<int>(() => profile.MaxJournalEntries),
                search: new SearchMetadata(TazLang.Get("mog_chattab_journal_maxjournalentries"))
            ),
            Option.ComboBox(
                TazLang.Get("mog_chattab_journal_journalstyle"),
                new Accessor<int>(() => profile.JournalStyle),
                Enum.GetNames<ResizableJournal.BorderStyle>(),
                search: new SearchMetadata(TazLang.Get("mog_chattab_journal_journalstyle"))
            ),
            Option.HuePicker(
                TazLang.Get("mog_chattab_journal_journalbackgroundcolor"),
                new Accessor<ushort>(() => profile.AltJournalBackgroundHue, h =>
                {
                    profile.AltJournalBackgroundHue = h;
                    ResizableJournal.UpdateJournalOptions();
                }),
                new SearchMetadata(TazLang.Get("mog_chattab_journal_journalbackgroundcolor"))
            ),
            Option.Checkbox(
                TazLang.Get("mog_chattab_journal_journalhideborders"),
                new Accessor<bool>(() => profile.HideJournalBorder),
                search: new SearchMetadata(TazLang.Get("mog_chattab_journal_journalhideborders"))
            ),
            Option.Checkbox(
                TazLang.Get("mog_chattab_journal_journalhidesystemprefix"),
                new Accessor<bool>(() => profile.HideJournalSystemPrefix),
                search: new SearchMetadata(TazLang.Get("mog_chattab_journal_journalhidesystemprefix"))
            ),
            OptionsUi.CheckBoxGroup(
                new PropertyBinder(
                    new Accessor<bool>(() => profile.ClassifySystemMessagesAsGlobalChat),
                    TazLang.Get("mog_chattab_journal_classifysystemglobalchat")
                ),
                Option.InputField(
                    TazLang.Get("mog_chattab_journal_systemglobalchatregex"),
                    new Accessor<string>(() => profile.SystemMessageGlobalChatRegex),
                    TazLang.Get("mog_chattab_journal_systemglobalchatregextooltip"),
                    new SearchMetadata(TazLang.Get("mog_chattab_journal_systemglobalchatregex"))
                )
            ).WithSearch(new SearchMetadata(TazLang.Get("mog_chattab_journal_classifysystemglobalchat"))),
            Option.Checkbox(
                TazLang.Get("mog_chattab_journal_makeanchorable"),
                new Accessor<bool>(() => profile.JournalAnchorEnabled),
                search: new SearchMetadata(TazLang.Get("mog_chattab_journal_makeanchorable"))
            )
        );
    }

    private static OptionFragment WindowsSwapOnDrop()
    {
        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_locked_windowsswapondrop", "Windows Swap On Drop") },
            Option.Checkbox(
                TazLang.Get("mog_tazuo_swapequippedonpaperdolldrop"),
                new Accessor<bool>(() => ProfileManager.GlobalSettings.SwapEquippedOnPaperdollDrop),
                TazLang.Get("mog_tazuo_swapequippedonpaperdolldroptooltip"),
                new SearchMetadata(
                    TazLang.Get("mog_tazuo_swapequippedonpaperdolldrop"),
                    Keywords: [TazLang.Get("mog_kw_paperdoll"), TazLang.Get("mog_kw_equipment"), TazLang.Get("mog_kw_item"), TazLang.Get("mog_kw_drop")]
                )
            )
        );
    }

    private static OptionFragment HealthBarsMain()
    {
        Profile profile = ProfileManager.CurrentProfile;
        string simpleHealthbar = TazLang.Get("mog_mobilestab_healthbars_simple", "Simple healthbar");
        string showMobileNameOverhead = TazLang.Get("mog_mobilestab_shownameoverhead", "Always show name/title above mobiles");

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_locked_healthbarsmain", "Health Bars Main") },
            Option.Checkbox(
                simpleHealthbar,
                new Accessor<bool>(() => profile.ShowMobileHealthbar),
                search: new SearchMetadata(simpleHealthbar, Keywords: [TazLang.Get("mog_kw_healthbar"), TazLang.Get("mog_kw_hp"), TazLang.Get("mog_kw_mobile")])
            ),
            Option.Checkbox(
                showMobileNameOverhead,
                new Accessor<bool>(() => profile.ShowMobileNameOverhead),
                search: new SearchMetadata(showMobileNameOverhead, Keywords: [TazLang.Get("mog_kw_mobile"), TazLang.Get("mog_kw_name")])
            ),
            Option.Slider(
                TazLang.Get("mog_tazuo_belowmobilehealthbarscale"),
                1,
                5,
                new Accessor<int>(() => profile.HealthLineSizeMultiplier),
                search: new SearchMetadata(TazLang.Get("mog_tazuo_belowmobilehealthbarscale"), Keywords: [TazLang.Get("mog_kw_below"), TazLang.Get("mog_kw_scale")])
            )
        );
    }

    private static OptionFragment HealthBarsHealthBars()
    {
        Profile profile = ProfileManager.CurrentProfile;
        string usePartyHealthBarsLabel = TazLang.Get("healthbar_usepartystyle", "Use party health bar style for party members");
        string healCureFriendsLabel = TazLang.Get("healthbar_healcurefriends", "Show heal/cure buttons on friends list health bars");

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_locked_healthbarshealthbars", "Health Bars Health Bars") },
            Option.Checkbox(
                TazLang.Get("mog_general_modernhpblackbg"),
                new Accessor<bool>(() => profile.CBBlackBGToggled),
                search: new SearchMetadata(TazLang.Get("mog_general_modernhpblackbg"), Keywords: [TazLang.Get("mog_kw_black"), TazLang.Get("mog_kw_background")])
            ),
            Option.Checkbox(
                usePartyHealthBarsLabel,
                new Accessor<bool>(() => profile.UsePartyHealthBars),
                search: new SearchMetadata(usePartyHealthBarsLabel, Keywords: [TazLang.Get("mog_kw_party"), TazLang.Get("mog_kw_healthbar")])
            ),
            Option.Checkbox(
                healCureFriendsLabel,
                new Accessor<bool>(() => profile.ShowHealCureButtonsFriends),
                search: new SearchMetadata(healCureFriendsLabel, Keywords: [TazLang.Get("mog_kw_healthbar"), TazLang.Get("mog_kw_heal")])
            ),
            Option.Checkbox(
                TazLang.Get("mog_general_savehpbars"),
                new Accessor<bool>(() => profile.SaveHealthbars),
                search: new SearchMetadata(TazLang.Get("mog_general_savehpbars"), Keywords: [TazLang.Get("mog_kw_save")])
            ),
            Option.Checkbox(
                TazLang.Get("mog_tazuo_alsocloseanchoredhealthbarswhenautoclosinghealthbars"),
                new Accessor<bool>(() => profile.CloseHealthBarIfAnchored),
                search: new SearchMetadata(TazLang.Get("mog_tazuo_alsocloseanchoredhealthbarswhenautoclosinghealthbars"), Keywords: [TazLang.Get("mog_kw_close"), TazLang.Get("mog_kw_anchor")])
            )
        );
    }

    private static OptionFragment HealthBarsLastAttack()
    {
        Profile profile = ProfileManager.CurrentProfile;
        string updateOneLabel = TazLang.Get("mog_tazuo_updateonebaraslastattack");
        string stackLabel = TazLang.Get("mog_tazuo_stackhealthbarsforlastattack");
        string anchorLabel = TazLang.Get("mog_tazuo_anchorhealthbarsforlastattack");

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_locked_healthbarslastattack", "Health Bars Last Attack") },
            Option.Custom(
                () => HealthBarsTab.BuildLastAttackToggles(profile, updateOneLabel, stackLabel, anchorLabel),
                new SearchMetadata(
                    $"{updateOneLabel} {stackLabel} {anchorLabel}",
                    Keywords: [TazLang.Get("mog_kw_last"), TazLang.Get("mog_kw_attack"), TazLang.Get("mog_kw_stack"), TazLang.Get("mog_kw_anchor")]
                )
            )
        );
    }

    private static OptionFragment HealthBarsDrag()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_locked_healthbarsdrag", "Health Bars Drag") },
            Option.ComboBox(
                TazLang.Get("mog_general_dragplayersonly"),
                new Accessor<int>(() => profile.DragSelect_PlayersModifier),
                [
                    TazLang.Get("mog_general_sharednone"),
                    TazLang.Get("mog_general_sharedctrl"),
                    TazLang.Get("mog_general_sharedshift"),
                    TazLang.Get("mog_general_sharedalt")
                ],
                search: new SearchMetadata(TazLang.Get("mog_general_dragplayersonly"), Keywords: [TazLang.Get("mog_kw_drag"), TazLang.Get("mog_kw_player")])
            ),
            Option.ComboBox(
                TazLang.Get("mog_general_dragmobsonly"),
                new Accessor<int>(() => profile.DragSelect_MonstersModifier),
                [
                    TazLang.Get("mog_general_sharednone"),
                    TazLang.Get("mog_general_sharedctrl"),
                    TazLang.Get("mog_general_sharedshift"),
                    TazLang.Get("mog_general_sharedalt")
                ],
                search: new SearchMetadata(TazLang.Get("mog_general_dragmobsonly"), Keywords: [TazLang.Get("mog_kw_drag"), TazLang.Get("mog_kw_monster")])
            ),
            Option.ComboBox(
                TazLang.Get("mog_general_dragnameplatesonly"),
                new Accessor<int>(() => profile.DragSelect_NameplateModifier),
                [
                    TazLang.Get("mog_general_sharednone"),
                    TazLang.Get("mog_general_sharedctrl"),
                    TazLang.Get("mog_general_sharedshift"),
                    TazLang.Get("mog_general_sharedalt")
                ],
                search: new SearchMetadata(TazLang.Get("mog_general_dragnameplatesonly"), Keywords: [TazLang.Get("mog_kw_drag"), TazLang.Get("mog_kw_nameplate")])
            ),
            Option.InputField(
                TazLang.Get("mog_general_dragx"),
                new Accessor<string>(() => profile.DragSelectStartX.ToString(), s =>
                {
                    if (int.TryParse(s, out int result))
                        profile.DragSelectStartX = result;
                }),
                search: new SearchMetadata(TazLang.Get("mog_general_dragx"), Keywords: [TazLang.Get("mog_kw_drag"), TazLang.Get("mog_kw_x")])
            ),
            Option.InputField(
                TazLang.Get("mog_general_dragy"),
                new Accessor<string>(() => profile.DragSelectStartY.ToString(), s =>
                {
                    if (int.TryParse(s, out int result))
                        profile.DragSelectStartY = result;
                }),
                search: new SearchMetadata(TazLang.Get("mog_general_dragy"), Keywords: [TazLang.Get("mog_kw_drag"), TazLang.Get("mog_kw_y")])
            )
        );
    }

    private static OptionFragment NameplatesLeftSide()
    {
        Profile profile = ProfileManager.CurrentProfile;
        const string locNameplatesHealth = "nameplate_health_";
        string nameWidthLabel = TazLang.Get("nameplate_width", "Name width");
        string heightLabel = TazLang.Get("nameplate_height", "Height");
        string cornerRadiusLabel = TazLang.Get("nameplate_cornerradius", "Corner radius");
        string separateHealthBarWidthLabel = TazLang.Get("nameplate_separatehealthbarwidth", TazLang.Get("mog_tazuo_separatehealthbarwidth"));
        string healthBarWidthLabel = TazLang.Get("nameplate_healthbarwidth", TazLang.Get("mog_tazuo_healthbarwidth"));
        string presetLabel = TazLang.Get("nameplate_preset", TazLang.Get("mog_kw_preset"));

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_locked_nameplatesleftside", "Nameplates Left Side") },
            new OptionEntry(
                () => new MyraLabel(presetLabel, MyraLabel.TextStyle.P).PlaceBefore(new NameplatesTab.PresetSelector(profile)),
                new SearchMetadata(presetLabel, Keywords: [TazLang.Get("mog_kw_preset")])
            ),
            Option.Button(
                TazLang.Get("nameplate_savepreset"),
                () => SaveNamePlatePresetWindow.Show(profile, NameplatesTab.RefreshOptions),
                new SearchMetadata(TazLang.Get("nameplate_savepreset"), Keywords: [TazLang.Get("mog_kw_preset")])
            ),
            Option.IntegerInput(
                heightLabel,
                NameplatesTab.NameplateSetting<int>(() => profile.NamePlateHeight),
                0,
                80,
                search: new SearchMetadata(heightLabel, Keywords: [TazLang.Get("mog_kw_height")])
            ),
            Option.IntegerInput(
                nameWidthLabel,
                NameplatesTab.NameplateSetting<int>(() => profile.NamePlateFixedWidth),
                60,
                300,
                search: new SearchMetadata(nameWidthLabel, Keywords: [TazLang.Get("mog_kw_width")])
            ),
            Option.IntegerInput(
                cornerRadiusLabel,
                NameplatesTab.NameplateSetting<int>(() => profile.NamePlateCornerRadius),
                0,
                40,
                search: new SearchMetadata(cornerRadiusLabel, Keywords: [TazLang.Get("mog_kw_corner"), TazLang.Get("mog_kw_radius")])
            ),
            Option.FontSelector(
                TazLang.Get("mog_tazuo_nameplatefont"),
                NameplatesTab.NameplateSetting<string>(() => profile.NamePlateFont),
                s => { profile.NamePlateFont = s; NamePlatePresets.SetCustom(profile); },
                new SearchMetadata(TazLang.Get("mog_tazuo_nameplatefont"), Keywords: [TazLang.Get("mog_kw_font")])
            ),
            Option.Slider(
                TazLang.Get("mog_kw_red"),
                0,
                255,
                NameplatesTab.NameplateSetting<byte>(() => profile.NamePlateBackgroundR),
                search: new SearchMetadata(TazLang.Get("mog_kw_red"), Keywords: [TazLang.Get("mog_kw_red"), TazLang.Get("mog_kw_color")])
            ),
            Option.Slider(
                TazLang.Get("mog_kw_green"),
                0,
                255,
                NameplatesTab.NameplateSetting<byte>(() => profile.NamePlateBackgroundG),
                search: new SearchMetadata(TazLang.Get("mog_kw_green"), Keywords: [TazLang.Get("mog_kw_green"), TazLang.Get("mog_kw_color")])
            ),
            Option.Slider(
                TazLang.Get("mog_kw_blue"),
                0,
                255,
                NameplatesTab.NameplateSetting<byte>(() => profile.NamePlateBackgroundB),
                search: new SearchMetadata(TazLang.Get("mog_kw_blue"), Keywords: [TazLang.Get("mog_kw_blue"), TazLang.Get("mog_kw_color")])
            ),
            Option.LComboBox(
                TazLang.Get("mog_kw_mode"),
                NameplatesTab.NameplateSetting<NamePlateBackgroundMode>(() => profile.NamePlateBackgroundMode),
                "nameplate_background_",
                tooltip: TazLang.Get("nameplate_backgroundmode_tooltip"),
                search: new SearchMetadata(TazLang.Get("mog_kw_mode"), Keywords: [TazLang.Get("mog_kw_mode"), TazLang.Get("mog_kw_background")])
            ),
            Option.Checkbox(
                TazLang.Get("nameplate_showmissinghealth"),
                NameplatesTab.NameplateSetting<bool>(() => profile.NamePlateShowMissingHealth),
                search: new SearchMetadata(
                    TazLang.Get("nameplate_showmissinghealth"),
                    Keywords:
                    [
                        TazLang.Get("mog_kw_health"),
                        TazLang.Get("mog_kw_hp"),
                        TazLang.Get("mog_kw_mana"),
                        TazLang.Get("mog_kw_stamina")
                    ]
                )
            ),
            Option.LComboBox(
                TazLang.Get("mog_kw_mode"),
                NameplatesTab.NameplateSetting<NamePlateHealthBarMode>(() => profile.NamePlateHealthBarMode),
                locNameplatesHealth,
                search: new SearchMetadata(TazLang.Get("mog_kw_mode"), Keywords: [TazLang.Get("mog_kw_healthbar"), TazLang.Get("mog_kw_mode")])
            ),
            Option.Checkbox(
                separateHealthBarWidthLabel,
                NameplatesTab.NameplateSetting<bool>(() => profile.NamePlateUseFixedHealthBarWidth),
                search: new SearchMetadata(separateHealthBarWidthLabel, Keywords: [TazLang.Get("mog_kw_fixed"), TazLang.Get("mog_kw_width"), TazLang.Get("mog_kw_healthbar")])
            ),
            Option.IntegerInput(
                healthBarWidthLabel,
                NameplatesTab.NameplateSetting<int>(() => profile.NamePlateHealthBarFixedWidth),
                60,
                300,
                search: new SearchMetadata(healthBarWidthLabel, Keywords: [TazLang.Get("mog_kw_healthbar"), TazLang.Get("mog_kw_width")])
            )
        );
    }

    private static OptionFragment NameplatesRightSide()
    {
        Profile profile = ProfileManager.CurrentProfile;
        string fixedWidthLabel = TazLang.Get("nameplate_fixedwidth", TazLang.Get("mog_tazuo_fixedwidth"));

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_locked_nameplatesrightside", "Nameplates Right Side") },
            Option.Checkbox(
                fixedWidthLabel,
                NameplatesTab.NameplateSetting<bool>(() => profile.NamePlateUseFixedWidth),
                search: new SearchMetadata(fixedWidthLabel, Keywords: [TazLang.Get("mog_kw_fixed"), TazLang.Get("mog_kw_width")])
            ),
            NameplatesTab.WithTooltip(Option.Slider(
                TazLang.Get("mog_tazuo_hpopacity"),
                0,
                100,
                NameplatesTab.NameplateSetting<byte>(() => profile.NamePlateHealthBarOpacity),
                search: new SearchMetadata(TazLang.Get("mog_tazuo_hpopacity"), Keywords: [TazLang.Get("mog_kw_hp"), TazLang.Get("mog_kw_opacity")])
            ), TazLang.Get("nameplate_resourceopacity_tooltip")),
            Option.Checkbox(
                TazLang.Get("mog_tazuo_onlyinwarmode"),
                NameplatesTab.NameplateSetting<bool>(() => profile.NamePlateHideAtFullHealthInWarmode),
                search: new SearchMetadata(TazLang.Get("mog_tazuo_onlyinwarmode"), Keywords: [TazLang.Get("mog_kw_war"), TazLang.Get("mog_kw_mode")])
            ),
            NameplatesTab.WithTooltip(Option.Slider(
                TazLang.Get("mog_tazuo_borderopacity"),
                0,
                100,
                NameplatesTab.NameplateSetting<byte>(() => profile.NamePlateBorderOpacity),
                search: new SearchMetadata(TazLang.Get("mog_tazuo_borderopacity"), Keywords: [TazLang.Get("mog_kw_border"), TazLang.Get("mog_kw_opacity")])
            ), TazLang.Get("nameplate_borderopacity_tooltip")),
            Option.Checkbox(
                TazLang.Get("mog_tazuo_avoidoverlap"),
                NameplatesTab.NameplateSetting<bool>(() => profile.NamePlateAvoidOverlap),
                search: new SearchMetadata(TazLang.Get("mog_tazuo_avoidoverlap"), Keywords: [TazLang.Get("mog_kw_overlap"), TazLang.Get("mog_kw_avoid")])
            )
        );
    }

    private static OptionFragment SpeechContent()
    {
        Profile profile = ProfileManager.CurrentProfile;
        string disableSysChatWhileJournal = TazLang.Get("disablesystemchat_journalopen", "Disable system chat while Resizable Journal is open");

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_locked_speechcontent", "Speech Content") },
            Option.HuePicker(TazLang.Get("mog_chattab_speech_charcolor"), new Accessor<ushort>(() => profile.ChatMessageHue), new SearchMetadata(TazLang.Get("mog_chattab_speech_charcolor"))),
            Option.Checkbox(
                TazLang.Get("mog_chattab_speech_chatgradient"),
                new Accessor<bool>(() => profile.HideChatGradient),
                search: new SearchMetadata(TazLang.Get("mog_chattab_speech_chatgradient"))
            ),
            Option.Checkbox(
                disableSysChatWhileJournal,
                new Accessor<bool>(() => profile.DisableSystemChatWhileJournalOpen),
                search: new SearchMetadata(disableSysChatWhileJournal)
            ),
            Option.Checkbox(
                TazLang.Get("mog_chattab_speech_stripchatusernameid"),
                new Accessor<bool>(() => profile.StripChatUsernameId),
                search: new SearchMetadata(TazLang.Get("mog_chattab_speech_stripchatusernameid"))
            ),
            Option.Checkbox(
                TazLang.Get("mog_chattab_speech_serverpromptpopup"),
                new Accessor<bool>(() => profile.UsePromptPopup),
                TazLang.Get("mog_chattab_speech_serverpromptpopup_tooltip"),
                new SearchMetadata(TazLang.Get("mog_chattab_speech_serverpromptpopup"), Keywords: [TazLang.Get("mog_kw_chat"), TazLang.Get("mog_kw_name")])
            ),
            Option.Slider(
                TazLang.Get("mog_chattab_speech_systemchatwidth"),
                100,
                1000,
                new Accessor<int>(() => ProfileManager.GlobalSettings.SystemChatMaxWidth),
                search: new SearchMetadata(TazLang.Get("mog_chattab_speech_systemchatwidth"), Keywords: [TazLang.Get("mog_kw_chat")])
            )
        );
    }

    private static OptionFragment SpeechDelay()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_locked_speechdelay", "Speech Delay") },
            Option.Checkbox(
                TazLang.Get("mog_chattab_speech_scalespeechdelay"),
                new Accessor<bool>(() => profile.ScaleSpeechDelay),
                search: new SearchMetadata(TazLang.Get("mog_chattab_speech_scalespeechdelay"))
            )
        );
    }

    private static OptionFragment SpeechActivation()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_locked_speechactivation", "Speech Activation") },
            OptionsUi.CheckBoxGroup(
                new PropertyBinder(new Accessor<bool>(() => profile.ActivateChatAfterEnter), TazLang.Get("mog_chattab_speech_chatenteractivation")),
                Option.Checkbox(
                    TazLang.Get("mog_chattab_speech_chatenterspecial"),
                    new Accessor<bool>(() => profile.ActivateChatAdditionalButtons),
                    search: new SearchMetadata(TazLang.Get("mog_chattab_speech_chatenterspecial"))
                ),
                Option.Checkbox(
                    TazLang.Get("mog_chattab_speech_shiftenterchat"),
                    new Accessor<bool>(() => profile.ActivateChatShiftEnterSupport),
                    search: new SearchMetadata(TazLang.Get("mog_chattab_speech_shiftenterchat"))
                )
            ).WithSearch(new SearchMetadata(TazLang.Get("mog_chattab_speech_chatenteractivation")))
        );
    }

    private static OptionFragment SpeechOverheadDisplay()
    {
        Profile profile = ProfileManager.CurrentProfile;
        string hideMacroTargetMessage = TazLang.Get("hidemacrotargetmessage", "Hide macro target message");
        string hideMacroTargetMessageTooltip = TazLang.Get("hidemacrotargetmessage_tooltip", "Hide the \"Target: name\" message shown overhead when a macro sets a target");

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_locked_speechoverheaddisplay", "Speech Overhead Display") },
            OptionsUi.VisualContainer(
               new VisualContainerProps { LabelText = TazLang.Get("mog_chattab_speech_overheadtext") },
               Option.Checkbox(
                   TazLang.Get("mog_tazuo_displaypartychatoverplayerheads"),
                   new Accessor<bool>(() => profile.DisplayPartyChatOverhead),
                   TazLang.Get("mog_tazuo_tooltippartychat"),
                   new SearchMetadata(TazLang.Get("mog_tazuo_displaypartychatoverplayerheads"), Keywords: [TazLang.Get("mog_kw_party")])
               ),
               Option.Slider(
                   TazLang.Get("mog_tazuo_overheadtextwidth"),
                   0,
                   600,
                   new Accessor<int>(() => profile.OverheadChatWidth),
                   search: new SearchMetadata(
                       TazLang.Get("mog_tazuo_overheadtextwidth"),
                       Keywords: [TazLang.Get("mog_kw_overhead"), TazLang.Get("mog_kw_text"), TazLang.Get("mog_kw_width")]
                   )
               ),
               Option.Checkbox(
                   TazLang.Get("mog_tazuo_disablemouseinteractionsforoverheadtext"),
                   new Accessor<bool>(() => profile.DisableMouseInteractionOverheadText),
                   search: new SearchMetadata(TazLang.Get("mog_tazuo_disablemouseinteractionsforoverheadtext"), Keywords: [TazLang.Get("mog_kw_mouse")])
               ),
               Option.Checkbox(
                   hideMacroTargetMessage,
                   new Accessor<bool>(() => profile.HideMacroTargetMessage),
                   hideMacroTargetMessageTooltip,
                   new SearchMetadata(hideMacroTargetMessage, Keywords: [TazLang.Get("mog_kw_target")])
               )
            ).AsSearchGroup()
            .WithSearch(new SearchMetadata(Keywords: [TazLang.Get("mog_kw_overhead")]))
        );
    }

    private static OptionFragment Spells()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_locked_spells", "Spells") },
            OptionsUi.CheckBoxGroup(
                new PropertyBinder(new Accessor<bool>(() => profile.EnabledSpellFormat), TazLang.Get("mog_combattab_spells_enableoverheadspellformat")),
                Option.InputField(
                    TazLang.Get("mog_combattab_spells_spelloverheadformat"),
                    new Accessor<string>(() => profile.SpellDisplayFormat, s => profile.SpellDisplayFormat = s),
                    search: new SearchMetadata(TazLang.Get("mog_combattab_spells_spelloverheadformat"), Keywords: [TazLang.Get("mog_kw_format")])
                )
            ).WithSearch(new SearchMetadata(Keywords: [TazLang.Get("mog_kw_format")])),
            Option.Checkbox(
                TazLang.Get("mog_combattab_spells_enablefastspellhotkeyassigning"),
                new Accessor<bool>(() => profile.FastSpellsAssign),
                search: new SearchMetadata(TazLang.Get("mog_combattab_spells_enablefastspellhotkeyassigning"), Keywords: [TazLang.Get("mog_kw_hotkey"), TazLang.Get("mog_kw_assign")])
            ),
            OptionsUi.CheckBoxGroup(
                new PropertyBinder(new Accessor<bool>(() => profile.SpellIcon_DisplayHotkey), TazLang.Get("mog_combattab_spells_displaymatchinghotkeysonspellicons")),
                Option.HuePicker(
                    TazLang.Get("mog_combattab_spells_hotkeytexthue"),
                    new Accessor<ushort>(() => profile.SpellIcon_HotkeyHue, h => profile.SpellIcon_HotkeyHue = h),
                    search: new SearchMetadata(TazLang.Get("mog_combattab_spells_hotkeytexthue"), Keywords: [TazLang.Get("mog_kw_color"), TazLang.Get("mog_kw_hue")])
                )
            ).WithSearch(new SearchMetadata(Keywords: [TazLang.Get("mog_kw_hotkey")])),
            Option.Checkbox(
                TazLang.Get("mog_combattab_spells_beginspellindicatoroncast"),
                new Accessor<bool>(() => profile.BeginSpellIndicatorOnCast),
                tooltip: TazLang.Get("mog_combattab_spells_beginspellindicatoroncasttooltip"),
                search: new SearchMetadata(TazLang.Get("mog_combattab_spells_beginspellindicatoroncast"), Keywords: [TazLang.Get("mog_kw_cast")])
            ),
            Option.Button(
                TazLang.Get("mog_combattab_spells_importindicatorsfromurl"),
                SpellsTab.OpenConfigDownloadModal,
                search: new SearchMetadata(TazLang.Get("mog_combattab_spells_importindicatorsfromurl"), Keywords: [TazLang.Get("mog_kw_import"), TazLang.Get("mog_kw_download")])
            )
        );
    }

    /// <summary>The editors that no page shows.</summary>
    private static OptionFragment Editors() =>
        OptionsUi.Vertical(
            TooltipsTab.GetContent(),
            FontsTab.GetContent(),
            Option.Custom(() => VisualEffectsTab.GetContent().Render()),
            Option.Custom(SpellIndicatorTabContent.Build),
            Option.Button(TazLang.Get("assistant_autodelaychecker"), () => AutomatedObjectDelay.Begin(null)),
            Option.Custom(PathfindingTabContent.Build),
            Option.Custom(MusicFilterTabContent.Build),
            Option.Custom(TitleBarTabContent.Build),
            Option.Custom(() => new SkillsTabContent())
        );
}
