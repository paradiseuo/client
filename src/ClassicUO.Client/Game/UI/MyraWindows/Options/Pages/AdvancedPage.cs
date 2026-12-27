using System;
using ClassicUO.Common;
using ClassicUO.Configuration;
using ClassicUO.Game.Managers.EnhancedMap;
using ClassicUO.Game.Managers.Hotkeys;
using ClassicUO.Game.Managers;
using ClassicUO.Game.Scenes;
using ClassicUO.Game.UI.Gumps;
using ClassicUO.Game.UI.MyraWindows.Options.Tabs.VisualEffects;
using ClassicUO.Game.UI.MyraWindows.Options.Tabs;
using ClassicUO.Game.UI.MyraWindows.Widgets.Search;
using ClassicUO.Game.UI.MyraWindows.Widgets;
using ClassicUO.Renderer;
using ClassicUO.Utility;
using Microsoft.Xna.Framework;

namespace ClassicUO.Game.UI.MyraWindows.Options.Pages;

/// <summary>Options page for rarely touched settings, and copying settings between characters.</summary>
internal static class AdvancedPage
{
    /// <summary>Returns every section of the page.</summary>
    internal static IOptionSource GetContent() =>
        OptionsUi.Page(
            ProfileTab.GetContent(),
            SearchResults(),
            Other(),
            PlayerPosition(),
            ScreenEffects()
        );

    private static OptionFragment SearchResults()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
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
        );
    }

    private static OptionFragment Other()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_advanced_other", "Other") },
            Option.Checkbox(
                TazLang.Get("mog_general_hidescreenshotmessage"),
                new Accessor<bool>(() => profile.HideScreenshotStoredInMessage),
                search: new SearchMetadata(TazLang.Get("mog_general_hidescreenshotmessage"), Keywords: [TazLang.Get("mog_misctab_labelscreenshot")])
            ),
            Option.Checkbox(
                TazLang.Get("mog_general_highlightobjects"),
                new Accessor<bool>(() => profile.HighlightGameObjects),
                search: new SearchMetadata(TazLang.Get("mog_general_highlightobjects"), Keywords: [TazLang.Get("mog_kw_highlight")])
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

    private static OptionFragment PlayerPosition()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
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
        );
    }

    private static OptionFragment ScreenEffects() =>
        OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_advanced_screeneffects", "Screen Effects") },
            VisualEffectsTab.GetContent()
        );
}
