using System;
using ClassicUO.Common.Enums;
using ClassicUO.Common;
using ClassicUO.Configuration;
using ClassicUO.Game.Managers.Hotkeys;
using ClassicUO.Game.Managers;
using ClassicUO.Game.Scenes;
using ClassicUO.Game.UI.Gumps;
using ClassicUO.Game.UI.MyraWindows.Widgets;
using ClassicUO.Input;
using ClassicUO.Renderer;
using Microsoft.Xna.Framework;

namespace ClassicUO.Game.UI.MyraWindows.Options.Pages;

/// <summary>Options page for the settings players reach for most: sound, screen, and getting around.</summary>
internal static class GeneralPage
{
    /// <summary>Returns every section of the page.</summary>
    internal static IOptionSource GetContent() =>
        OptionsUi.Page(
            Sound(),
            Screen(),
            Movement()
        );

    private static OptionFragment Sound()
    {
        string playRainSound = TazLang.Get("sound_play_rain", "Play rain sound");

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_general_sound", "Sound") },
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
            OptionsUi.CheckBoxGroup(
                new PropertyBinder(new Accessor<bool>(() => Settings.GlobalSettings.LoginMusic), TazLang.Get("mog_sound_loginmusic")),
                Option.Slider(
                    TazLang.Get("mog_sound_sharedvolume"),
                    0,
                    100,
                    new Accessor<int>(() => Settings.GlobalSettings.LoginMusicVolume),
                    search: new SearchMetadata(TazLang.Get("mog_sound_sharedvolume"), Keywords: [TazLang.Get("mog_kw_login"), TazLang.Get("mog_kw_volume")])
                )
            ).WithSearch(new SearchMetadata(TazLang.Get("mog_sound_loginmusic"), Keywords: [TazLang.Get("mog_kw_login"), TazLang.Get("mog_kw_music")])),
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
            ),
            Option.Checkbox(
                TazLang.Get("mog_sound_backgroundmusic"),
                new Accessor<bool>(() => ProfileManager.GlobalSettings.ReproduceSoundsInBackground),
                search: new SearchMetadata(TazLang.Get("mog_sound_backgroundmusic"), Keywords: [TazLang.Get("mog_kw_background"), TazLang.Get("mog_kw_music")])
            )
        );
    }

    private static OptionFragment Screen()
    {
        Profile profile = ProfileManager.CurrentProfile;
        Camera camera = Client.Game.Scene.Camera;
        int cameraZoomCount = (int)((camera.ZoomMax - camera.ZoomMin) / camera.ZoomStep);
        int cameraZoomIndex = cameraZoomCount - (int)((camera.ZoomMax - camera.Zoom) / camera.ZoomStep);
        float? scale = null;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_general_screen", "Screen") },
            Option.Checkbox(
                TazLang.Get("mog_videotab_gamewindow_fullscreen"),
                new Accessor<bool>(
                    () => profile.WindowBorderless,
                    newValue =>
                    {
                        profile.WindowBorderless = newValue;
                        Client.Game.SetWindowBorderless(newValue);
                    }
                ),
                search: new SearchMetadata(TazLang.Get("mog_videotab_gamewindow_fullscreen"), Keywords: [TazLang.Get("mog_kw_fullscreen"), TazLang.Get("mog_kw_borderless")])
            ),
            Option.Slider(
                TazLang.Get("mog_videotab_zoom_defaultzoom"),
                0,
                cameraZoomCount,
                new Accessor<float>(() => cameraZoomIndex, f =>
                {
                    profile.DefaultScale = camera.Zoom = (int)f * camera.ZoomStep + camera.ZoomMin;
                }),
                search: new SearchMetadata(TazLang.Get("mog_videotab_zoom_defaultzoom"), Keywords: [TazLang.Get("mog_kw_zoom")])
            ),
            MouseWheelZoom(),
            Option.Checkbox(
                TazLang.Get("mog_videotab_zoom_returndefaultzoom"),
                new Accessor<bool>(() => profile.RestoreScaleAfterUnpressCtrl),
                search: new SearchMetadata(TazLang.Get("mog_videotab_zoom_returndefaultzoom"), Keywords: [TazLang.Get("mog_kw_restore"), TazLang.Get("mog_kw_ctrl")])
            ),
            OptionsUi.Horizontal(
                Option.Slider(
                    TazLang.Get("mog_videotab_zoom_globalscaling"),
                    50,
                    Client.Game.MaxRenderScale * 100,
                    new Accessor<float>(
                        () => Client.Game.RenderScale * 100,
                        newValue =>
                        {
                            scale = Math.Clamp(newValue / 100, 0.5f, Client.Game.MaxRenderScale);
                        }
                    ),
                    search: new SearchMetadata(TazLang.Get("mog_videotab_zoom_globalscaling"), Keywords: [TazLang.Get("mog_kw_global"), TazLang.Get("mog_kw_scale")])
                ),
                Option.Button(
                    TazLang.Get("mog_apply"),
                    () =>
                    {
                        if (scale != null)
                        {
                            Client.Game.SetScale(scale.Value);
                            ProfileManager.GlobalSettings.GlobalScale = scale.Value;
                        }
                    },
                    search: new SearchMetadata(TazLang.Get("mog_apply"))
                )
            )
        );
    }

    private static OptionFragment Movement()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_general_movement", "Movement") },
            Option.Checkbox(
                TazLang.Get("mog_movementtab_usewasdmovement"),
                new Accessor<bool>(() => ProfileManager.GlobalSettings.UseWASDInsteadArrowKeys),
                search: new SearchMetadata(TazLang.Get("mog_movementtab_usewasdmovement"), Keywords: [TazLang.Get("mog_kw_wasd"), TazLang.Get("mog_kw_keyboard")])
            ),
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

    /// <summary>
    ///     The mousewheel zoom toggle, whose label and tooltip name the key the zoom modifier is bound
    ///     to. The binding is read as the entry is built, so a rebind shows once the tab is reopened.
    /// </summary>
    /// <returns>The entry.</returns>
    private static OptionEntry MouseWheelZoom()
    {
        HotKeyEntry zoomHotkeyModifier = HotKeys.Get(HotKeyRegistrar.ZoomScrollId);
        string label, tooltip;

        if (zoomHotkeyModifier?.Enabled ?? false)
        {
            string hotkeyBindingStr = zoomHotkeyModifier.Binding.Describe();
            label = TazLang.GetEx(
                "mog_videotab_zoom_zoomwheel_hotkey",
                "Enable mousewheel zoom when holding {0}",
                [hotkeyBindingStr]
            );
            tooltip = TazLang.GetEx(
                "mog_videotab_zoom_zoomwheel_hotkey_tooltip",
                "When holding the {0} key, use the mouse wheel to zoom in/out",
                [hotkeyBindingStr]
            );
        }
        else
        {
            label = TazLang.Get("mog_videotab_zoom_zoomwheel_no_hotkey");
            tooltip = TazLang.Get("mog_videotab_zoom_zoomwheel_no_hotkey_tooltip");
        }

        return Option.Checkbox(
            label,
            new Accessor<bool>(() => ProfileManager.CurrentProfile.EnableMousewheelScaleZoom),
            tooltip,
            // Labelled with the caption actually rendered, binding and all: the highlight cue matches
            // a widget by its visible name, so the undecorated string found nothing to point at. It
            // stays a keyword, so the generic phrasing still matches.
            new SearchMetadata(
                label,
                Keywords: [TazLang.Get("mog_kw_wheel"), TazLang.Get("mog_videotab_zoom_zoomwheel_no_hotkey")]
            )
        );
    }
}
