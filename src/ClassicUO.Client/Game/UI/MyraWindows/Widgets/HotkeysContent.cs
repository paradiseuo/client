#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using ClassicUO.Configuration;
using ClassicUO.Game.Managers;
using ClassicUO.Game.Managers.Hotkeys;
using ClassicUO.Game.UI.Controls;
using ClassicUO.Game.UI.Gumps;
using ClassicUO.Game.UI.MyraWindows.Theme;
using ClassicUO.Input;
using ClassicUO.LegionScripting;
using Myra.Graphics2D.UI;

namespace ClassicUO.Game.UI.MyraWindows.Widgets;

/// <summary>
/// The table inside <see cref="HotkeysWindow"/>: every registered hotkey, each action bar's cells that have one, and
/// every macro. Registered hotkeys are saved to hotkeys.json, cells with their bar, and macros to macros.xml.
/// </summary>
internal sealed class HotkeysContent
{
    private const int COLUMN_COUNT = 6;

    /// <summary>How many columns hold text, from the left: the name, the key, and what else uses it.</summary>
    private const int TEXT_COLUMN_COUNT = 3;

    private const int KEY_COLUMN_WIDTH = 120;
    private const int CONFLICT_COLUMN_WIDTH = 170;

    /// <summary>Kept clear on the table's right, for the scroll bar.</summary>
    private const int SCROLL_BAR_SPACE = 20;

    private sealed record HotkeyRow(string Group, string Name, Func<HotkeyBinding> GetBinding, Action<HotkeyBinding> Apply)
    {
        /// <summary>The registered hotkey, or null for a macro.</summary>
        public HotKeyEntry? Entry { get; init; }

        public bool IsEnabled => Entry?.Enabled != false;
        public bool ChecksConflicts => Entry?.CheckConflicts != false;
        public string FullName => $"{Name} ({Group})";
    }

    private readonly VerticalStackPanel _list = new() { Spacing = 1 };
    private readonly ScrollViewer _scroller;
    private readonly int[] _fittedWidths = new int[TEXT_COLUMN_COUNT];
    private MyraGrid? _grid;
    private HotkeyCaptureWindow? _capture;
    private string _shown = string.Empty;

    /// <summary>Creates the table with the hotkeys there are now.</summary>
    public HotkeysContent()
    {
        var resetAll = new MyraButton(TazLang.Get("hotkeyswindow_resetall", "Reset All"), ResetAll)
        {
            Tooltip = TazLang.Get(
                "hotkeyswindow_resetall_tooltip",
                "Put back every key that the game starts with. Action bars, macros, and scripts keep theirs."
            )
        };

        _scroller = new ScrollViewer { ShowHorizontalScrollBar = false, Content = _list };

        Root = new MyraGrid { RowSpacing = 6 };
        Root.AddColumn(new Proportion(ProportionType.Fill));
        Root.AddRow();
        Root.AddRow(new Proportion(ProportionType.Fill));
        Root.AddWidget(resetAll, 0, 0);
        Root.AddWidget(_scroller, 1, 0);

        Refresh();
    }

    /// <summary>The widget that holds everything.</summary>
    public MyraGrid Root { get; }

    /// <summary>
    /// Fits the table to the space it has. Cheap when nothing changed, so it can run every tick: the widths it goes by
    /// are only known once Myra has laid the window out.
    /// </summary>
    public void FitToSpace()
    {
        if (_grid == null || _scroller.Bounds.Width <= SCROLL_BAR_SPACE)
            return;

        int tableWidth = _scroller.Bounds.Width - SCROLL_BAR_SPACE;

        if (_grid.Width != tableWidth)
        {
            _grid.Width = tableWidth;
            return; // The columns have their new widths after the next layout.
        }

        for (int column = 0; column < TEXT_COLUMN_COUNT; column++)
            FitLabels(_grid, column);
    }

    /// <summary>Rebuilds the table if a hotkey changed, here or anywhere else.</summary>
    public void Refresh()
    {
        List<HotkeyRow> rows = CreateRows();
        string current = string.Join('\n', rows.Select(row => $"{row.FullName}\t{row.GetBinding().Describe()}\t{row.IsEnabled}"));

        if (current == _shown)
            return;

        _shown = current;
        Build(rows);
    }

    /// <summary>Closes the window that waits for a key, if it's open.</summary>
    public void CloseCapture()
    {
        if (_capture is { IsDisposed: false })
            _capture.Dispose();

        _capture = null;
    }

    // Myra measures a row as if each label had the whole table's width, so one that wraps gets the height of a single
    // line and loses the rest. Holding labels to their column's width gives the row its true height.
    private void FitLabels(MyraGrid grid, int column)
    {
        int width = grid.GetColumnWidth(column);

        if (width <= 0 || width == _fittedWidths[column])
            return;

        _fittedWidths[column] = width;

        foreach (Widget widget in grid.Widgets)
        {
            if (widget is MyraLabel && Grid.GetColumn(widget) == column && Grid.GetColumnSpan(widget) == 1)
                widget.MaxWidth = width;
        }
    }

    private void Build(List<HotkeyRow> rows)
    {
        _list.Widgets.Clear();
        Array.Clear(_fittedWidths);

        // Taken once, since each is compared with all the others.
        List<(HotkeyRow Row, HotkeyBinding Binding)> bindings = rows.Select(row => (row, row.GetBinding())).ToList();

        var grid = new MyraGrid { Width = _grid?.Width };
        grid.SetupWithHeaders(
            GridColumnInfo.Fill(TazLang.Get("hotkeyswindow_col_name", "Name")),
            GridColumnInfo.Auto(TazLang.Get("hotkeyswindow_col_key", "Key")),
            GridColumnInfo.Auto(TazLang.Get("hotkeyswindow_col_conflict", "Also Used By")),
            GridColumnInfo.Auto(string.Empty),
            GridColumnInfo.Auto(string.Empty),
            GridColumnInfo.Auto(TazLang.Get("hotkeyswindow_col_on", "On"))
        );

        // The name takes all the width that's left, so a wider window makes only that column wider.
        grid.ColumnsProportions[1] = new Proportion(ProportionType.Pixels, KEY_COLUMN_WIDTH);
        grid.ColumnsProportions[2] = new Proportion(ProportionType.Pixels, CONFLICT_COLUMN_WIDTH);

        string? group = null;
        int line = 1;

        foreach ((HotkeyRow row, HotkeyBinding binding) in bindings)
        {
            if (row.Group != group)
            {
                group = row.Group;
                grid.AddWidget(new MyraLabel(group, MyraLabel.TextStyle.H3), line++, 0, colspan: COLUMN_COUNT);
            }

            IEnumerable<string> conflicts = bindings
                .Where(other => !ReferenceEquals(other.Row, row) && Conflict(row, binding, other.Row, other.Binding))
                .Select(other => other.Row.FullName);

            grid.AddWidget(new MyraLabel(row.Name, MyraLabel.TextStyle.P), line, 0);
            grid.AddWidget(new MyraLabel(binding.Describe(), MyraLabel.TextStyle.P), line, 1);
            grid.AddWidget(
                new MyraLabel(string.Join(", ", conflicts), MyraLabel.TextStyle.P) { TextColor = MyraTheme.Current.Notice },
                line,
                2
            );
            grid.AddWidget(new MyraButton(TazLang.Get("hotkeyswindow_set", "Set"), () => StartCapture(row)), line, 3);
            grid.AddWidget(CreateMenuButton(row), line, 4);

            if (row.Entry is { } entry)
            {
                grid.AddWidget(
                    MyraCheckButton.CreateWithCallback(
                        entry.Enabled,
                        isOn => entry.Enabled = isOn,
                        null,
                        TazLang.Get("hotkeyswindow_on_tooltip", "Whether this hotkey works")
                    ),
                    line,
                    5
                );
            }

            line++;
        }

        _grid = grid;
        _list.Widgets.Add(grid);
    }

    private static bool Conflict(HotkeyRow row, HotkeyBinding binding, HotkeyRow other, HotkeyBinding otherBinding) =>
        !binding.IsEmpty
        && row.IsEnabled && other.IsEnabled
        && row.ChecksConflicts && other.ChecksConflicts
        && binding.Matches(otherBinding);

    private void StartCapture(HotkeyRow row)
    {
        if (_capture is { IsDisposed: false })
        {
            _capture.BringOnTop();
            return;
        }

        _capture = new HotkeyCaptureWindow(row.FullName, row.GetBinding(), row.Apply);
    }

    private static MyraButton CreateMenuButton(HotkeyRow row)
    {
        MyraButton? button = null;

        button = new MyraButton("...", () =>
        {
            var menu = new VerticalMenu();
            AddItem(menu, TazLang.Get("hotkeyswindow_clear", "Clear"), () => row.Apply(new HotkeyBinding()));

            if (row.Entry is { Default.IsEmpty: false } entry)
                AddItem(menu, TazLang.Get("hotkeyswindow_reset", "Reset"), entry.ResetToDefault);

            button?.Desktop?.ShowContextMenu(menu, Mouse.Position);
        });

        return button;
    }

    private static void AddItem(VerticalMenu menu, string text, Action action)
    {
        var item = new MenuItem { Text = text };
        item.Selected += (_, _) => action();
        menu.Items.Add(item);
    }

    private static void ResetAll()
    {
        foreach (HotKeyEntry entry in HotKeys.AllRegistered())
        {
            if (!entry.Default.IsEmpty)
                entry.ResetToDefault();
        }
    }

    private static List<HotkeyRow> CreateRows()
    {
        // Sorting keeps the order that equal ones came in, so each bar's cells and the movement keys stay in theirs.
        List<HotkeyRow> rows = HotKeys.AllRegistered()
            .Where(entry => !IsCell(entry) || entry.Binding is { IsEmpty: false })
            .OrderBy(GetRank)
            .ThenBy(entry => entry.Category, StringComparer.OrdinalIgnoreCase)
            .ThenBy(GetCell)
            .Select(CreateRow)
            .ToList();

        if (World.Instance?.Macros is { } macros)
        {
            int place = rows.FindIndex(row => GetRank(row.Entry!) > 3);

            rows.InsertRange(
                place < 0 ? rows.Count : place,
                macros.GetAllMacros().OrderBy(macro => macro.Name, StringComparer.OrdinalIgnoreCase).Select(macro => CreateRow(macros, macro))
            );
        }

        return rows;
    }

    private static int GetRank(HotKeyEntry entry) => IsCell(entry)
        ? 3
        : entry.Category switch
        {
            MovementHotkeys.CATEGORY => 0,
            HotKeyRegistrar.COMBAT_CATEGORY => 1,
            HotKeyRegistrar.CHAT_CATEGORY => 2,
            ScriptHotkeysManager.Category => 4,
            _ => 5
        };

    private static bool IsCell(HotKeyEntry entry) =>
        entry.Id.StartsWith(ActionBarGump.HotkeyIdPrefix, StringComparison.Ordinal)
        || entry.Id.StartsWith(CounterBarGump.HotkeyIdPrefix, StringComparison.Ordinal);

    private static int GetCell(HotKeyEntry entry) =>
        IsCell(entry) && int.TryParse(entry.Id.AsSpan(entry.Id.LastIndexOf(':') + 1), out int cell) ? cell : 0;

    private static HotkeyRow CreateRow(HotKeyEntry entry) => new(
        entry.Category ?? string.Empty,
        entry.Name,
        () => entry.Binding ?? new HotkeyBinding(),
        binding =>
        {
            entry.Binding = binding;

            if (IsCell(entry))
                RefreshBars();
        }
    )
    {
        Entry = entry
    };

    private static HotkeyRow CreateRow(MacroManager macros, Macro macro) => new(
        TazLang.Get("hotkeyswindow_macros", "Macros"),
        macro.Name,
        macro.GetBinding,
        binding =>
        {
            macro.ApplyBinding(binding);
            macros.Save();
        }
    );

    // The cells can show their keys.
    private static void RefreshBars()
    {
        foreach (IGui gump in UIManager.Gumps)
        {
            if (gump is ActionBarGump actionBar)
                actionBar.RefreshHotkeyLabels();
            else if (gump is CounterBarGump counterBar)
                counterBar.RefreshHotkeyLabels();
        }
    }
}
