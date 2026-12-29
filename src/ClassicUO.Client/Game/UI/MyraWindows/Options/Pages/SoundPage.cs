using ClassicUO.Common;
using ClassicUO.Configuration;
using ClassicUO.Game.UI.MyraWindows.Widgets;
using ClassicUO.Game.UI.MyraWindows.Widgets.Assistant.Filters;

namespace ClassicUO.Game.UI.MyraWindows.Options.Pages;

/// <summary>Options: sound effects and music.</summary>
internal static class SoundPage
{
    /// <summary>Returns every section of the page.</summary>
    internal static IOptionSource GetContent() =>
        OptionsUi.Page(
            Volume(),
            Kinds(),
            Filter()
        );

    private static OptionFragment Volume()
    {
        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_sound_volume", "Volume") },
            OptionsUi.CheckBoxGroup(
                new PropertyBinder(new Accessor<bool>(() => ProfileManager.GlobalSettings.EnableSound), TazLang.Get("mog_sound_enablesound")),
                Option.Slider(
                    TazLang.Get("mog_sound_sharedvolume"),
                    0,
                    100,
                    new Accessor<int>(() => ProfileManager.GlobalSettings.SoundVolume),
                    search: new SearchMetadata(TazLang.Get("mog_sound_sharedvolume"), Keywords: [TazLang.Get("mog_kw_volume")])
                )
            ).WithSearch(new SearchMetadata(TazLang.Get("mog_sound_enablesound"), Keywords: [TazLang.Get("mog_kw_sound")])),
            OptionsUi.CheckBoxGroup(
                new PropertyBinder(new Accessor<bool>(() => ProfileManager.GlobalSettings.EnableMusic), TazLang.Get("mog_sound_enablemusic")),
                Option.Slider(
                    TazLang.Get("mog_sound_sharedvolume"),
                    0,
                    100,
                    new Accessor<int>(() => ProfileManager.GlobalSettings.MusicVolume),
                    search: new SearchMetadata(TazLang.Get("mog_sound_sharedvolume"), Keywords: [TazLang.Get("mog_kw_music"), TazLang.Get("mog_kw_volume")])
                )
            ).WithSearch(new SearchMetadata(TazLang.Get("mog_sound_enablemusic"), Keywords: [TazLang.Get("mog_kw_music")])),
            Option.Checkbox(
                TazLang.Get("mog_sound_backgroundmusic"),
                new Accessor<bool>(() => ProfileManager.GlobalSettings.ReproduceSoundsInBackground),
                search: new SearchMetadata(TazLang.Get("mog_sound_backgroundmusic"), Keywords: [TazLang.Get("mog_kw_background"), TazLang.Get("mog_kw_music")])
            )
        );
    }

    private static OptionFragment Kinds()
    {
        string playRainSound = TazLang.Get("sound_play_rain", "Play rain sound");

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_sound_kinds", "Kinds of Sound") },
            Option.Checkbox(
                TazLang.Get("mog_sound_playfootsteps"),
                new Accessor<bool>(() => ProfileManager.GlobalSettings.EnableFootstepsSound),
                search: new SearchMetadata(TazLang.Get("mog_sound_playfootsteps"), Keywords: [TazLang.Get("mog_kw_footstep")])
            ),
            Option.Checkbox(
                playRainSound,
                new Accessor<bool>(() => ProfileManager.GlobalSettings.EnableRainSound),
                search: new SearchMetadata(playRainSound, Keywords: [TazLang.Get("mog_kw_rain")])
            ),
            Option.Checkbox(
                TazLang.Get("mog_sound_combatmusic"),
                new Accessor<bool>(() => ProfileManager.GlobalSettings.EnableCombatMusic),
                search: new SearchMetadata(TazLang.Get("mog_sound_combatmusic"), Keywords: [TazLang.Get("mog_kw_combat"), TazLang.Get("mog_kw_music")])
            )
        );
    }

    private static OptionFragment Filter()
    {
        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_sound_filter", "Silenced Sounds") },
            Option.Custom(SoundFilterTabContent.Build, new SearchMetadata(TazLang.Get("assistant_filter_tab_sound", "Sound Filter")))
        );
    }
}
