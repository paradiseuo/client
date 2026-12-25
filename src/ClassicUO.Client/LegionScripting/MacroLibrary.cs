#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using ClassicUO.Configuration;
using ClassicUO.Game;
using ClassicUO.Game.UI.MyraWindows;
using ClassicUO.Utility.Logging;

namespace ClassicUO.LegionScripting;

[JsonSerializable(typeof(MacroLibrary.RepositoryTree))]
internal partial class MacroLibraryJsonContext : JsonSerializerContext { }

/// <summary>Lists, fetches, and runs the macros in the shard's public macros repository.</summary>
public static class MacroLibrary
{
    /// <summary>The GitHub repository that holds the macros.</summary>
    public const string REPO = "paradiseuo/macros";

    // One request lists the whole repository. GitHub allows 60 an hour without an account, and text doesn't count.
    private const string LIST_URL = $"https://api.github.com/repos/{REPO}/git/trees/main?recursive=1";
    private const string TEXT_URL = $"https://raw.githubusercontent.com/{REPO}/main/";
    private const int MAX_COPIES = 1000;

    private static readonly TimeSpan _listLifetime = TimeSpan.FromMinutes(10);

    private static readonly HttpClient _httpClient = new()
    {
        Timeout = TimeSpan.FromSeconds(30),
        DefaultRequestHeaders = { { "User-Agent", "ParadiseUO" } }
    };

    private static readonly Dictionary<string, LibraryScriptFile> _scripts = new();
    private static List<LibraryMacro>? _macros;
    private static DateTime _listedAt;

    /// <summary>Lists every macro, from memory when the list is recent.</summary>
    /// <returns>The macros, sorted by folder and then by name.</returns>
    /// <exception cref="HttpRequestException">GitHub couldn't be reached or refused the request.</exception>
    public static async Task<List<LibraryMacro>> GetMacrosAsync()
    {
        List<LibraryMacro>? recent = _macros;

        if (recent != null && DateTime.UtcNow - _listedAt < _listLifetime)
            return recent;

        List<LibraryMacro> macros = ParseTree(await _httpClient.GetStringAsync(LIST_URL).ConfigureAwait(false));
        _macros = macros;
        _listedAt = DateTime.UtcNow;

        return macros;
    }

    /// <summary>Fetches a macro's current text.</summary>
    /// <param name="macro">The macro to fetch.</param>
    /// <returns>Its text.</returns>
    /// <exception cref="HttpRequestException">GitHub couldn't be reached or refused the request.</exception>
    public static Task<string> GetSourceAsync(LibraryMacro macro) =>
        _httpClient.GetStringAsync(TEXT_URL + string.Join('/', macro.Path.Split('/').Select(Uri.EscapeDataString)));

    /// <summary>Whether a macro is running. Main thread only.</summary>
    /// <param name="macro">The macro to check.</param>
    /// <returns>True while it runs.</returns>
    public static bool IsPlaying(LibraryMacro macro) =>
        _scripts.TryGetValue(macro.Path, out LibraryScriptFile? script) && script.IsPlaying;

    /// <summary>Runs a macro, unless it's already running. Main thread only.</summary>
    /// <param name="macro">The macro to run.</param>
    /// <param name="source">Its text.</param>
    public static void Play(LibraryMacro macro, string source)
    {
        // A script that is running, or stuck in the background, has to be reused so that it can't run twice.
        if (!_scripts.TryGetValue(macro.Path, out LibraryScriptFile? script) || (!script.IsPlaying && !script.IsZombie))
        {
            script = new LibraryScriptFile(World.Instance, macro);
            _scripts[macro.Path] = script;
        }

        if (script.IsPlaying)
            return;

        script.SetSource(source);
        LegionScripting.PlayScript(script);
    }

    /// <summary>Stops a running macro. Main thread only.</summary>
    /// <param name="macro">The macro to stop.</param>
    public static void Stop(LibraryMacro macro)
    {
        if (_scripts.TryGetValue(macro.Path, out LibraryScriptFile? script))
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

            GameActions.Print(World.Instance, TazLang.GetEx("macrolibrary_saved", "Saved {0} to your scripts.", [savedName]));
            ScriptManagerWindow.Instance?.Refresh();
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            Log.Error($"Couldn't save a copy of {fileName}: {e}");
            GameActions.Print(
                World.Instance,
                TazLang.GetEx("macrolibrary_save_failed", "Couldn't save {0}.", [fileName]),
                Constants.HUE_ERROR
            );
        }
    }

    /// <summary>Picks the macros out of GitHub's listing of the repository.</summary>
    /// <param name="json">GitHub's answer.</param>
    /// <returns>The macros, sorted by folder and then by name.</returns>
    /// <exception cref="JsonException">The answer isn't a listing.</exception>
    internal static List<LibraryMacro> ParseTree(string json)
    {
        RepositoryTree? tree = JsonSerializer.Deserialize(json, MacroLibraryJsonContext.Default.RepositoryTree);

        return (tree?.Tree ?? [])
            .Where(entry => entry.Type == "blob")
            .Select(entry => LibraryMacro.FromPath(entry.Path))
            .OfType<LibraryMacro>()
            .OrderBy(macro => macro.Folder, StringComparer.OrdinalIgnoreCase)
            .ThenBy(macro => macro.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    /// <summary>GitHub's listing of a repository.</summary>
    internal sealed class RepositoryTree
    {
        [JsonPropertyName("tree")]
        public List<RepositoryEntry>? Tree { get; set; }
    }

    /// <summary>One file or folder in GitHub's listing.</summary>
    internal sealed class RepositoryEntry
    {
        [JsonPropertyName("path")]
        public string? Path { get; set; }

        [JsonPropertyName("type")]
        public string? Type { get; set; }
    }
}
