using System;
using ClassicUO.Common;
using ClassicUO.Configuration;
using ClassicUO.Game.Managers.Hotkeys;
using ClassicUO.Game.UI.MyraWindows.Widgets;
using ClassicUO.Renderer;

namespace ClassicUO.Game.UI.MyraWindows.Options.Pages;

/// <summary>Options: the size, zoom, and frame rate of the game.</summary>
internal static class GameWindowPage
{
    /// <summary>Returns every section of the page.</summary>
    internal static IOptionSource GetContent() =>
        OptionsUi.Page(
            Window(),
            Zoom(),
            FrameRate()
        );

    private static OptionFragment Window()
    {
        Profile profile = ProfileManager.CurrentProfile;
        float? scale = null;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_gamewindow_window", "Window") },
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

    private static OptionFragment Zoom()
    {
        Profile profile = ProfileManager.CurrentProfile;
        Camera camera = Client.Game.Scene.Camera;
        int cameraZoomCount = (int)((camera.ZoomMax - camera.ZoomMin) / camera.ZoomStep);
        int cameraZoomIndex = cameraZoomCount - (int)((camera.ZoomMax - camera.Zoom) / camera.ZoomStep);

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_gamewindow_zoom", "Zoom") },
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
            )
        );
    }

    private static OptionFragment FrameRate()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_gamewindow_framerate", "Frame Rate") },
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
            )
        );
    }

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
