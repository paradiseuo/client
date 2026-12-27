#nullable enable
using System;

namespace ClassicUO.LegionScripting;

/// <summary>A script listed in the shared <c>macros</c> repository.</summary>
/// <param name="Path">Its path in the repository, such as <c>Training/Anatomy.py</c>.</param>
/// <param name="Folder">The folder it sits in, which groups it when its name isn't a skill.</param>
/// <param name="FileName">Its file name, extension included.</param>
public sealed record LibraryEntry(string Path, string Folder, string FileName)
{
    private const string EXTENSION = ".py";

    /// <summary>The name players see.</summary>
    public string Name => FileName[..^EXTENSION.Length];

    /// <summary>
    /// Reads a repository path as a script. The file name is also used when a copy is saved to disk, so anything
    /// that could reach outside the scripts folder or break on Windows is refused.
    /// </summary>
    /// <param name="path">The path to read.</param>
    /// <returns>The script, or null when the path isn't a Python file directly inside a visible folder.</returns>
    public static LibraryEntry? FromPath(string? path)
    {
        string[] parts = path?.Split('/') ?? [];

        if (parts.Length != 2 || parts[0].Length == 0 || parts[0].StartsWith('.') || parts[1].StartsWith('.'))
            return null;

        if (!parts[1].EndsWith(EXTENSION, StringComparison.OrdinalIgnoreCase) || parts[1].IndexOfAny(_unsafeCharacters) >= 0)
            return null;

        return new LibraryEntry(path!, parts[0], parts[1]);
    }

    // Path.GetInvalidFileNameChars allows most of these on Linux, but the same repository serves Windows too.
    private static readonly char[] _unsafeCharacters = ['\\', ':', '*', '?', '"', '<', '>', '|', '\0'];
}
