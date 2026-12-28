#nullable enable

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;
using ClassicUO.Utility;
using ClassicUO.Utility.Logging;

namespace ClassicUO.Configuration;

/// <summary>
///     Copies settings out of the folders that older versions used into <see cref="SettingsFolders" />, once. The old
///     folders are never changed, so they stay as a backup.
/// </summary>
internal static class OldSettings
{
    private const string GLOBAL_FILE = "global_settings.json";
    private const string ACCOUNT_SETTINGS_FILE = "account_settings.json";
    private const string PROFILE_FILE = "profile.json";
    private const string TOOLTIPS_FILE = "tooltip_overrides.json";
    private const string PROFILES = "Profiles";

    // Left behind, since every character used to start with the same six macros. Accounts have their own defaults now.
    private const string MACROS_FILE = "macros.xml";

    // Kept for each character before, and for the account now.
    private static readonly HashSet<string> _accountFiles = new(StringComparer.OrdinalIgnoreCase)
    {
        "hotkeys.json",
        "journal_filters.json",
        "infobar.xml",
        "nameoverhead.xml",
        "ignore_list.xml",
        "skillsgroups.xml",
        "SpellVisualRange.json",
        "cooldownbars.json",
        "grid_highlights.json",
        "grid_container_bands.json",
        "screen_decorations.json"
    };

    /// <summary>Copies what every account uses, and the player's scripts.</summary>
    /// <param name="data">The client's <c>Data</c> folder.</param>
    /// <param name="shared">The folder to fill. Nothing is copied when it already exists.</param>
    /// <param name="scripts">The folder for scripts. They aren't copied when it already exists.</param>
    public static void CopyShared(string data, string shared, string scripts)
    {
        CopyOnce(shared, folder =>
        {
            foreach (string file in FilesIn(data))
            {
                if (Path.GetFileName(file) is not (GLOBAL_FILE or "spelldef.json") && IsPlayerData(file))
                    Copy(file, folder);
            }

            foreach (string name in new[] { "XmlGumps", "NameplatePresets" })
                CopyFolder(Path.Combine(data, name), Path.Combine(folder, name));

            string client = Path.Combine(data, "Client");
            string markers = Path.Combine(folder, "MapMarkers");
            string icons = Path.Combine(folder, "MapIcons");

            foreach (string file in FilesIn(client).Where(IsMapFile))
                Copy(file, markers);

            CopyFolder(Path.Combine(client, "MapIcons"), icons);

            foreach (string server in GetServers(data))
            {
                string from = Path.Combine(data, server);

                foreach (string file in FilesIn(from).Where(IsPlayerData))
                {
                    string name = Path.GetFileName(file);
                    Copy(file, folder, name == TOOLTIPS_FILE ? $"server_{name}" : name);
                }

                CopyFolder(Path.Combine(from, "MapMarkers"), markers);
                CopyFolder(Path.Combine(from, "MapIcons"), icons);
            }
        });

        // Newest first, so the newest copy of a script is the one that's kept.
        string[] oldScripts =
        [
            Path.Combine(data, "Scripts"),
            Path.Combine(data, "Macros"),
            Path.Combine(Path.GetDirectoryName(data)!, "LegionScripts")
        ];

        if (oldScripts.Any(Directory.Exists))
        {
            CopyOnce(scripts, folder =>
            {
                foreach (string old in oldScripts)
                    CopyFolder(old, folder);
            });
        }
    }

    /// <summary>Gives an account the sound and display settings that every account used to share.</summary>
    /// <param name="data">The client's <c>Data</c> folder.</param>
    /// <param name="folder">The folder to put them in.</param>
    public static void CopyGeneral(string data, string folder) =>
        Try(folder, () =>
        {
            string old = Path.Combine(data, GLOBAL_FILE);

            if (File.Exists(old))
                Copy(old, folder, GlobalSettingsSave.FILE_NAME);
        });

    /// <summary>
    ///     Copies an account with all its characters. The account's options and hotkeys come from the
    ///     character played last, since each character had its own.
    /// </summary>
    /// <param name="data">The client's <c>Data</c> folder.</param>
    /// <param name="profiles">The folder that held a folder for each account.</param>
    /// <param name="username">The account's name.</param>
    /// <param name="server">The shard's name.</param>
    /// <param name="account">The account's folder. Nothing is copied when it already has options.</param>
    public static void CopyAccount(string data, string? profiles, string username, string server, string account) =>
        Try(account, () =>
        {
            if (File.Exists(Path.Combine(account, AccountOptions.FILE_NAME)))
                return;

            server = Clean(server);
            string old = Path.Combine(FindFolder(profiles ?? Path.Combine(data, PROFILES), username), server);

            if (!Directory.Exists(old))
                return;

            List<string> characters = Directory.GetDirectories(old)
                .Where(folder => File.Exists(Path.Combine(folder, PROFILE_FILE)))
                .OrderByDescending(folder => File.GetLastWriteTimeUtc(Path.Combine(folder, PROFILE_FILE)))
                .ToList();

            foreach (string character in characters)
                CopyCharacter(character, account);

            string accountScope = FindFolder(Path.Combine(data, server), username);

            foreach (string file in FilesIn(accountScope).Where(IsPlayerData))
            {
                // The old equipment snapshots have the username in them. They're taken again at the next login.
                if (Path.GetFileName(file) == ACCOUNT_SETTINGS_FILE && Read(file) is { } settings)
                {
                    settings.Remove("last_equipment_data");
                    Write(Path.Combine(account, ACCOUNT_SETTINGS_FILE), settings);
                }
                else
                    Copy(file, account);
            }

            // Last, since this is what says that the account is done.
            if (characters.Count > 0)
                WriteAccountPart(characters[0], account);
        });

    private static void CopyCharacter(string old, string account)
    {
        string folder = Path.Combine(account, Path.GetFileName(old));

        foreach (string file in FilesIn(old))
        {
            string name = Path.GetFileName(file);

            if (name == MACROS_FILE)
                continue;

            // The newest character comes first, and a file that's there is never replaced.
            if (_accountFiles.Contains(name))
                Copy(file, account);
            else if (name != PROFILE_FILE)
                Copy(file, folder);
        }

        if (Read(Path.Combine(old, PROFILE_FILE)) is { } profile)
            Write(Path.Combine(folder, SettingsFolders.CHARACTER_FILE), ProfileParts.GetCharacterPart(profile));
    }

    private static void WriteAccountPart(string character, string account)
    {
        if (Read(Path.Combine(character, PROFILE_FILE)) is { } profile)
            Write(Path.Combine(account, AccountOptions.FILE_NAME), ProfileParts.GetAccountPart(profile));
    }

    private static JsonObject? Read(string file)
    {
        try
        {
            return JsonNode.Parse(File.ReadAllText(file)) as JsonObject;
        }
        catch (JsonException e)
        {
            Log.Warn($"Couldn't read the old settings in '{file}': {e.Message}");
            return null;
        }
    }

    private static void Write(string file, JsonObject json)
    {
        if (File.Exists(file))
            return;

        Directory.CreateDirectory(Path.GetDirectoryName(file)!);
        File.WriteAllText(file, json.ToJsonString(new JsonSerializerOptions { WriteIndented = true }));
    }

    /// <summary>Every shard with saved characters, most recently played first.</summary>
    private static IEnumerable<string> GetServers(string data)
    {
        string profiles = Path.Combine(data, PROFILES);

        return Directory.Exists(profiles)
            ? Directory.GetDirectories(profiles)
                .SelectMany(Directory.GetDirectories)
                .OrderByDescending(Directory.GetLastWriteTimeUtc)
                .Select(folder => Path.GetFileName(folder))
                .Distinct()
                .ToList()
            : [];
    }

    /// <summary>Finds an account's folder. The server doesn't care how a name is capitalized, but folders might.</summary>
    private static string FindFolder(string parent, string username)
    {
        string name = Clean(username);

        return Directory.Exists(parent)
            ? Directory.GetDirectories(parent)
                .Where(folder => string.Equals(Path.GetFileName(folder), name, StringComparison.OrdinalIgnoreCase))
                .MaxBy(Directory.GetLastWriteTimeUtc) ?? Path.Combine(parent, name)
            : Path.Combine(parent, name);
    }

    private static string Clean(string name) => FileSystemHelper.RemoveInvalidChars(name.Trim());

    private static bool IsPlayerData(string file) =>
        Path.GetExtension(file) is ".json" or ".db" or ".db-wal" or ".db-shm" || Path.GetFileName(file) == "installid";

    private static bool IsMapFile(string file) =>
        Path.GetExtension(file) is ".usr" or ".map" or ".csv" or ".xml" || file.EndsWith(".zones.json", StringComparison.Ordinal);

    private static string[] FilesIn(string folder) => Directory.Exists(folder) ? Directory.GetFiles(folder) : [];

    private static void Copy(string file, string folder, string? name = null)
    {
        string target = Path.Combine(folder, name ?? Path.GetFileName(file));

        if (File.Exists(target))
            return;

        Directory.CreateDirectory(folder);
        File.Copy(file, target);
    }

    private static void CopyFolder(string from, string to)
    {
        if (!Directory.Exists(from))
            return;

        // Project files are generated again under their new name.
        foreach (string file in Directory.GetFiles(from, "*", SearchOption.AllDirectories).Where(file => Path.GetExtension(file) != ".csproj"))
            Copy(file, Path.Combine(to, Path.GetRelativePath(from, Path.GetDirectoryName(file)!)));
    }

    /// <summary>Fills a new folder, which only appears once it's complete.</summary>
    private static void CopyOnce(string folder, Action<string> fill) =>
        Try(folder, () =>
        {
            if (Directory.Exists(folder))
                return;

            string partial = $"{folder}.partial";

            if (Directory.Exists(partial))
                Directory.Delete(partial, true);

            Directory.CreateDirectory(partial);
            fill(partial);
            Directory.Move(partial, folder);
        });

    /// <summary>Copies while no other client does. A failure leaves the player with fresh settings, never a client that won't start.</summary>
    private static void Try(string folder, Action copy)
    {
        try
        {
            using var filling = new CrossProcessLock($"{folder}/old settings");
            copy();
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            Log.Error($"Couldn't copy the old settings into '{folder}': {e.Message}");
        }
    }
}
