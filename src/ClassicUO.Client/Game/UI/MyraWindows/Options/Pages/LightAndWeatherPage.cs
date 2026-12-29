using ClassicUO.Common;
using ClassicUO.Configuration;
using ClassicUO.Game.UI.MyraWindows.Options.Tabs.VisualEffects;
using ClassicUO.Game.UI.MyraWindows.Widgets;

namespace ClassicUO.Game.UI.MyraWindows.Options.Pages;

/// <summary>Options: shadows, weather, water, and screen effects.</summary>
internal static class LightAndWeatherPage
{
    /// <summary>Returns every section of the page.</summary>
    internal static IOptionSource GetContent() =>
        OptionsUi.Page(
            Light(),
            Weather(),
            ScreenEffects()
        );

    private static OptionFragment Light()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_lightandweather_light", "Light") },
            Option.Checkbox(
                TazLang.Get("mog_videotab_lighting_lightningflash"),
                new Accessor<bool>(() => profile.LightningFlash),
                search: new SearchMetadata(TazLang.Get("mog_videotab_lighting_lightningflash"), Keywords: [TazLang.Get("mog_kw_light")])
            ),
            Option.Checkbox(
                TazLang.Get("mog_videotab_shadows_enableshadows"),
                new Accessor<bool>(() => profile.ShadowsEnabled),
                search: new SearchMetadata(TazLang.Get("mog_videotab_shadows_enableshadows"), Keywords: [TazLang.Get("mog_kw_shadow")])
            )
        );
    }

    private static OptionFragment Weather()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_lightandweather_weather", "Weather and Water") },
            Option.Checkbox(
                TazLang.Get("assistant_disableweather"),
                new Accessor<bool>(
                    () => profile.DisableWeather,
                    disabled =>
                    {
                        profile.DisableWeather = disabled;

                        if (disabled)
                            World.Instance.Weather.Reset();
                    }
                ),
                TazLang.Get("assistant_disableweather_tooltip")
            ),
            OptionsUi.CheckBoxGroup(
                new PropertyBinder(
                    new Accessor<bool>(() => profile.EnableEnhancedWeather, b =>
                    {
                        profile.EnableEnhancedWeather = b;
                        World.Instance?.SwitchWeather(b);
                    }),
                    TazLang.Get("enhanced_weather")
                ),
                Option.Checkbox(
                    TazLang.Get("enhanced_weather_particle_effects"),
                    new Accessor<bool>(() => profile.EnableWeatherEffects),
                    search: new SearchMetadata(
                        TazLang.Get("enhanced_weather_particle_effects"),
                        Keywords: [TazLang.Get("mog_kw_splash"), TazLang.Get("mog_kw_ripple")])
                )
            ).WithSearch(new SearchMetadata(TazLang.Get("enhanced_weather"), [TazLang.Get("mog_kw_enhanced"), TazLang.Get("mog_kw_weather")], [TazLang.Get("mog_kw_weather")])),
            Option.Checkbox(
                TazLang.Get("mog_videotab_misc_animwater"),
                new Accessor<bool>(() => profile.AnimatedWaterEffect),
                search: new SearchMetadata(TazLang.Get("mog_videotab_misc_animwater"), Keywords: [TazLang.Get("mog_kw_water"), TazLang.Get("mog_kw_anim")])
            )
        );
    }

    private static OptionFragment ScreenEffects()
    {
        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_lightandweather_screeneffects", "Screen Effects") },
            VisualEffectsTab.GetSwitches()
        );
    }
}
