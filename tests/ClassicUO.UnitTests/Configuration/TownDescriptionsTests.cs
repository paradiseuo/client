using System.Collections.Generic;
using System.IO;
using ClassicUO.Configuration;
using ClassicUO.Network;
using FluentAssertions;
using Xunit;

namespace ClassicUO.UnitTests.Configuration;

public class TownDescriptionsTests
{
    /// <summary>The lines of text that fit in the box at character creation.</summary>
    private const int VISIBLE_LINES = 19;

    /// <summary>The letters that fit on one of its lines, on the low side, since the UO font isn't in the tests.</summary>
    private const int LETTERS_PER_LINE = 23;

    [Theory]
    [InlineData("Britain")]
    [InlineData("Jhelom")]
    [InlineData("Minoc")]
    [InlineData("Moonglow")]
    [InlineData("Skara Brae\0\0\0")]
    [InlineData("Trinsic")]
    [InlineData("Vesper")]
    [InlineData("Yew")]
    public void EveryStartingTown_HasADescription(string town)
    {
        string path = Path.GetTempFileName();

        try
        {
            LangIniSerializer.RefreshEnglish(path);
            Dictionary<string, string> english = LangIniSerializer.Parse(File.ReadAllText(path));

            string description = english.Should().ContainKey(TownDescriptions.GetKey(town)).WhoseValue;

            description.Should().Contain("<b>Guild halls</b>");
            CountLines(description).Should().BeLessThanOrEqualTo(VISIBLE_LINES, "the box has no scroll bar");
        }
        finally
        {
            File.Delete(path);
        }
    }

    private static int CountLines(string description)
    {
        int lines = 0;

        foreach (string paragraph in description.Replace("<b>", "").Replace("</b>", "").Split("<br>"))
        {
            int length = 0;
            lines++;

            foreach (string word in paragraph.Split(' '))
            {
                if (length > 0 && length + 1 + word.Length > LETTERS_PER_LINE)
                {
                    lines++;
                    length = 0;
                }

                length += (length > 0 ? 1 : 0) + word.Length;
            }
        }

        return lines;
    }
}
