#nullable enable
using ClassicUO.Configuration;
using ClassicUO.Game.Managers;
using ClassicUO.Game.UI.Controls;
using ClassicUO.Game.UI.MyraWindows.Widgets.Macros;

namespace ClassicUO.Game.UI.MyraWindows;

/// <summary>Builds and edits macros, the lists of actions that a key or a button sets off.</summary>
public class MacrosWindow : MyraControl
{
    public MacrosWindow() : base(TazLang.Get("macroswindow_title", "Macros - Short action sequences designed for keybinding"))
    {
        CanBeSaved = true;
        SetRootContent(MacrosContent.Build(this));
        CenterInViewPort();
    }

    /// <summary>Opens the window, or brings it forward when it's already open.</summary>
    public static void Show()
    {
        foreach (IGui gump in UIManager.Gumps)
        {
            if (gump is MacrosWindow { IsDisposed: false, IsClosing: false } window)
            {
                window.SetInScreen();
                window.BringOnTop();
                return;
            }
        }

        UIManager.Add(new MacrosWindow());
    }
}
