using ClassicUO.Common;
using ClassicUO.Configuration;
using ClassicUO.Game.UI.Gumps;
using ClassicUO.Game.UI.MyraWindows.Widgets;
using ClassicUO.Game.UI.MyraWindows.Widgets.Assistant.Filters;

namespace ClassicUO.Game.UI.MyraWindows.Options.Pages;

/// <summary>Options: the journal and the messages in it.</summary>
internal static class JournalPage
{
    /// <summary>Returns every section of the page.</summary>
    internal static IOptionSource GetContent() =>
        OptionsUi.Page(
            Journal(),
            SkillGains(),
            Filter()
        );

    private static OptionFragment Journal()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_journal_journal", "Journal") },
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
                TazLang.Get("mog_chattab_journal_savejournaltofile"),
                new Accessor<bool>(() => profile.SaveJournalToFile),
                search: new SearchMetadata(TazLang.Get("mog_chattab_journal_savejournaltofile"))
            )
        );
    }

    private static OptionFragment SkillGains()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_journal_skillgains", "Skill Gains") },
            Option.Slider(
                TazLang.Get("mog_general_changevolume"),
                0,
                100,
                new Accessor<float>(() => profile.ShowSkillsChangedDeltaValue, f => profile.ShowSkillsChangedDeltaValue = (int)f),
                search: new SearchMetadata(TazLang.Get("mog_general_changevolume"), Keywords: [TazLang.Get("mog_kw_skills"), TazLang.Get("mog_kw_volume")])
            ),
            Option.Checkbox(
                TazLang.Get("mog_misctab_displayprogressbaronskillchanges"),
                new Accessor<bool>(() => profile.DisplaySkillBarOnChange),
                search: new SearchMetadata(TazLang.Get("mog_misctab_displayprogressbaronskillchanges"), [TazLang.Get("mog_kw_misc")], [TazLang.Get("mog_kw_skill")])
            )
        );
    }

    private static OptionFragment Filter()
    {
        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_journal_filter", "Filter") },
            Option.Custom(JournalFilterTabContent.Build, new SearchMetadata(TazLang.Get("assistant_filter_tab_journal", "Journal Filter")))
        );
    }
}
