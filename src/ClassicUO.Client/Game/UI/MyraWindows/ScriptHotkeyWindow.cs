using ClassicUO.Configuration;
using ClassicUO.Game.Managers;
using ClassicUO.Game.Managers.Hotkeys;
using ClassicUO.Game.UI.Controls;
using ClassicUO.Game.UI.MyraWindows.Widgets;
using ClassicUO.Game.UI.MyraWindows.Widgets.HotkeyInput;
using ClassicUO.LegionScripting;
using Microsoft.Xna.Framework;
using Myra.Graphics2D;
using Myra.Graphics2D.UI;

namespace ClassicUO.Game.UI.MyraWindows;

/// <summary>
/// Small window for assigning (or clearing) the hotkey bound to a Legion script. Reuses the central
/// <see cref="HotkeyInput"/> widget for capture/describe and persists the binding through
/// <see cref="ScriptHotkeysManager"/>. Pressing the hotkey in game toggles the script.
/// </summary>
public class ScriptHotkeyWindow : MyraControl
{
    /// <summary>Opens the window for a script.</summary>
    /// <param name="id">The script's relative path, or its <see cref="LibraryEntry.Id"/> if it's shared.</param>
    /// <param name="displayName">The script's name.</param>
    /// <param name="path">Where the script is, shown under the name.</param>
    public ScriptHotkeyWindow(string id, string displayName, string path) : base("Set Script Hotkey")
    {
        var layout = new VerticalStackPanel { Spacing = 8, Padding = new Thickness(8) };

        layout.Widgets.Add(new MyraLabel($"Hotkey for '{displayName}'", MyraLabel.TextStyle.H3));
        layout.Widgets.Add(new MyraLabel(path, MyraLabel.TextStyle.P) { TextColor = Color.Gray });
        layout.Widgets.Add(new MyraLabel("Pressing this hotkey toggles the script on/off.", MyraLabel.TextStyle.P));

        // Key, mouse-button and controller bindings can all toggle the script; wheel and
        // modifier-only captures are rejected by SetBinding since they can't reliably toggle.
        var input = new HotkeyInput(
            existingSelection: ScriptHotkeysManager.GetBinding(id),
            onSelectionChanged: e => ScriptHotkeysManager.SetBinding(id, e.NewValue),
            capturesMouseEvents: true);
        layout.Widgets.Add(input);

        var btnRow = new HorizontalStackPanel { Spacing = 8, HorizontalAlignment = HorizontalAlignment.Right };
        btnRow.Widgets.Add(new MyraButton("Close", () => _disposeRequested = true));
        layout.Widgets.Add(btnRow);

        SetRootContent(layout);
        CenterInViewPort();
        UIManager.Add(this);
        BringOnTop();
    }

    /// <summary>What a menu calls the way here, with the script's hotkey if it has one.</summary>
    /// <param name="id">The script's relative path, or its <see cref="LibraryEntry.Id"/> if it's shared.</param>
    /// <returns>The label.</returns>
    internal static string GetMenuLabel(string id)
    {
        HotkeyBinding hotkey = ScriptHotkeysManager.GetBinding(id);

        return hotkey.IsEmpty
            ? TazLang.Get("scriptmanager_sethotkey", "Set Hotkey")
            : TazLang.Get("scriptmanager_sethotkey_bound", [hotkey.Describe()]);
    }
}
