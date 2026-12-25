#nullable enable
using System;
using System.IO;
using ClassicUO.Utility.Logging;

namespace ClassicUO.LegionScripting;

/// <summary>Finds the folder that holds a player's own macros, moving them out of the folder older versions used.</summary>
internal static class MacroFolder
{
    /// <summary>The project file kept in the folder so that editors can complete C# macros.</summary>
    public const string PROJECT_FILE = "Macros.csproj";

    // The launcher deletes any folder it doesn't know during an update. It always keeps Data.
    private const string DATA_FOLDER = "Data";
    private const string FOLDER = "Macros";
    private const string OLD_FOLDER = "LegionScripts";
    private const string OLD_PROJECT_FILE = "LegionScripts.csproj";

    /// <summary>Finds the macros folder, moving an old one into place first.</summary>
    /// <param name="executablePath">The client's folder.</param>
    /// <returns>The folder's full path. It may not exist yet. The old folder is returned when it couldn't be moved.</returns>
    public static string Resolve(string executablePath)
    {
        string folder = Path.GetFullPath(Path.Combine(executablePath, DATA_FOLDER, FOLDER));
        string oldFolder = Path.GetFullPath(Path.Combine(executablePath, OLD_FOLDER));

        if (!Directory.Exists(oldFolder))
            return folder;

        try
        {
            // Generated, and its paths are wrong from the new folder.
            File.Delete(Path.Combine(oldFolder, OLD_PROJECT_FILE));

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
            Log.Error($"Couldn't move the macros from '{oldFolder}' to '{folder}': {e.Message}");
        }

        return Directory.Exists(folder) ? folder : oldFolder;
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
