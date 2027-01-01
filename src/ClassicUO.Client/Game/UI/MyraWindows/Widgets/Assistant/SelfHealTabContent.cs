#nullable enable
using System;
using ClassicUO.Configuration;
using ClassicUO.Game.Managers;
using ClassicUO.Game.Managers.Hotkeys;
using ClassicUO.Game.UI.MyraWindows.Widgets;
using ClassicUO.Input;
using Myra.Graphics2D.UI;
using SDL3;

namespace ClassicUO.Game.UI.MyraWindows.Widgets.Assistant;

public static class SelfHealTabContent
{
    public static Widget Build()
    {
        Profile profile = ProfileManager.CurrentProfile;

        // The self-heal hotkey now lives in the central registry; this row edits the same entry
        // surfaced in the Hotkeys window. Mirror writes back to the legacy Profile fields so the
        // import seed stays consistent.
        HotKeyEntry entry = HotKeys.Get(SelfHealManager.SelfHealHotkeyId) ?? SelfHealManager.RegisterHotkey();

        SDL.SDL_Keycode capturedKey = SDL.SDL_Keycode.SDLK_UNKNOWN;
        SDL.SDL_Keymod capturedMod = SDL.SDL_Keymod.SDL_KMOD_NONE;
        Action? unsubscribe = null;

        var root = new VerticalStackPanel { Spacing = 6 };

        root.Widgets.Add(new MyraLabel("Self Heal", MyraLabel.TextStyle.H2));
        root.Widgets.Add(new MyraLabel(
            "Hold the key to cast Heal on yourself, or Cure when poisoned. Release it to stop.",
            MyraLabel.TextStyle.P));

        root.Widgets.Add(MyraCheckButton.CreateWithCallback(
            profile.SelfHeal_Enabled,
            b => profile.SelfHeal_Enabled = b,
            "Enable self heal", "Enable or disable the hold-to-heal hotkey"));

        string KeyDisplay()
        {
            if (entry.Binding.IsEmpty) return "None";
            string s = entry.Binding.Describe();
            return string.IsNullOrEmpty(s) ? "None" : s;
        }

        var keyLabel = new MyraLabel("Hotkey: " + KeyDisplay(), MyraLabel.TextStyle.P);
        root.Widgets.Add(keyLabel);

        var normalPanel = new HorizontalStackPanel { Spacing = 4 };
        var editPanel = new HorizontalStackPanel { Spacing = 4, Visible = false };

        void StopListening()
        {
            capturedKey = SDL.SDL_Keycode.SDLK_UNKNOWN;
            capturedMod = SDL.SDL_Keymod.SDL_KMOD_NONE;
            unsubscribe?.Invoke();
            unsubscribe = null;
            normalPanel.Visible = true;
            editPanel.Visible = false;
            keyLabel.Text = "Hotkey: " + KeyDisplay();
        }

        normalPanel.Widgets.Add(new MyraButton("Set", () =>
        {
            StopListening();
            capturedKey = SDL.SDL_Keycode.SDLK_UNKNOWN;
            capturedMod = SDL.SDL_Keymod.SDL_KMOD_NONE;
            normalPanel.Visible = false;
            editPanel.Visible = true;
            keyLabel.Text = "Press a key...";

            void Handler(string hotkey)
            {
                (capturedKey, capturedMod) = HotkeyUtil.ParseHotKeyString(hotkey);
                keyLabel.Text = "Press a key... " + KeysTranslator.TryGetKey(capturedKey, capturedMod);
            }

            Keyboard.KeyDownEvent += Handler;
            unsubscribe = () => Keyboard.KeyDownEvent -= Handler;
        }));
        normalPanel.Widgets.Add(new MyraButton("Clear", () =>
        {
            entry.Binding.Clear();
            profile.SelfHeal_Key = 0;
            profile.SelfHeal_Mod = 0;
            keyLabel.Text = "Hotkey: " + KeyDisplay();
        }));

        editPanel.Widgets.Add(new MyraButton("Apply", () =>
        {
            if (capturedKey != SDL.SDL_Keycode.SDLK_UNKNOWN)
            {
                entry.Binding = new HotkeyBinding(capturedKey, capturedMod);
                profile.SelfHeal_Key = (int)capturedKey;
                profile.SelfHeal_Mod = (int)capturedMod;
            }
            StopListening();
        }));
        editPanel.Widgets.Add(new MyraButton("Cancel", StopListening));

        root.Widgets.Add(normalPanel);
        root.Widgets.Add(editPanel);

        // Cure recheck delay: how long to wait for poison to clear before recasting Cure.
        root.Widgets.Add(new MyraLabel("Cure recheck delay (ms):", MyraLabel.TextStyle.P));
        root.Widgets.Add(LabeledHorizontalSlider.SliderWithLabel(
            "ms before recasting Cure if still poisoned",
            out _,
            v => profile.SelfHeal_CureVerifyMs = (int)v,
            min: 100, max: 2000, value: profile.SelfHeal_CureVerifyMs));

        // Interrupt retry delay: how fast to recast after a cast is disrupted (e.g. by damage).
        root.Widgets.Add(new MyraLabel("Interrupt retry delay (ms):", MyraLabel.TextStyle.P));
        root.Widgets.Add(LabeledHorizontalSlider.SliderWithLabel(
            "ms before recasting after a cast is interrupted",
            out _,
            v => profile.SelfHeal_InterruptRetryMs = (int)v,
            min: 0, max: 1000, value: profile.SelfHeal_InterruptRetryMs));

        return root;
    }
}
