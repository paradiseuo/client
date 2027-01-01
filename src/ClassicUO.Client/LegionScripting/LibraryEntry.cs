#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;

namespace ClassicUO.LegionScripting;

/// <summary>A script listed in the shared <c>scripts</c> repository.</summary>
/// <param name="Path">Its path in the repository, such as <c>Training/Anatomy.py</c>.</param>
/// <param name="Folder">The folder it sits in, which groups it when its name isn't a skill.</param>
/// <param name="FileName">Its file name, extension included.</param>
public sealed record LibraryEntry(string Path, string Folder, string FileName)
{
    /// <summary>What every <see cref="Id"/> starts with.</summary>
    public const string ID_PREFIX = $"{ScriptLibrary.REPO}::";

    private const string EXTENSION = ".py";

    /// <summary>What it does, in a sentence, or nothing when the script doesn't say.</summary>
    public string Purpose { get; init; } = string.Empty;

    /// <summary>How to use it, in a few sentences, or nothing when the script doesn't say.</summary>
    public string Directions { get; init; } = string.Empty;

    /// <summary>The script's text.</summary>
    public string Source { get; init; } = string.Empty;

    /// <summary>The name, what it does, and how to use it, for a tooltip.</summary>
    public string Tooltip { get; init; } = string.Empty;

    /// <summary>What a bar's cell or a hotkey saves to find the script again. A player's own script never starts like it.</summary>
    public string Id => ID_PREFIX + Path;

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

    /// <summary>
    /// Reads the comment at the top of a script. Its paragraphs, with an empty <c>#</c> between each, are the script's name,
    /// what it does, how to use it, and anything else.
    /// </summary>
    /// <param name="source">The script's text.</param>
    /// <returns>The same entry, with its text and description.</returns>
    public LibraryEntry WithDescription(string source)
    {
        var paragraphs = new List<string>();
        bool isInParagraph = false;

        foreach (string line in source.Split('\n'))
        {
            if (!line.StartsWith('#'))
                break;

            string text = line[1..].Trim();

            if (text.Length > 0 && isInParagraph)
                paragraphs[^1] += $" {text}";
            else if (text.Length > 0)
                paragraphs.Add(text);

            isInParagraph = text.Length > 0;
        }

        string purpose = paragraphs.ElementAtOrDefault(1) ?? string.Empty;
        string directions = paragraphs.ElementAtOrDefault(2) ?? string.Empty;

        return this with
        {
            Source = source,
            Purpose = purpose,
            Directions = directions,
            Tooltip = string.Join('\n', new[] { Name, purpose, directions }.Where(text => text.Length > 0))
        };
    }

    // Path.GetInvalidFileNameChars allows most of these on Linux, but the same repository serves Windows too.
    private static readonly char[] _unsafeCharacters = ['\\', ':', '*', '?', '"', '<', '>', '|', '\0'];
}
