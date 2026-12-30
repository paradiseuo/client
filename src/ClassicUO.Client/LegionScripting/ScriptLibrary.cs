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

    // One small download lists every script with its text, which the descriptions come from.
    private const string ARCHIVE_URL = $"https://codeload.github.com/{REPO}/zip/refs/heads/main";
    private const string TEXT_URL = $"https://raw.githubusercontent.com/{REPO}/main/";
    private const int MAX_COPIES = 1000;

    private static readonly TimeSpan _listLifetime = TimeSpan.FromMinutes(10);

    private static readonly HttpClient _httpClient = new()
    {
        Timeout = TimeSpan.FromSeconds(30),
        DefaultRequestHeaders = { { "User-Agent", "ParadiseUO" } }
    };

    private static readonly Dictionary<string, LibraryScriptFile> _scripts = new();
    private static List<LibraryEntry>? _entries;
    private static DateTime _listedAt;

    /// <summary>Lists every script, from memory when the list is recent.</summary>
    /// <param name="refresh">Whether to ask GitHub even when the list is recent.</param>
    /// <returns>The scripts, sorted by folder and then by name.</returns>
    /// <exception cref="HttpRequestException">GitHub couldn't be reached or refused the request.</exception>
    /// <exception cref="InvalidDataException">GitHub's answer isn't an archive.</exception>
    public static async Task<List<LibraryEntry>> GetEntriesAsync(bool refresh = false)
    {
        List<LibraryEntry>? recent = _entries;

        if (!refresh && recent != null && DateTime.UtcNow - _listedAt < _listLifetime)
            return recent;

        byte[] archive = await _httpClient.GetByteArrayAsync(ARCHIVE_URL).ConfigureAwait(false);
        List<LibraryEntry> entries = ReadArchive(new MemoryStream(archive));
        _entries = entries;
        _listedAt = DateTime.UtcNow;

        return entries;
    }

    /// <summary>Fetches a script's current text.</summary>
    /// <param name="entry">The script to fetch.</param>
    /// <returns>Its text.</returns>
    /// <exception cref="HttpRequestException">GitHub couldn't be reached or refused the request.</exception>
    public static Task<string> GetSourceAsync(LibraryEntry entry) =>
        _httpClient.GetStringAsync(TEXT_URL + string.Join('/', entry.Path.Split('/').Select(Uri.EscapeDataString)));

    /// <summary>Whether a script is running. Main thread only.</summary>
    /// <param name="entry">The script to check.</param>
    /// <returns>True while it runs.</returns>
    public static bool IsPlaying(LibraryEntry entry) =>
        _scripts.TryGetValue(entry.Path, out LibraryScriptFile? script) && script.IsPlaying;

    /// <summary>Runs a script, unless it's already running. Main thread only.</summary>
    /// <param name="entry">The script to run.</param>
    /// <param name="source">Its text.</param>
    public static void Play(LibraryEntry entry, string source)
    {
        // A script that is running, or stuck in the background, has to be reused so that it can't run twice.
        if (!_scripts.TryGetValue(entry.Path, out LibraryScriptFile? script) || (!script.IsPlaying && !script.IsZombie))
        {
            script = new LibraryScriptFile(World.Instance, entry);
            _scripts[entry.Path] = script;
        }

        if (script.IsPlaying)
            return;

        script.SetSource(source);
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
}
