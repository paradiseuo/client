#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ClassicUO.Assets;
using ClassicUO.Configuration;
using ClassicUO.Game.Managers;
using ClassicUO.Game.UI.Controls;
using ClassicUO.Game.UI.MyraWindows.Widgets;
using ClassicUO.LegionScripting;
using ClassicUO.Utility.Logging;
using Microsoft.Xna.Framework;
using Myra.Graphics2D.UI;

namespace ClassicUO.Game.UI.MyraWindows;

/// <summary>Lists the shard's shared macros, and runs them straight from the macros repository.</summary>
public class MacroLibraryWindow : MyraControl
{
    private const int LIST_WIDTH = 460;
    private const int LIST_HEIGHT = 400;
    private const int PREVIEW_WIDTH = 700;
    private const int PREVIEW_HEIGHT = 300;
    private const int PREVIEW_FONT_SIZE = 18;

    private readonly VerticalStackPanel _listPanel = new() { Spacing = 2 };
    private readonly VerticalStackPanel _previewPanel = new() { Spacing = MyraStyle.STANDARD_SPACING, Visible = false };
    private readonly MyraLabel _previewTitle = new("", MyraLabel.TextStyle.H2);
    private readonly HashSet<string> _collapsedFolders = [];
    private readonly HashSet<string> _fetching = [];

    private MyraInputBox _previewText = null!;
    private List<LibraryMacro>? _macros;
    private string _searchFilter = "";
    private bool _listFailed;

    public MacroLibraryWindow() : base(TazLang.Get("macrolibrary_title", "Macro Library"))
    {
        CanBeSaved = true;
        Build();
        CenterInViewPort();
        LoadList();

        LegionScripting.LegionScripting.ScriptStarted += OnScriptChanged;
        LegionScripting.LegionScripting.ScriptStopped += OnScriptChanged;
    }

    /// <summary>Opens the window, or brings it forward when it's already open.</summary>
    public static void Show()
    {
        foreach (IGui gump in UIManager.Gumps)
        {
            if (gump is MacroLibraryWindow { IsDisposed: false } window)
            {
                window.BringOnTop();
                return;
            }
        }

        UIManager.Add(new MacroLibraryWindow());
    }

    public override void Dispose()
    {
        LegionScripting.LegionScripting.ScriptStarted -= OnScriptChanged;
        LegionScripting.LegionScripting.ScriptStopped -= OnScriptChanged;
        base.Dispose();
    }

    private void OnScriptChanged(object? sender, ScriptFile script)
    {
        if (script is LibraryScriptFile)
            RebuildList();
    }

    private void Build()
    {
        var root = new VerticalStackPanel { Spacing = MyraStyle.STANDARD_SPACING };

        var searchBox = new MyraInputBox { HintText = TazLang.Get("macrolibrary_search_hint", "Search..."), Width = 180 };
        searchBox.TextChangedByUser += (_, _) =>
        {
            _searchFilter = searchBox.Text ?? "";
            RebuildList();
        };
        root.Widgets.Add(searchBox);
        root.Widgets.Add(new ScrollViewer { MinWidth = LIST_WIDTH, Height = LIST_HEIGHT, Content = _listPanel });

        BuildPreview();
        root.Widgets.Add(_previewPanel);

        SetRootContent(root);
    }

    private void BuildPreview()
    {
        _previewText = new MyraInputBox
        {
            Readonly = true,
            Multiline = true,
            Wrap = true,
            Width = PREVIEW_WIDTH,
            Font = TrueTypeLoader.Instance.GetFont(EmbeddedFontNames.ROBOTO_MONO, PREVIEW_FONT_SIZE),
            VerticalAlignment = VerticalAlignment.Stretch
        };

        var header = new HorizontalStackPanel { Spacing = MyraStyle.STANDARD_SPACING };
        header.Widgets.Add(_previewTitle);
        header.Widgets.Add(new MyraButton(
            TazLang.Get("macrolibrary_close_preview", "Close Preview"),
            () => _previewPanel.Visible = false
        ));

        _previewPanel.Widgets.Add(header);
        _previewPanel.Widgets.Add(new ScrollViewer { Height = PREVIEW_HEIGHT, Content = _previewText });
    }

    private void RebuildList()
    {
        _listPanel.Widgets.Clear();

        if (_listFailed)
        {
            AddMessage(TazLang.Get("macrolibrary_list_failed", "Couldn't reach GitHub to list the macros."), Color.OrangeRed);
            _listPanel.Widgets.Add(new MyraButton(TazLang.Get("macrolibrary_retry", "Retry"), LoadList));
            return;
        }

        if (_macros == null)
        {
            AddMessage(TazLang.Get("macrolibrary_loading", "Loading macros..."), Color.White);
            return;
        }

        bool isSearching = !string.IsNullOrWhiteSpace(_searchFilter);
        IEnumerable<LibraryMacro> matches = isSearching
            ? _macros.Where(macro => macro.Name.Contains(_searchFilter.Trim(), StringComparison.OrdinalIgnoreCase))
            : _macros;

        foreach (IGrouping<string, LibraryMacro> folder in matches.GroupBy(macro => macro.Folder))
        {
            // A search shows its matches even in a folder that was closed.
            bool isCollapsed = !isSearching && _collapsedFolders.Contains(folder.Key);
            AddFolderRow(folder.Key, isCollapsed);

            if (isCollapsed)
                continue;

            foreach (LibraryMacro macro in folder)
                AddMacroRow(macro);
        }

        if (_listPanel.Widgets.Count == 0)
            AddMessage(TazLang.Get("macrolibrary_none", "No macros found."), Color.White);
    }

    private void AddMessage(string text, Color color) =>
        _listPanel.Widgets.Add(new MyraLabel(text, MyraLabel.TextStyle.P) { TextColor = color });

    private void AddFolderRow(string folder, bool isCollapsed)
    {
        var row = new HorizontalStackPanel { Spacing = 4, VerticalAlignment = VerticalAlignment.Center };

        row.Widgets.Add(new IconButton(
            isCollapsed ? "⮞" : "⮟",
            () =>
            {
                if (!_collapsedFolders.Remove(folder))
                    _collapsedFolders.Add(folder);

                RebuildList();
            },
            glyphSize: StyleConstantsDefaults.RESET_ICON_FONT_SIZE
        ));
        row.Widgets.Add(new MyraLabel(folder, MyraLabel.TextStyle.H3));

        _listPanel.Widgets.Add(row);
    }

    private void AddMacroRow(LibraryMacro macro)
    {
        bool isPlaying = MacroLibrary.IsPlaying(macro);
        var row = new HorizontalStackPanel { Spacing = 4, VerticalAlignment = VerticalAlignment.Center };

        row.Widgets.Add(isPlaying
            ? new MyraButton(TazLang.Get("scriptmanager_stopbutton", "Stop"), () => MacroLibrary.Stop(macro))
            : new MyraButton(TazLang.Get("scriptmanager_playbutton", "Play"), () => Fetch(macro, text => MacroLibrary.Play(macro, text))));
        row.Widgets.Add(new MyraButton(TazLang.Get("macrolibrary_view", "View"), () => Fetch(macro, text => ShowPreview(macro, text))));
        row.Widgets.Add(new MyraButton(
            TazLang.Get("macrolibrary_save_copy", "Save a Copy"),
            () => Fetch(macro, text => MacroLibrary.SaveCopy(macro.FileName, text))
        ));

        var name = new MyraLabel(macro.Name, MyraLabel.TextStyle.P);

        if (isPlaying)
            name.TextColor = Color.LightGreen;

        row.Widgets.Add(name);
        _listPanel.Widgets.Add(row);
    }

    private void ShowPreview(LibraryMacro macro, string text)
    {
        _previewTitle.Text = macro.Name;
        _previewText.Text = text;
        _previewPanel.Visible = true;
    }

    private void LoadList()
    {
        _listFailed = false;
        RebuildList();

        Task.Run(async () =>
        {
            List<LibraryMacro>? macros = null;

            try
            {
                macros = await MacroLibrary.GetMacrosAsync();
            }
            catch (Exception e)
            {
                Log.Error($"Couldn't list the macros: {e.Message}");
            }

            MainThreadQueue.EnqueueAction(() =>
            {
                if (IsDisposed)
                    return;

                _macros = macros;
                _listFailed = macros == null;
                RebuildList();
            });
        });
    }

    /// <summary>Fetches a macro's current text and hands it over on the main thread.</summary>
    /// <param name="macro">The macro to fetch. A second request for it is ignored until the first one ends.</param>
    /// <param name="onFetched">What to do with the text.</param>
    private void Fetch(LibraryMacro macro, Action<string> onFetched)
    {
        if (!_fetching.Add(macro.Path))
            return;

        Task.Run(async () =>
        {
            string? text = null;

            try
            {
                text = await MacroLibrary.GetSourceAsync(macro);
            }
            catch (Exception e)
            {
                Log.Error($"Couldn't fetch {macro.Path}: {e.Message}");
            }

            MainThreadQueue.EnqueueAction(() =>
            {
                _fetching.Remove(macro.Path);

                if (IsDisposed)
                    return;

                if (text != null)
                    onFetched(text);
                else
                {
                    GameActions.Print(
                        World.Instance,
                        TazLang.GetEx("macrolibrary_fetch_failed", "Couldn't reach GitHub to load {0}.", [macro.Name]),
                        Constants.HUE_ERROR
                    );
                }
            });
        });
    }
}
