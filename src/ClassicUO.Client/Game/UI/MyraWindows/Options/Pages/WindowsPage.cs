using System;
using ClassicUO.Common;
using ClassicUO.Configuration;
using ClassicUO.Game.Managers.EnhancedMap;
using ClassicUO.Game.Managers;
using ClassicUO.Game.Scenes;
using ClassicUO.Game.UI.Gumps;
using ClassicUO.Game.UI.MyraWindows.Options.Tabs.CooldownBars;
using ClassicUO.Game.UI.MyraWindows.Options.Tabs;
using ClassicUO.Game.UI.MyraWindows.Widgets.Search;
using ClassicUO.Game.UI.MyraWindows.Widgets;
using ClassicUO.Utility;

namespace ClassicUO.Game.UI.MyraWindows.Options.Pages;

/// <summary>Options page for the paperdoll, status, buffs, journal, tooltips, and other windows.</summary>
internal static class WindowsPage
{
    /// <summary>Returns every section of the page.</summary>
    internal static IOptionSource GetContent() =>
        OptionsUi.Page(
            GameWindows(),
            Paperdoll(),
            ModernPaperdollLook(),
            SkillAndStatMessages(),
            Journal(),
            Tooltips(),
            InfoBar(),
            CooldownBarsTab.GetContent()
        );

    private static OptionFragment GameWindows()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_windows_gamewindows", "Windows") },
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
            Option.HuePicker(
                TazLang.Get("mog_gumpstab_buffgumphue"),
                new Accessor<ushort>(() => profile.ImprovedBuffBarHue),
                new SearchMetadata(TazLang.Get("mog_gumpstab_buffgumphue"), Keywords: [TazLang.Get("mog_kw_buff"), TazLang.Get("mog_kw_buffbar"), TazLang.Get("mog_kw_hue"), TazLang.Get("mog_kw_color"), TazLang.Get("mog_kw_colour")])
            ),
            Option.Checkbox(
                TazLang.Get("mog_gumpstab_partyinvitegump"),
                new Accessor<bool>(() => profile.PartyInviteGump),
                null,
                new SearchMetadata(TazLang.Get("mog_gumpstab_partyinvitegump"), Keywords: [TazLang.Get("mog_kw_party"), TazLang.Get("mog_kw_invite")])
            ),
            Option.Checkbox(
                TazLang.Get("mog_gumpstab_enableadvancedshopgump"),
                new Accessor<bool>(() => profile.UseModernShopGump),
                null,
                new SearchMetadata(TazLang.Get("mog_gumpstab_enableadvancedshopgump"), Keywords: [TazLang.Get("mog_kw_modern"), TazLang.Get("mog_kw_advanced"), TazLang.Get("mog_kw_shop"), TazLang.Get("mog_kw_vendor")])
            ),
            Option.Checkbox(
                TazLang.Get("mog_gumpstab_usemoderncolorpicker"),
                new Accessor<bool>(() => ProfileManager.GlobalSettings.UseModernColorPicker),
                null,
                new SearchMetadata(TazLang.Get("mog_gumpstab_usemoderncolorpicker"), Keywords: [TazLang.Get("mog_kw_modern"), TazLang.Get("mog_kw_color"), TazLang.Get("mog_kw_colour"), TazLang.Get("mog_kw_picker")])
            )
        );
    }

    private static OptionFragment Paperdoll() =>
        OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_windows_paperdoll", "Paperdoll") },
            SwapOnDrop()
        );

    private static OptionFragment ModernPaperdollLook()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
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
        );
    }

    private static OptionFragment SkillAndStatMessages()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_windows_skillandstatmessages", "Skill and Stat Changes") },
            Option.Checkbox(
                TazLang.Get("mog_general_showstatschangedmsg"),
                new Accessor<bool>(() => profile.ShowStatsChangedMessage),
                search: new SearchMetadata(TazLang.Get("mog_general_showstatschangedmsg"), Keywords: [TazLang.Get("mog_kw_stats"), TazLang.Get("mog_kw_changed")])
            ),
            OptionsUi.CheckBoxGroup(
                new PropertyBinder(new Accessor<bool>(() => profile.ShowSkillsChangedMessage), TazLang.Get("mog_general_showskillschangedmsg")),
                Option.Slider(
                    TazLang.Get("mog_general_changevolume"),
                    0,
                    100,
                    new Accessor<float>(() => profile.ShowSkillsChangedDeltaValue, f => profile.ShowSkillsChangedDeltaValue = (int)f),
                    search: new SearchMetadata(TazLang.Get("mog_general_changevolume"), Keywords: [TazLang.Get("mog_kw_skills"), TazLang.Get("mog_kw_volume")])
                )
            ).WithSearch(new SearchMetadata(TazLang.Get("mog_misctab_label"), [TazLang.Get("mog_kw_misc")], [TazLang.Get("mog_kw_skills")])),
            OptionsUi.CheckBoxGroup(
                new PropertyBinder(new Accessor<bool>(() => profile.DisplaySkillBarOnChange), TazLang.Get("mog_misctab_displayprogressbaronskillchanges")),
                Option.InputField(
                    TazLang.Get("uicommons_format"),
                    new Accessor<string>(() => profile.SkillBarFormat, s => profile.SkillBarFormat = s),
                    TazLang.Get("mog_misctab_skillprogressbarformattooltip"),
                    new SearchMetadata(TazLang.Get("uicommons_format"), Keywords: [TazLang.Get("mog_kw_skill"), TazLang.Get("mog_kw_format")])
                )
            ).WithSearch(new SearchMetadata(TazLang.Get("mog_misctab_label"), [TazLang.Get("mog_kw_misc")], [TazLang.Get("mog_kw_skill")]))
        );
    }

    private static OptionFragment Journal()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("mog_chattab_journal_label"), LabelLink = "https://tazuo.org/wiki/tazuojournal/" },
            Option.Slider(
                TazLang.Get("mog_chattab_journal_maxjournalentries"),
                100,
                2000,
                new Accessor<int>(() => profile.MaxJournalEntries),
                search: new SearchMetadata(TazLang.Get("mog_chattab_journal_maxjournalentries"))
            ),
            Option.Slider(
                TazLang.Get("mog_chattab_journal_journalopacity"),
                0,
                100,
                new Accessor<float>(() => profile.JournalOpacity, newValue =>
                {
                    profile.JournalOpacity = (byte)newValue;
                    ResizableJournal.UpdateJournalOptions();
                }),
                search: new SearchMetadata(TazLang.Get("mog_chattab_journal_journalopacity"))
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
                TazLang.Get("journal_transparencywheninactive", "Journal transparency when not active"),
                new Accessor<bool>(() => profile.JournalTransparencyWhenInactive),
                search: new SearchMetadata(TazLang.Get("journal_transparencywheninactive", "Journal transparency when not active"))
            ),
            Option.Checkbox(
                TazLang.Get("mog_chattab_journal_hidetimestamp"),
                new Accessor<bool>(() => ProfileManager.GlobalSettings.HideJournalTimestamp),
                search: new SearchMetadata(TazLang.Get("mog_chattab_journal_hidetimestamp"))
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
            ),
            Option.Checkbox(
                TazLang.Get("mog_chattab_journal_savejournaltofile"),
                new Accessor<bool>(() => profile.SaveJournalToFile),
                search: new SearchMetadata(TazLang.Get("mog_chattab_journal_savejournaltofile"))
            )
        );
    }

    private static OptionFragment Tooltips() =>
        OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_windows_tooltips", "Tooltips") },
            TooltipsTab.GetContent()
        );

    private static OptionFragment InfoBar() =>
        OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_windows_infobar", "Info Bar") },
            InfoBarsTab.GetContent()
        );

    private static OptionEntry SwapOnDrop() =>
        Option.Checkbox(
            TazLang.Get("mog_tazuo_swapequippedonpaperdolldrop"),
            new Accessor<bool>(() => ProfileManager.GlobalSettings.SwapEquippedOnPaperdollDrop),
            TazLang.Get("mog_tazuo_swapequippedonpaperdolldroptooltip"),
            new SearchMetadata(
                TazLang.Get("mog_tazuo_swapequippedonpaperdolldrop"),
                Keywords: [TazLang.Get("mog_kw_paperdoll"), TazLang.Get("mog_kw_equipment"), TazLang.Get("mog_kw_item"), TazLang.Get("mog_kw_drop")]
            )
        );
}
