using System;
using System.IO;
using System.Linq;
using System.Text;
using ClassicUO.Assets;
using ClassicUO.Utility;
using FluentAssertions;
using Xunit;

namespace ClassicUO.UnitTests.Assets;

/// <summary>
/// Checks that no wrapped line is ever drawn wider than its box. The tests write their own font files, whose
/// letters differ a lot in width, because a line only runs over when one letter is measured as another.
/// </summary>
public sealed class FontsLoaderWrapTests : IDisposable
{
    private const byte UNICODE_FONT = 1;
    private const byte ASCII_FONT = 0;
    private const int FIRST_ASCII_CHAR = 32;
    private const int ASCII_CHAR_COUNT = 224;
    private const int UNICODE_CHAR_COUNT = 0x10000;
    private const int GLYPH_HEIGHT = 2;
    private const int DRAWN_SPACE_WIDTH = 8;
    private const int MIN_BOX_WIDTH = 60;
    private const int MAX_BOX_WIDTH = 420;
    private const int RANDOM_TEXTS = 20;

    private const string QUEST_TEXT =
        "Rhona stands very straight, though her eyes are red. \"My husband died in the pits, as he always said he " +
        "would. We buried him in the cemetery just down the way, with his sword. Now I hear the dead walk there, " +
        "and I'll not have some wretched corpse carrying his blade. Lay twenty of them down for good.\"";

    private readonly string _directory;
    private readonly UOFileManager _files;

    public FontsLoaderWrapTests()
    {
        _directory = Directory.CreateTempSubdirectory("wrap-tests").FullName;
        WriteAsciiFont(Path.Combine(_directory, "fonts.mul"));
        WriteUnicodeFont(Path.Combine(_directory, "unifont.mul"));

        _files = new UOFileManager(ClientVersion.CV_7000, _directory);
        _files.Fonts.Load();
    }

    public enum Layout
    {
        Html,
        Unicode,
        Ascii
    }

    [Theory]
    [InlineData(Layout.Html)]
    [InlineData(Layout.Unicode)]
    [InlineData(Layout.Ascii)]
    public void WrappedLines_AreNeverDrawnWiderThanTheirBox(Layout layout)
    {
        foreach (string text in Texts())
        {
            for (int boxWidth = MIN_BOX_WIDTH; boxWidth <= MAX_BOX_WIDTH; boxWidth++)
            {
                for (MultilinesFontInfo line = Wrap(layout, text, boxWidth); line != null; line = line.Next)
                {
                    string drawn = LineText(line);
                    int drawnWidth = drawn.Sum(c => DrawnWidth(layout, c));

                    drawnWidth.Should().BeLessThanOrEqualTo(boxWidth, "\"{0}\" must fit its box", drawn);
                }
            }
        }
    }

    [Theory]
    [InlineData(Layout.Html)]
    [InlineData(Layout.Unicode)]
    [InlineData(Layout.Ascii)]
    public void WrappedLines_KeepEveryLetter(Layout layout)
    {
        foreach (string text in Texts())
        {
            var drawn = new StringBuilder();

            for (MultilinesFontInfo line = Wrap(layout, text, MIN_BOX_WIDTH * 2); line != null; line = line.Next)
                drawn.Append(LineText(line));

            drawn.Replace(" ", string.Empty).ToString().Should().Be(text.Replace(" ", string.Empty));
        }
    }

    public void Dispose()
    {
        _files.Dispose();

        try
        {
            Directory.Delete(_directory, true);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            // The loader can still hold the font files open; the system clears the temporary folder later.
        }
    }

    private static string[] Texts()
    {
        const string LETTERS = "abcdefgilmwW,.'";
        var random = new Random(7);

        string Word() =>
            new(Enumerable.Range(0, random.Next(1, 12)).Select(_ => LETTERS[random.Next(LETTERS.Length)]).ToArray());

        return Enumerable.Range(0, RANDOM_TEXTS)
            .Select(_ => string.Join(' ', Enumerable.Range(0, 40).Select(_ => Word())))
            .Prepend(QUEST_TEXT)
            .ToArray();
    }

    private static string LineText(MultilinesFontInfo line) =>
        new(Enumerable.Range(0, line.Data.Length).Select(i => line.Data.Buffer[i].Item).ToArray());

    private MultilinesFontInfo Wrap(Layout layout, string text, int width)
    {
        const TEXT_ALIGN_TYPE LEFT = TEXT_ALIGN_TYPE.TS_LEFT;

        if (layout == Layout.Ascii)
            return _files.Fonts.GetInfoASCII(ASCII_FONT, text, text.Length, LEFT, 0, width);

        _files.Fonts.SetUseHTML(layout == Layout.Html);

        return _files.Fonts.GetInfoUnicode(UNICODE_FONT, text, text.Length, LEFT, 0, width);
    }

    private int DrawnWidth(Layout layout, char c)
    {
        if (layout == Layout.Ascii)
            return _files.Fonts.GetCharWidthASCII(ASCII_FONT, c);

        return c == ' ' ? DRAWN_SPACE_WIDTH : _files.Fonts.GetCharWidthUnicode(UNICODE_FONT, c);
    }

    private static byte GlyphWidth(char c) => c switch
    {
        ' ' or ',' or '.' or '\'' or 'i' or 'l' => 2,
        'm' or 'w' or 'M' or 'W' => 13,
        _ => (byte)(4 + c % 6)
    };

    private static void WriteAsciiFont(string path)
    {
        using var writer = new BinaryWriter(File.Create(path));
        writer.Write((byte)0);

        for (int i = 0; i < ASCII_CHAR_COUNT; i++)
        {
            byte width = GlyphWidth((char)(i + FIRST_ASCII_CHAR));
            writer.Write(width);
            writer.Write((byte)GLYPH_HEIGHT);
            writer.Write((byte)0);
            writer.Write(new byte[width * GLYPH_HEIGHT * sizeof(ushort)]);
        }
    }

    private static void WriteUnicodeFont(string path)
    {
        int lastChar = FIRST_ASCII_CHAR + ASCII_CHAR_COUNT;
        var offsets = new int[UNICODE_CHAR_COUNT];
        using var glyphs = new MemoryStream();

        for (int c = FIRST_ASCII_CHAR; c < lastChar; c++)
        {
            byte width = GlyphWidth((char)c);
            offsets[c] = UNICODE_CHAR_COUNT * sizeof(int) + (int)glyphs.Position;
            glyphs.Write([0, 0, width, GLYPH_HEIGHT]);
            glyphs.Write(new byte[((width - 1) / 8 + 1) * GLYPH_HEIGHT]);
        }

        using var writer = new BinaryWriter(File.Create(path));

        foreach (int offset in offsets)
            writer.Write(offset);

        writer.Write(glyphs.ToArray());
    }
}
