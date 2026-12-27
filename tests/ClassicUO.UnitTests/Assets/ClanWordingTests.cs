using System.Collections.Generic;
using ClassicUO.Assets;
using Xunit;

namespace ClassicUO.UnitTests.Assets;

public class ClanWordingTests
{
    [Theory]
    [InlineData("a guildstone", "a clanstone")]
    [InlineData("Set the guildmaster's title.", "Set the clan leader's title.")]
    [InlineData("<center>GUILDMASTER FUNCTIONS</center>", "<center>CLAN LEADER FUNCTIONS</center>")]
    [InlineData("They are already a guildmember!", "They are already a clan member!")]
    [InlineData("Guild name: ~1_val~", "Clan name: ~1_val~")]
    public void Reword_ReplacesGuildWords(string text, string expected) => Assert.Equal(expected, ClanWording.Reword(text));

    [Fact]
    public void Apply_ChangesOnlyPlayerGuildEntries()
    {
        var entries = new Dictionary<int, string> { [1041055] = "a guild deed", [1] = "The Thieves' Guild" };

        ClanWording.Apply(entries);

        Assert.Equal("a clan deed", entries[1041055]);
        Assert.Equal("The Thieves' Guild", entries[1]);
    }
}
