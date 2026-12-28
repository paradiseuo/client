using System.Collections.Generic;
using System.IO;
using ClassicUO.Configuration;
using ClassicUO.Network;
using FluentAssertions;
using Xunit;

namespace ClassicUO.UnitTests.Configuration;

public class TownDescriptionsTests
{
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

            english.Should().ContainKey(TownDescriptions.GetKey(town)).WhoseValue.Should().Contain("<b>Shops</b>");
        }
        finally
        {
            File.Delete(path);
        }
    }
}
