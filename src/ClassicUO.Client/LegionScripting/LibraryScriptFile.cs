#nullable enable
using ClassicUO.Game;

namespace ClassicUO.LegionScripting;

/// <summary>A script that runs from text fetched from the <c>scripts</c> repository, with no file on disk.</summary>
public class LibraryScriptFile : ScriptFile
{
    private string _source = string.Empty;

    /// <summary>Creates a script for a library entry. It does nothing until it's given its text.</summary>
    /// <param name="world">The current world.</param>
    /// <param name="entry">The script to run.</param>
    public LibraryScriptFile(World world, LibraryEntry entry)
        : base(world, LegionScripting.ScriptPath, entry.FileName)
    {
        Group = entry.Folder;
        FullPath = $"{ScriptLibrary.REPO}::{entry.Path}";
    }

    /// <summary>Sets the text that the next run uses.</summary>
    /// <param name="source">The script's text.</param>
    public void SetSource(string source)
    {
        _source = source.Replace("\r\n", "\n");
        FileContents = ReadFromFile();
    }

    /// <inheritdoc />
    public override bool FileExists() => true;

    /// <inheritdoc />
    public override string[] ReadFromFile()
    {
        FileContentsJoined = StripApiImport(_source);

        return _source.Split('\n');
    }

    /// <summary>Edits can't go back to the repository, so they're saved as a copy among the player's own scripts.</summary>
    /// <param name="contents">The edited text.</param>
    public override void OverrideFileContents(string contents) => ScriptLibrary.SaveCopy(FileName, contents);
}
