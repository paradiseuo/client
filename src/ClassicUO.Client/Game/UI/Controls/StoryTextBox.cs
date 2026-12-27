#nullable enable

using System;
using System.Text;

namespace ClassicUO.Game.UI.Controls;

/// <summary>
/// The text of a character's story. It stops taking letters at <see cref="MAX_LENGTH"/> and line breaks at
/// <see cref="MAX_BREAKS"/>, because the whole text is drawn as one image, and thousands of empty lines would make
/// that image too tall to draw.
/// </summary>
public class StoryTextBox : StbTextBox
{
    /// <summary>The most letters a story can hold. The server refuses anything longer.</summary>
    public const int MAX_LENGTH = 10_000;

    /// <summary>The most line breaks a story can hold.</summary>
    public const int MAX_BREAKS = 200;

    /// <summary>Creates an empty story.</summary>
    /// <param name="font">The Unicode font to write in.</param>
    /// <param name="width">The width that lines wrap at.</param>
    public StoryTextBox(byte font, int width) : base(font, MAX_LENGTH, width)
    {
        Width = width;
        Multiline = true;
    }

    /// <summary>How far down the text the typing cursor is.</summary>
    public int CaretY => _caretScreenPosition.Y;

    /// <summary>Drops every line break past the first <paramref name="allowed"/>.</summary>
    /// <param name="text">The text to check.</param>
    /// <param name="allowed">How many line breaks may stay.</param>
    /// <returns>The text, unchanged if it was within the limit.</returns>
    public static string LimitBreaks(string text, int allowed)
    {
        int breaks = CountBreaks(text);

        if (breaks <= allowed)
            return text;

        var kept = new StringBuilder(text.Length);
        int seen = 0;

        foreach (char c in text)
        {
            if (c != '\n' || seen++ < allowed)
                kept.Append(c);
        }

        return kept.ToString();
    }

    /// <summary>Shows a story written elsewhere, cut to the same limits as one typed here.</summary>
    /// <param name="story">The story the server sent.</param>
    public void SetStory(string? story) =>
        SetText(LimitBreaks((story ?? string.Empty).Replace("\r\n", "\n").Replace('\r', '\n'), MAX_BREAKS));

    /// <inheritdoc/>
    protected override void OnTextInput(string c)
    {
        if (c != null)
        {
            c = LimitBreaks(c, Math.Max(0, MAX_BREAKS - CountBreaks(Text)));

            if (c.Length == 0)
                return;
        }

        base.OnTextInput(c);
    }

    private static int CountBreaks(string? text)
    {
        int breaks = 0;

        foreach (char c in text ?? string.Empty)
        {
            if (c == '\n')
                breaks++;
        }

        return breaks;
    }
}
