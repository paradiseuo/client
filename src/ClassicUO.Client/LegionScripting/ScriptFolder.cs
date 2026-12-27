#nullable enable
using System;
using System.IO;
using ClassicUO.Utility.Logging;

namespace ClassicUO.LegionScripting;

/// <summary>Finds the folder that holds a player's own scripts, moving them out of the folders older versions used.</summary>
internal static class ScriptFolder
{
    /// <summary>The project file kept in the folder so that editors can complete C# scripts.</summary>
    public const string PROJECT_FILE = "Scripts.csproj";

    // The launcher deletes any folder it doesn't know during an update. It always keeps Data.
    private const string DATA_FOLDER = "Data";
    private const string FOLDER = "Scripts";

    // Newest first, so that the newest copy of a file is the one that's kept.
    private static readonly (string Folder, string ProjectFile)[] _oldFolders =
    [
        (Path.Combine(DATA_FOLDER, "Macros"), "Macros.csproj"),
        ("LegionScripts", "LegionScripts.csproj")
    ];

    /// <summary>Finds the scripts folder, moving old ones into place first.</summary>
    /// <param name="executablePath">The client's folder.</param>
    /// <returns>The folder's full path. It may not exist yet. An old folder is returned when it couldn't be moved.</returns>
    public static string Resolve(string executablePath)
    {
        string folder = Path.GetFullPath(Path.Combine(executablePath, DATA_FOLDER, FOLDER));
        string? unmoved = null;

        foreach ((string name, string projectFile) in _oldFolders)
        {
            string oldFolder = Path.GetFullPath(Path.Combine(executablePath, name));

            if (!Directory.Exists(oldFolder))
                continue;

            Move(oldFolder, projectFile, folder);

            if (Directory.Exists(oldFolder))
                unmoved ??= oldFolder;
        }

        return Directory.Exists(folder) ? folder : unmoved ?? folder;
    }

    private static void Move(string oldFolder, string projectFile, string folder)
    {
        try
        {
            // Generated again under its new name.
            File.Delete(Path.Combine(oldFolder, projectFile));

            if (Directory.Exists(folder))
                MoveMissingFiles(oldFolder, folder);
            else
            {
                Directory.CreateDirectory(Path.GetDirectoryName(folder)!);
                Directory.Move(oldFolder, folder);
            }
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            Log.Error($"Couldn't move the scripts from '{oldFolder}' to '{folder}': {e.Message}");
        }
    }

    /// <summary>Moves every file that the new folder doesn't have. A file in both stays where it is, so nothing is lost.</summary>
    /// <param name="from">The folder to empty.</param>
    /// <param name="to">The folder to fill.</param>
    private static void MoveMissingFiles(string from, string to)
    {
        foreach (string file in Directory.GetFiles(from, "*", SearchOption.AllDirectories))
        {
            string target = Path.Combine(to, Path.GetRelativePath(from, file));

            if (File.Exists(target))
                continue;

            Directory.CreateDirectory(Path.GetDirectoryName(target)!);
            File.Move(file, target);
        }

        if (Directory.GetFiles(from, "*", SearchOption.AllDirectories).Length == 0)
            Directory.Delete(from, true);
    }
}
