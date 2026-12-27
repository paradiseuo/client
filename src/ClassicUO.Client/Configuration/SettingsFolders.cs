#nullable enable

using System;
using System.Collections.Generic;
using System.IO;
using ClassicUO.Network;
using ClassicUO.Utility;

namespace ClassicUO.Configuration;

/// <summary>
///     Finds the folders that hold everything a player can change:
///     <code>
///     Settings/
///         Shared/          what every account uses: friends, map markers, scripting data, and the item database
///         Scripts/
///         Account 1/       the account's options, macros, and hotkeys
///             Ysolde/      the character's windows, dress, looting, and shopping lists
///     </code>
///     The launcher makes the numbered account folders and starts the client with the settings file in one of them.
///     Without the launcher, the folder is kept in <c>Data</c> and accounts are kept by name.
/// </summary>
internal static class SettingsFolders
{
    /// <summary>The file that makes a folder a character's.</summary>
    public const string CHARACTER_FILE = "character.json";

    private const string SETTINGS = "Settings";
    private const string SHARED = "Shared";
    private const string SCRIPTS = "Scripts";

    /// <summary>The folder with the game's own data. Older versions kept the player's here too.</summary>
    public static string GameData => Path.Combine(CUOEnviroment.ExecutablePath, "Data");

    /// <summary>The folder that holds all the others.</summary>
    public static string Root => LauncherAccount is { } account
        ? Path.GetDirectoryName(account) ?? account
        : Path.Combine(GameData, SETTINGS);

    /// <summary>What every account uses.</summary>
    public static string Shared => Path.Combine(Root, SHARED);

    /// <summary>The player's own scripts.</summary>
    public static string Scripts => Path.Combine(Root, SCRIPTS);

    /// <summary>The player's own map markers, and those they imported.</summary>
    public static string MapMarkers => Path.Combine(Shared, "MapMarkers");

    /// <summary>Icons for the player's own map markers.</summary>
    public static string MapIcons => Path.Combine(Shared, "MapIcons");

    /// <summary>The account that is logged in or logging in.</summary>
    public static string Account => LauncherAccount ?? Path.Combine(Root, GetAccountName());

    private static string? LauncherAccount => CUOEnviroment.IsLauncherAccount && Settings.CustomSettingsFilepath != null
        ? Path.GetDirectoryName(Path.GetFullPath(Settings.GetSettingsFilepath()))
        : null;

    /// <summary>The folder of one of the account's characters.</summary>
    /// <param name="name">The character's name.</param>
    public static string Character(string name) => Path.Combine(Account, FileSystemHelper.RemoveInvalidChars(name.Trim()));

    /// <summary>The folder that files of a scope are kept in. It may not exist yet.</summary>
    /// <param name="scope">How widely the file is used.</param>
    public static string For(SettingsScope scope) => scope switch
    {
        // There is one shard, so what's kept for a server is the same as what's kept for everyone.
        SettingsScope.Global or SettingsScope.Server => Shared,
        SettingsScope.Account => Account,
        // Before a character is chosen, the account's folder is the closest that isn't somebody else's.
        SettingsScope.Char => string.IsNullOrEmpty(ProfileManager.ProfilePath) ? Account : ProfileManager.ProfilePath,
        _ => throw new ArgumentOutOfRangeException(nameof(scope), scope, null)
    };

    /// <summary>Finds every character with saved settings except the one being played, on any account.</summary>
    /// <returns>Each character's folder by name. A name used on more than one account gets a number.</returns>
    public static Dictionary<string, string> GetOtherCharacters()
    {
        var characters = new Dictionary<string, string>();

        if (!Directory.Exists(Root))
            return characters;

        foreach (string account in Directory.GetDirectories(Root))
        foreach (string folder in Directory.GetDirectories(account))
        {
            if (folder == ProfileManager.ProfilePath || !File.Exists(Path.Combine(folder, CHARACTER_FILE)))
                continue;

            string name = Path.GetFileName(folder);
            string key = name;

            for (int copy = 2; !characters.TryAdd(key, folder); copy++)
                key = $"{name} {copy}";
        }

        return characters;
    }

    private static string GetAccountName()
    {
        string? account = ProfileManager.CurrentProfile?.Username;

        if (string.IsNullOrEmpty(account))
            account = LoginHandshake.Account;

        if (string.IsNullOrEmpty(account))
            account = "Account";

        return FileSystemHelper.RemoveInvalidChars(account.Trim());
    }
}
