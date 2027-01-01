#nullable enable
using ClassicUO.Configuration;
using ClassicUO.Game.Managers;
using ClassicUO.Game.UI.Controls;
using ClassicUO.Game.UI.MyraWindows.Widgets;

namespace ClassicUO.Game.UI.MyraWindows;

/// <summary>Every key that does something, where each can be changed.</summary>
public class HotkeysWindow : MyraControl
{
    private const uint REFRESH_DELAY = 250;

    private readonly HotkeysContent _content = new();
    private uint _nextRefresh;

    public HotkeysWindow() : base(TazLang.Get("hotkeyswindow_title", "Hotkeys - Every key that does something"))
    {
        CanBeSaved = true;
        SetRootContent(_content.Root);
        CenterInViewPort();
    }

    /// <summary>Opens the window, or brings it forward when it's already open.</summary>
    public static void Show()
    {
        foreach (IGui gump in UIManager.Gumps)
        {
            if (gump is HotkeysWindow { IsDisposed: false, IsClosing: false } window)
            {
                window.SetInScreen();
                window.BringOnTop();
                return;
            }
        }

        UIManager.Add(new HotkeysWindow());
    }

    /// <inheritdoc/>
    public override void Update()
    {
        base.Update();

        if (IsDisposed || Time.Ticks < _nextRefresh)
            return;

        _nextRefresh = Time.Ticks + REFRESH_DELAY;
        _content.Refresh();
    }

    /// <inheritdoc/>
    public override void Dispose()
    {
        _content.CloseCapture();
        base.Dispose();
    }
}
