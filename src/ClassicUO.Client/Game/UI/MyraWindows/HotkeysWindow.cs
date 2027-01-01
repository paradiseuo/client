#nullable enable
using ClassicUO.Common;
using ClassicUO.Configuration;
using ClassicUO.Game.Managers;
using ClassicUO.Game.UI.Controls;
using ClassicUO.Game.UI.Controls.ResizableComponents;
using ClassicUO.Game.UI.MyraWindows.Widgets;
using Microsoft.Xna.Framework;

namespace ClassicUO.Game.UI.MyraWindows;

/// <summary>Every key that does something, where each can be changed.</summary>
public class HotkeysWindow : MyraControl
{
    private const uint REFRESH_DELAY = 250;
    private const int MIN_WIDTH = 600;
    private const int MIN_HEIGHT = 260;

    private static readonly Point _defaultSize = new(740, 520);

    private readonly HotkeysContent _content = new();
    private uint _nextRefresh;

    public HotkeysWindow() : base(TazLang.Get("hotkeyswindow_title", "Hotkeys - Every key that does something"))
    {
        CanBeSaved = true;

        // Set before the content, which the window wraps for scrolling as it's added. Only the table scrolls.
        _rootWindow.Props.Resize.ScrollerMode = ScrollViewerMode.None;
        _rootWindow.Props.Resize.MinWidth = MIN_WIDTH;
        _rootWindow.Props.Resize.MinHeight = MIN_HEIGHT;
        _rootWindow.Props.DefaultSize = _defaultSize;
        _rootWindow.Props.InitialSizeStore = new Accessor<Point?>(
            () => ProfileManager.CurrentProfile?.HotkeysWindowSize,
            size => ProfileManager.CurrentProfile?.HotkeysWindowSize = size
        );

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

        if (IsDisposed)
            return;

        _content.FitToSpace();

        if (Time.Ticks < _nextRefresh)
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
