using System;
using ClassicUO.Common;
using ClassicUO.Configuration;
using ClassicUO.Game.Data;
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

/// <summary>Options page for the game window, lighting, scenery, characters, and fonts.</summary>
internal static class DisplayPage
{
    /// <summary>Returns every section of the page.</summary>
    internal static IOptionSource GetContent() =>
        OptionsUi.Page(
            FrameRate(),
            GameWindow(),
            LightAndWeather(),
            Scenery(),
            Houses(),
            Characters(),
            HiddenEquipment(),
            Dying(),
            Fonts()
        );

    private static OptionFragment FrameRate()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("mog_videotab_gamewindow_rendererlabel") },
            Option.Slider(
                TazLang.Get("mog_videotab_gamewindow_fpscap"),
                Constants.MIN_FPS,
                Constants.MAX_FPS,
                new Accessor<float>(() => Settings.GlobalSettings.FPS, f =>
                {
                    Settings.GlobalSettings.FPS = (int)f;
                    Client.Game.SetRefreshRate((int)f);
                }),
                search: new SearchMetadata(TazLang.Get("mog_videotab_gamewindow_fpscap"), Keywords: [TazLang.Get("mog_kw_fps"), TazLang.Get("mog_kw_refresh")])
            ),
            Option.Checkbox(
                TazLang.Get("mog_videotab_gamewindow_backgroundfps"),
                new Accessor<bool>(() => profile.ReduceFPSWhenInactive),
                search: new SearchMetadata(TazLang.Get("mog_videotab_gamewindow_backgroundfps"), Keywords: [TazLang.Get("mog_kw_fps"), TazLang.Get("mog_kw_background")])
            ),
            Option.Checkbox(
                TazLang.Get("mog_videotab_gamewindow_enablevsync"),
                new Accessor<bool>(() => profile.EnableVSync, b =>
                {
                    profile.EnableVSync = b;
                    Client.Game?.SetVSync(b);
                }),
                search: new SearchMetadata(TazLang.Get("mog_videotab_gamewindow_enablevsync"), Keywords: [TazLang.Get("mog_kw_vsync")])
            ),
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

    private static OptionFragment GameWindow()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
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
                        viewport.ResizeGameWindow(
                            new Point(ScaleHelper.LogicalWindowWidth, ScaleHelper.LogicalWindowHeight)
                        );
                        viewport.SetGameWindowPosition(new Point(0, 0));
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
        );
    }

    private static OptionFragment LightAndWeather()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_display_lightandweather", "Light, Shadows, and Weather") },
            Option.Checkbox(
                TazLang.Get("mog_videotab_lighting_coloredlight"),
                new Accessor<bool>(() => profile.UseColoredLights),
                search: new SearchMetadata(TazLang.Get("mog_videotab_lighting_coloredlight"), Keywords: [TazLang.Get("mog_kw_color"), TazLang.Get("mog_kw_light")])
            ),
            Option.Checkbox(
                TazLang.Get("mog_videotab_lighting_lightningflash"),
                new Accessor<bool>(() => profile.LightningFlash),
                search: new SearchMetadata(TazLang.Get("mog_videotab_lighting_lightningflash"), Keywords: [TazLang.Get("mog_kw_light")])
            ),
            Option.Checkbox(
                TazLang.Get("mog_videotab_shadows_enableshadows"),
                new Accessor<bool>(() => profile.ShadowsEnabled),
                search: new SearchMetadata(TazLang.Get("mog_videotab_shadows_enableshadows"), Keywords: [TazLang.Get("mog_kw_shadow")])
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

    private static OptionFragment Scenery()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_display_scenery", "Roofs, Trees, and Scenery") },
            Option.Checkbox(
                TazLang.Get("mog_gameplaytab_terrain_hideroof"),
                new Accessor<bool>(() => !profile.DrawRoofs, hide => profile.DrawRoofs = !hide),
                search: new SearchMetadata(TazLang.Get("mog_gameplaytab_terrain_hideroof"), Keywords: [TazLang.Get("mog_kw_roof")])
            ),
            Option.Checkbox(
                TazLang.Get("mog_gameplaytab_terrain_treestostump"),
                new Accessor<bool>(() => profile.TreeToStumps),
                search: new SearchMetadata(TazLang.Get("mog_gameplaytab_terrain_treestostump"), Keywords: [TazLang.Get("mog_kw_tree"), TazLang.Get("mog_kw_stump")])
            ),
            Option.Checkbox(
                TazLang.Get("mog_gameplaytab_terrain_treestostumpradius"),
                new Accessor<bool>(() => profile.TreeToStumpsWithinRadius),
                search: new SearchMetadata(TazLang.Get("mog_gameplaytab_terrain_treestostumpradius"), Keywords: [TazLang.Get("mog_kw_tree"), TazLang.Get("mog_kw_stump")])
            ),
            Option.Checkbox(
                TazLang.Get("mog_gameplaytab_terrain_hidevegetation"),
                new Accessor<bool>(() => profile.HideVegetation),
                search: new SearchMetadata(TazLang.Get("mog_gameplaytab_terrain_hidevegetation"), Keywords: [TazLang.Get("mog_kw_vegetation")])
            ),
            Option.ComboBox(
                TazLang.Get("mog_gameplaytab_terrain_magicfieldtype"),
                new Accessor<int>(() => profile.FieldsType),
                [TazLang.Get("mog_general_magicfieldopt_normal"), TazLang.Get("mog_general_magicfieldopt_static"), TazLang.Get("mog_general_magicfieldopt_tile")],
                search: new SearchMetadata(TazLang.Get("mog_gameplaytab_terrain_magicfieldtype"), Keywords: [TazLang.Get("mog_kw_magic"), TazLang.Get("mog_kw_field")])
            ),
            OptionsUi.CheckBoxGroup(
                new PropertyBinder(new Accessor<bool>(() => ProfileManager.GlobalSettings.UseCircleOfTransparency), TazLang.Get("mog_general_enablecot")),
                Option.Slider(
                    TazLang.Get("mog_general_cotdistance"),
                    Constants.MIN_CIRCLE_OF_TRANSPARENCY_RADIUS,
                    Constants.MAX_CIRCLE_OF_TRANSPARENCY_RADIUS,
                    new Accessor<float>(() => ProfileManager.GlobalSettings.CircleOfTransparencyRadius, f => ProfileManager.GlobalSettings.CircleOfTransparencyRadius = (int)f),
                    search: new SearchMetadata(TazLang.Get("mog_general_cotdistance"), Keywords: [TazLang.Get("mog_kw_cot"), TazLang.Get("mog_kw_distance")])
                ),
                Option.ComboBox(
                    TazLang.Get("mog_general_cottype"),
                    new Accessor<int>(() => ProfileManager.GlobalSettings.CircleOfTransparencyType),
                    [TazLang.Get("mog_general_cottypeoptfull"), TazLang.Get("mog_general_cottypeoptgrad"), TazLang.Get("mog_general_cottypeoptmodern")],
                    search: new SearchMetadata(TazLang.Get("mog_general_cottype"), Keywords: [TazLang.Get("mog_kw_cot"), TazLang.Get("mog_kw_type")])
                )
            ).WithSearch(new SearchMetadata(TazLang.Get("mog_videotab_misc_label"), [TazLang.Get("mog_kw_misc")], [TazLang.Get("mog_kw_cot"), TazLang.Get("mog_kw_circle")])),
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

    private static OptionFragment Houses()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("mog_misctab_housingtransparency"), LabelLink = "https://tazuo.org/wiki/tazuotrasparenthouses/" },
            OptionsUi.CheckBoxGroup(
                new PropertyBinder(new Accessor<bool>(() => profile.ForceHouseTransparency), TazLang.Get("mog_misctab_enablehousetransparency")),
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
            ).WithSearch(new SearchMetadata(TazLang.Get("mog_misctab_housingtransparency"), [TazLang.Get("mog_kw_misc")],
                [TazLang.Get("mog_kw_house"), TazLang.Get("mog_kw_transparency")]))
        );
    }

    private static OptionFragment Characters()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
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
            .WithSearch(new SearchMetadata(Keywords: [TazLang.Get("mog_kw_player"), TazLang.Get("mog_kw_opacity"), TazLang.Get("mog_kw_hidden")]));
    }

    private static OptionFragment HiddenEquipment() =>
        OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_display_hiddenequipment", "Hidden Equipment") },
            LayerHidingTab.GetContent()
        );

    private static OptionFragment Dying()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_display_dying", "Dying") },
            Option.Checkbox(
                TazLang.Get("mog_videotab_misc_enabledeathscreen"),
                new Accessor<bool>(() => profile.EnableDeathScreen),
                search: new SearchMetadata(TazLang.Get("mog_videotab_misc_enabledeathscreen"), Keywords: [TazLang.Get("mog_kw_death")])
            ),
            Option.Checkbox(
                TazLang.Get("mog_videotab_misc_bwdead"),
                new Accessor<bool>(() => profile.EnableBlackWhiteEffect),
                search: new SearchMetadata(TazLang.Get("mog_videotab_misc_bwdead"), Keywords: [TazLang.Get("mog_kw_dead"), TazLang.Get("mog_kw_bw")])
            ),
            Option.Checkbox(
                TazLang.Get("mog_videotab_misc_screenshotondeath"),
                new Accessor<bool>(() => profile.ScreenshotOnDeath),
                search: new SearchMetadata(TazLang.Get("mog_videotab_misc_screenshotondeath"), Keywords: [TazLang.Get("mog_kw_death")])
            )
        );
    }

    private static OptionFragment Fonts() =>
        OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_display_fonts", "Fonts") },
            FontsTab.GetContent()
        );
}
