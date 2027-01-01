#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using ClassicUO.Configuration;
using ClassicUO.Game;
using ClassicUO.Game.UI.MyraWindows;
using ClassicUO.Utility.Logging;

namespace ClassicUO.LegionScripting;

/// <summary>Lists, fetches, and runs the scripts in the shard's public <c>scripts</c> repository.</summary>
public static class ScriptLibrary
{
    /// <summary>The GitHub repository that holds the scripts.</summary>
    public const string REPO = "paradiseuo/scripts";

    // One small download has every script with its text, so a script starts without waiting for GitHub.
    private const string ARCHIVE_URL = $"https://codeload.github.com/{REPO}/zip/refs/heads/main";
    private const string BACKUP_FILE = "shared-scripts.zip";
    private const int MAX_COPIES = 1000;

    private static readonly TimeSpan _listLifetime = TimeSpan.FromMinutes(10);

    private static readonly HttpClient _httpClient = new()
    {
        Timeout = TimeSpan.FromSeconds(30),
        DefaultRequestHeaders = { { "User-Agent", "ParadiseUO" } }
    };

    private static readonly Dictionary<string, LibraryScriptFile> _scripts = new();
    private static volatile Listing? _listing;
    private static DateTime _listedAt;

    /// <summary>Lists every script, from memory when the list is recent.</summary>
    /// <param name="refresh">Whether to ask GitHub even when the list is recent.</param>
    /// <returns>The scripts, sorted by folder and then by name.</returns>
    /// <exception cref="HttpRequestException">GitHub couldn't be reached or refused the request.</exception>
    /// <exception cref="InvalidDataException">GitHub's answer isn't an archive.</exception>
    public static async Task<List<LibraryEntry>> GetEntriesAsync(bool refresh = false)
    {
        Listing? recent = _listing;

        if (!refresh && recent != null && DateTime.UtcNow - _listedAt < _listLifetime)
            return recent.Entries;

        byte[] archive = await _httpClient.GetByteArrayAsync(ARCHIVE_URL).ConfigureAwait(false);
        List<LibraryEntry> entries = ReadArchive(new MemoryStream(archive));
        _listing = new Listing(entries);
        _listedAt = DateTime.UtcNow;
        SaveBackup(archive);

        return entries;
    }

    /// <summary>
    /// Gets the scripts ready in the background: first the copy kept from last time, so they work even when GitHub can't
    /// be reached, then the newest.
    /// </summary>
    public static void Preload() => Task.Run(async () =>
    {
        LoadBackup();

        try
        {
            await GetEntriesAsync().ConfigureAwait(false);
        }
        catch (Exception e)
        {
            Log.Error($"Couldn't fetch the shared scripts: {e.Message}");
        }
    });

    /// <summary>Every script that is ready to run, or null while none has arrived.</summary>
    public static List<LibraryEntry>? Entries => _listing?.Entries;

    /// <summary>Whether a saved script is one of these, and not the player's own.</summary>
    /// <param name="id">What a cell or hotkey saved.</param>
    /// <returns>True if it's an <see cref="LibraryEntry.Id"/>.</returns>
    public static bool IsShared(string? id) => id != null && id.StartsWith(LibraryEntry.ID_PREFIX, StringComparison.Ordinal);

    /// <summary>Finds a script by its id. One that was moved to another folder is found by its name.</summary>
    /// <param name="id">The script's <see cref="LibraryEntry.Id"/>.</param>
    /// <returns>The script, or null when it's gone or nothing has loaded yet.</returns>
    public static LibraryEntry? Find(string id) => _listing?.Find(id);

    /// <summary>The name to show for an id, even when its script is gone.</summary>
    /// <param name="id">The script's <see cref="LibraryEntry.Id"/>.</param>
    /// <returns>The name.</returns>
    public static string GetName(string id) => Path.GetFileNameWithoutExtension(id);

    /// <summary>Starts a script, or stops it if it's running. Says so when it can't be found. Main thread only.</summary>
    /// <param name="id">The script's <see cref="LibraryEntry.Id"/>.</param>
    public static void Toggle(string id)
    {
        if (Find(id) is { } entry)
        {
            if (IsPlaying(entry))
                Stop(entry);
            else
                Play(entry);

            return;
        }

        string message = Entries == null
            ? TazLang.Get("scriptlibrary_not_loaded", "The shared scripts haven't loaded yet. Try again in a moment.")
            : TazLang.GetEx("scriptlibrary_missing", "There's no shared script called {0} anymore.", [GetName(id)]);

        GameActions.Print(World.Instance, message, Constants.HUE_ERROR);

        if (Entries == null)
            Preload();
    }

    /// <summary>Whether a script is running. Main thread only.</summary>
    /// <param name="entry">The script to check.</param>
    /// <returns>True while it runs.</returns>
    public static bool IsPlaying(LibraryEntry entry) =>
        _scripts.TryGetValue(entry.Path, out LibraryScriptFile? script) && script.IsPlaying;

    /// <summary>Runs a script, unless it's already running. Main thread only.</summary>
    /// <param name="entry">The script to run.</param>
    public static void Play(LibraryEntry entry)
    {
        // A script that is running, or stuck in the background, has to be reused so that it can't run twice.
        if (!_scripts.TryGetValue(entry.Path, out LibraryScriptFile? script) || (!script.IsPlaying && !script.IsZombie))
        {
            script = new LibraryScriptFile(World.Instance, entry);
            _scripts[entry.Path] = script;
        }

        if (script.IsPlaying)
            return;

        script.SetSource(entry.Source);
        LegionScripting.PlayScript(script);
    }

    /// <summary>Stops a running script. Main thread only.</summary>
    /// <param name="entry">The script to stop.</param>
    public static void Stop(LibraryEntry entry)
    {
        if (_scripts.TryGetValue(entry.Path, out LibraryScriptFile? script))
            LegionScripting.StopScript(script);
    }

    /// <summary>Saves text among the player's own scripts, numbering the name when it's taken. Main thread only.</summary>
    /// <param name="fileName">The file name to save under.</param>
    /// <param name="contents">The text to save.</param>
    public static void SaveCopy(string fileName, string contents)
    {
        try
        {
            Directory.CreateDirectory(LegionScripting.ScriptPath);

            string name = Path.GetFileNameWithoutExtension(fileName);
            string extension = Path.GetExtension(fileName);
            string savedName = fileName;

            for (int copy = 1; File.Exists(Path.Combine(LegionScripting.ScriptPath, savedName)) && copy < MAX_COPIES; copy++)
                savedName = $"{name} ({copy}){extension}";

            // CreateNew refuses to replace a file, even if every number is taken.
            using (var stream = new FileStream(Path.Combine(LegionScripting.ScriptPath, savedName), FileMode.CreateNew))
            using (var writer = new StreamWriter(stream))
                writer.Write(contents);

            GameActions.Print(World.Instance, TazLang.GetEx("scriptlibrary_saved", "Saved {0} to your scripts.", [savedName]));
            ScriptManagerWindow.Instance?.Refresh();
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            Log.Error($"Couldn't save a copy of {fileName}: {e}");
            GameActions.Print(
                World.Instance,
                TazLang.GetEx("scriptlibrary_save_failed", "Couldn't save {0}.", [fileName]),
                Constants.HUE_ERROR
            );
        }
    }

    /// <summary>Picks the scripts out of GitHub's archive of the repository, and reads what each one says about itself.</summary>
    /// <param name="stream">The archive, with everything inside one folder.</param>
    /// <returns>The scripts, sorted by folder and then by name.</returns>
    /// <exception cref="InvalidDataException">The stream isn't an archive.</exception>
    internal static List<LibraryEntry> ReadArchive(Stream stream)
    {
        using var archive = new ZipArchive(stream, ZipArchiveMode.Read);
        var entries = new List<LibraryEntry>();

        foreach (ZipArchiveEntry file in archive.Entries)
        {
            string path = file.FullName[(file.FullName.IndexOf('/') + 1)..];

            if (LibraryEntry.FromPath(path) is not { } entry)
                continue;

            using var reader = new StreamReader(file.Open());
            entries.Add(entry.WithDescription(reader.ReadToEnd()));
        }

        return entries
            .OrderBy(entry => entry.Folder, StringComparer.OrdinalIgnoreCase)
            .ThenBy(entry => entry.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    private static string BackupPath => Path.Combine(SettingsFolders.Shared, BACKUP_FILE);

    private static void SaveBackup(byte[] archive)
    {
        try
        {
            Directory.CreateDirectory(SettingsFolders.Shared);

            // Moved into place whole, so a crash or a second client never leaves half a file.
            string temporary = $"{BackupPath}.{Environment.ProcessId}";
            File.WriteAllBytes(temporary, archive);
            File.Move(temporary, BackupPath, true);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            Log.Warn($"Couldn't keep a copy of the shared scripts: {e.Message}");
        }
    }

    private static void LoadBackup()
    {
        if (_listing != null || !File.Exists(BackupPath))
            return;

        try
        {
            _listing = new Listing(ReadArchive(new MemoryStream(File.ReadAllBytes(BackupPath))));
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or InvalidDataException)
        {
            Log.Warn($"Couldn't read the copy of the shared scripts: {e.Message}");
        }
    }

    /// <summary>A list of scripts that can also be looked up by id, since a cell on a bar does so every frame.</summary>
    /// <param name="entries">The scripts.</param>
    internal sealed class Listing(List<LibraryEntry> entries)
    {
        private readonly Dictionary<string, LibraryEntry> _byId = entries.ToDictionary(entry => entry.Id);

        private readonly ILookup<string, LibraryEntry> _byFileName =
            entries.ToLookup(entry => entry.FileName, StringComparer.OrdinalIgnoreCase);

        /// <summary>The scripts, sorted by folder and then by name.</summary>
        public List<LibraryEntry> Entries { get; } = entries;

        /// <summary>Finds a script by its id, or by its file name if it was moved.</summary>
        /// <param name="id">The script's <see cref="LibraryEntry.Id"/>.</param>
        /// <returns>The script, or null when there is none, or more than one with the name.</returns>
        public LibraryEntry? Find(string id)
        {
            if (_byId.TryGetValue(id, out LibraryEntry? entry))
                return entry;

            LibraryEntry[] moved = _byFileName[Path.GetFileName(id)].Take(2).ToArray();

            return moved.Length == 1 ? moved[0] : null;
        }
    }
}
