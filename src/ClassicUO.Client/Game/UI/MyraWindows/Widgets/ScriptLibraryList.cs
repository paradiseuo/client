#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ClassicUO.Configuration;
using ClassicUO.Game.Managers;
using ClassicUO.Game.UI.MyraWindows.Theme;
using ClassicUO.LegionScripting;
using ClassicUO.Utility.Logging;
using Microsoft.Xna.Framework;
using Myra.Graphics2D.UI;

namespace ClassicUO.Game.UI.MyraWindows.Widgets;

/// <summary>The shard's shared scripts, listed under the player's own in the Scripts window.</summary>
internal sealed class ScriptLibraryList : IDisposable
{
    // Keeps these categories apart from the player's own groups in the saved settings. No folder can have a colon on Windows.
    private const string FOLD_KEY_PREFIX = "library:";
    private const string INDENT = "   ";

    /// <summary>How wide the buttons and the name are, so every description starts at the same place.</summary>
    private const int NAME_WIDTH = 320;

    /// <summary>Saves whether the category that holds the skill categories is open, whatever its name is.</summary>
    private const string SKILL_TRAINING_KEY = "skill training";

    private readonly Action _rebuild;
    private readonly Action<(string Label, Action Action)[]> _showMenu;
    private readonly HashSet<string> _fetching = [];

    private List<LibraryEntry>? _entries;
    private bool _listFailed;
    private bool _isDisposed;

    /// <summary>Creates an empty list. Call <see cref="Load"/> to fill it.</summary>
    /// <param name="rebuild">Draws the whole window's list again, which calls <see cref="AddTo"/>.</param>
    /// <param name="showMenu">Shows a menu at the cursor.</param>
    public ScriptLibraryList(Action rebuild, Action<(string Label, Action Action)[]> showMenu)
    {
        _rebuild = rebuild;
        _showMenu = showMenu;
    }

    /// <summary>Drops the results of any request still under way.</summary>
    public void Dispose() => _isDisposed = true;

    /// <summary>Fetches the list, and draws it when it arrives. The old list stays until then.</summary>
    /// <param name="refresh">Whether to ask GitHub even when the list is recent.</param>
    public void Load(bool refresh = false)
    {
        _listFailed = false;

        Task.Run(async () =>
        {
            List<LibraryEntry>? entries = null;

            try
            {
                entries = await ScriptLibrary.GetEntriesAsync(refresh);
            }
            catch (Exception e)
            {
                Log.Error($"Couldn't list the scripts: {e.Message}");
            }

            MainThreadQueue.EnqueueAction(() =>
            {
                if (_isDisposed)
                    return;

                _entries = entries ?? _entries;
                _listFailed = entries == null;
                _rebuild();
            });
        });
    }

    /// <summary>Adds the scripts to a panel, by category.</summary>
    /// <param name="panel">The panel to add to.</param>
    /// <param name="searchFilter">Text that a script's name or purpose has to contain, or nothing for every script.</param>
    public void AddTo(VerticalStackPanel panel, string searchFilter)
    {
        if (_listFailed)
        {
            AddMessage(panel, TazLang.Get("scriptlibrary_list_failed", "Couldn't reach GitHub to list the scripts."), Color.OrangeRed);
            panel.Widgets.Add(new MyraButton(TazLang.Get("scriptlibrary_retry", "Retry"), () =>
            {
                Load();
                _rebuild();
            }));
        }
        else if (_entries == null)
            AddMessage(panel, TazLang.Get("scriptlibrary_loading", "Loading scripts..."), Color.White);

        if (_entries == null)
            return;

        string search = searchFilter.Trim();
        List<LibraryEntry> matches = _entries
            .Where(entry => entry.Name.Contains(search, StringComparison.OrdinalIgnoreCase)
                || entry.Purpose.Contains(search, StringComparison.OrdinalIgnoreCase))
            .ToList();

        (List<(string Name, List<LibraryEntry> Entries)> skills, List<(string Name, List<LibraryEntry> Entries)> others) =
            LibraryCategories.Sort(matches, GetSkillGroups());

        // A search shows its matches even in a category that was closed.
        bool isSearching = search.Length > 0;

        if (skills.Count > 0)
        {
            bool isFolded = !isSearching && IsFolded(SKILL_TRAINING_KEY);
            AddCategoryRow(panel, TazLang.Get("scriptlibrary_skill_training", "Skill Training"), SKILL_TRAINING_KEY, isFolded, 0);

            if (!isFolded)
                AddCategories(panel, skills, isSearching, 1);
        }

        AddCategories(panel, others, isSearching, 0);
    }

    /// <summary>Adds categories to a panel, with the scripts of the open ones.</summary>
    /// <param name="panel">The panel to add to.</param>
    /// <param name="categories">Each category's name and scripts.</param>
    /// <param name="isSearching">Whether to show every category open.</param>
    /// <param name="depth">How many categories these are inside of.</param>
    private void AddCategories(
        VerticalStackPanel panel,
        List<(string Name, List<LibraryEntry> Entries)> categories,
        bool isSearching,
        int depth
    )
    {
        foreach ((string name, List<LibraryEntry> entries) in categories)
        {
            bool isFolded = !isSearching && IsFolded(name);
            AddCategoryRow(panel, name, name, isFolded, depth);

            if (isFolded)
                continue;

            foreach (LibraryEntry entry in entries)
                AddEntryRow(panel, entry, depth + 1);
        }
    }

    private static HorizontalStackPanel CreateRow(int depth)
    {
        var row = new HorizontalStackPanel { Spacing = 4, VerticalAlignment = VerticalAlignment.Center };

        for (int i = 0; i < depth; i++)
            row.Widgets.Add(new MyraLabel(INDENT, MyraLabel.TextStyle.P));

        return row;
    }

    /// <summary>Reads the skills window's categories, which players can rearrange.</summary>
    private static List<(string Name, HashSet<int> Skills)> GetSkillGroups()
    {
        var groups = new List<(string Name, HashSet<int> Skills)>();

        foreach (SkillsGroup group in World.Instance?.SkillsGroupManager?.Groups ?? [])
        {
            var skills = new HashSet<int>();

            for (int i = 0; i < group.Count; i++)
                skills.Add(group.GetSkill(i));

            groups.Add((group.Name, skills));
        }

        return groups;
    }

    private static bool IsFolded(string foldKey) =>
        LegionScripting.LegionScripting.LScriptSettings.GroupCollapsed.GetValueOrDefault(FOLD_KEY_PREFIX + foldKey, true);

    private static void AddMessage(VerticalStackPanel panel, string text, Color color) =>
        panel.Widgets.Add(new MyraLabel(text, MyraLabel.TextStyle.P) { TextColor = color });

    private void AddCategoryRow(VerticalStackPanel panel, string name, string foldKey, bool isFolded, int depth)
    {
        HorizontalStackPanel row = CreateRow(depth);
        var label = new MyraLabel(name, MyraLabel.TextStyle.P);
        label.TouchDown += (_, _) => Toggle();

        row.Widgets.Add(new IconButton(isFolded ? "⮞" : "⮟", Toggle, glyphSize: StyleConstantsDefaults.RESET_ICON_FONT_SIZE));
        row.Widgets.Add(label);
        panel.Widgets.Add(row);

        void Toggle()
        {
            LegionScripting.LegionScripting.LScriptSettings.GroupCollapsed[FOLD_KEY_PREFIX + foldKey] = !isFolded;
            _rebuild();
        }
    }

    private void AddEntryRow(VerticalStackPanel panel, LibraryEntry entry, int depth)
    {
        bool isPlaying = ScriptLibrary.IsPlaying(entry);
        HorizontalStackPanel row = CreateRow(depth);

        row.Widgets.Add(new MyraButton("...", () => _showMenu(
        [
            (TazLang.Get("scriptlibrary_view", "View"), () => Fetch(entry, text => View(entry, text))),
            (TazLang.Get("scriptlibrary_save_copy", "Save a Copy"), () => Fetch(entry, text => ScriptLibrary.SaveCopy(entry.FileName, text)))
        ])));
        row.Widgets.Add(isPlaying
            ? new MyraButton(TazLang.Get("scriptmanager_stopbutton", "Stop"), () => ScriptLibrary.Stop(entry))
            : new MyraButton(TazLang.Get("scriptmanager_playbutton", "Play"), () => Fetch(entry, text => ScriptLibrary.Play(entry, text))));

        var name = new MyraLabel(entry.Name, MyraLabel.TextStyle.P);

        if (isPlaying)
            name.TextColor = Color.LightGreen;

        row.Widgets.Add(name);

        var line = new MyraGrid { HorizontalAlignment = HorizontalAlignment.Stretch };
        line.AddColumn(new Proportion(ProportionType.Pixels, NAME_WIDTH));
        line.AddColumn(new Proportion(ProportionType.Fill));
        line.AddWidget(row, 0, 0);
        line.AddWidget(CreateDescription(entry), 0, 1);
        panel.Widgets.Add(line);
    }

    /// <summary>What a script does, with how to use it on the line below.</summary>
    private static VerticalStackPanel CreateDescription(LibraryEntry entry)
    {
        var lines = new VerticalStackPanel { VerticalAlignment = VerticalAlignment.Center };

        if (entry.Purpose.Length > 0)
            lines.Widgets.Add(new MyraLabel(entry.Purpose, MyraLabel.TextStyle.P));

        if (entry.Directions.Length > 0)
            lines.Widgets.Add(new MyraLabel(entry.Directions, MyraLabel.TextStyle.H5) { TextColor = MyraTheme.Current.DisabledText });

        return lines;
    }

    /// <summary>Opens a script in the editor, where saving keeps the changes as a copy among the player's own.</summary>
    /// <param name="entry">The script to open.</param>
    /// <param name="text">Its text.</param>
    private static void View(LibraryEntry entry, string text)
    {
        var script = new LibraryScriptFile(World.Instance, entry);
        script.SetSource(text);
        _ = new ScriptEditorWindow(script);
    }

    /// <summary>Fetches a script's current text and hands it over on the main thread.</summary>
    /// <param name="entry">The script to fetch. A second request for it is ignored until the first one ends.</param>
    /// <param name="onFetched">What to do with the text.</param>
    private void Fetch(LibraryEntry entry, Action<string> onFetched)
    {
        if (!_fetching.Add(entry.Path))
            return;

        Task.Run(async () =>
        {
            string? text = null;

            try
            {
                text = await ScriptLibrary.GetSourceAsync(entry);
            }
            catch (Exception e)
            {
                Log.Error($"Couldn't fetch {entry.Path}: {e.Message}");
            }

            MainThreadQueue.EnqueueAction(() =>
            {
                _fetching.Remove(entry.Path);

                if (_isDisposed)
                    return;

                if (text != null)
                    onFetched(text);
                else
                {
                    GameActions.Print(
                        World.Instance,
                        TazLang.GetEx("scriptlibrary_fetch_failed", "Couldn't reach GitHub to load {0}.", [entry.Name]),
                        Constants.HUE_ERROR
                    );
                }
            });
        });
    }
}
