#nullable enable

using System;
using ClassicUO.Assets;
using ClassicUO.Configuration;
using ClassicUO.Game.Data;
using ClassicUO.Game.GameObjects;
using ClassicUO.Game.UI.Controls;
using ClassicUO.Input;
using ClassicUO.Renderer;
using ClassicUO.Utility;

namespace ClassicUO.Game.UI.Gumps;

/// <summary>
/// The rows of effect icons above a health bar, filled from the bottom up. It follows its bar, and closes with it.
/// </summary>
internal sealed class HealthBarShelf : Gump
{
    private const int CELL_SIZE = 32;
    private const int GAP = 2;

    private readonly BaseHealthBarGump _bar;
    private MobileEffects? _shown;
    private int _shownVersion;

    /// <summary>Creates the shelf of a health bar.</summary>
    /// <param name="world">The world the bar belongs to.</param>
    /// <param name="bar">The bar to sit on.</param>
    public HealthBarShelf(World world, BaseHealthBarGump bar) : base(world, 0, 0)
    {
        _bar = bar;
        CanMove = false;
        AcceptMouseInput = false;
        CanCloseWithRightClick = false;
        WantUpdateSize = false;

        Refresh();
    }

    /// <inheritdoc/>
    public override void Update()
    {
        base.Update();

        if (!IsDisposed)
            Refresh();
    }

    private void Refresh()
    {
        MobileEffects? effects = _bar.IsDisposed || !_bar.IsShelfOpen ? null : _bar.GetEffects();

        if (effects == null)
        {
            Dispose();

            return;
        }

        if (effects != _shown || effects.Version != _shownVersion)
            Fill(effects);

        X = _bar.X;
        Y = _bar.Y - Height - GAP;

        if (Y < 0)
            Y = _bar.Y + _bar.Height + GAP;
    }

    private void Fill(MobileEffects effects)
    {
        Clear();
        _shown = effects;
        _shownVersion = effects.Version;

        int columns = Math.Max(1, _bar.Width / CELL_SIZE);
        int rows = (effects.Icons.Count + columns - 1) / columns;

        Width = columns * CELL_SIZE;
        Height = rows * CELL_SIZE;

        for (int i = 0; i < effects.Icons.Count; i++)
            Add(new ShelfIcon(effects.Icons[i], i % columns * CELL_SIZE, Height - (i / columns + 1) * CELL_SIZE));
    }

    /// <summary>One effect: its icon, with the time left on it and its description as the tooltip.</summary>
    private sealed class ShelfIcon : GumpPic
    {
        private const int TEXT_HEIGHT = 14;
        private const byte SMALL_FONT = 2;

        private readonly BuffIcon _icon;
        private readonly RenderedText _time;
        private long _nextRefresh;

        public ShelfIcon(BuffIcon icon, int x, int y) : base(x, y, icon.Graphic, 0)
        {
            _icon = icon;
            _time = RenderedText.Create(string.Empty, 0xFFFF, SMALL_FONT, true, FontStyle.BlackBorder);
            CanMove = false;
            ContainsByBounds = true;
            SetTooltip(icon.Text);
        }

        /// <inheritdoc/>
        public override void Update()
        {
            base.Update();

            if (IsDisposed || _icon.Timer == MobileEffects.NO_END || Time.Ticks < _nextRefresh)
                return;

            _nextRefresh = Time.Ticks + 1000;

            var left = TimeSpan.FromMilliseconds(Math.Max(0, _icon.Timer - Time.Ticks));

            _time.Text = left.TotalMinutes >= 1 ? $"{(int)left.TotalMinutes}:{left.Seconds:00}" : $"{left.Seconds}";
            SetTooltip(string.Format(TazLang.Get("time_left"), _icon.Text, left.Hours, left.Minutes, left.Seconds));
        }

        /// <inheritdoc/>
        public override bool Draw(UltimaBatcher2D batcher, int x, int y)
        {
            if (IsDisposed)
                return false;

            base.Draw(batcher, x, y);
            _time.Draw(batcher, x + (Width - _time.Width) / 2, y + Height - TEXT_HEIGHT);

            return true;
        }

        /// <inheritdoc/>
        public override void Dispose()
        {
            _time?.Destroy();
            base.Dispose();
        }
    }
}

/// <summary>The gem in a health bar's corner that opens and closes its <see cref="HealthBarShelf"/>.</summary>
internal sealed class HealthBarShelfHandle : GumpPic
{
    private const ushort CLOSED = 0x845;
    private const ushort OPEN = 0x846;

    private readonly BaseHealthBarGump _bar;

    /// <summary>Creates the handle of a health bar.</summary>
    /// <param name="bar">The bar it opens the shelf of.</param>
    public HealthBarShelfHandle(BaseHealthBarGump bar) : base(0, 0, bar.IsShelfOpen ? OPEN : CLOSED, 0)
    {
        _bar = bar;
        CanMove = false;
        ContainsByBounds = true;
        SetTooltip(TazLang.Get("healthbar_shelf", "Show or hide effects"));
    }

    /// <inheritdoc/>
    public override ClickPriority Priority { get; set; } = ClickPriority.High;

    /// <summary>Keeps the click from the bar, which would target or select whoever it belongs to.</summary>
    public override void OnMouseDown(int x, int y, MouseButtonType button)
    {
        if (button != MouseButtonType.Left)
            base.OnMouseDown(x, y, button);
    }

    /// <inheritdoc/>
    public override void OnMouseUp(int x, int y, MouseButtonType button)
    {
        // Alt-clicking the corner locks the bar.
        if (button != MouseButtonType.Left || Keyboard.Alt)
        {
            base.OnMouseUp(x, y, button);

            return;
        }

        _bar.IsShelfOpen = !_bar.IsShelfOpen;
        Graphic = _bar.IsShelfOpen ? OPEN : CLOSED;
    }

    /// <summary>Two quick clicks open and close the shelf, instead of attacking.</summary>
    public override bool OnMouseDoubleClick(int x, int y, MouseButtonType button) => true;
}
