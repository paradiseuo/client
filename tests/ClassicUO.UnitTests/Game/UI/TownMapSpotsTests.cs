using System.Linq;
using ClassicUO.Assets;
using ClassicUO.Game.UI.Gumps.CharCreation;
using ClassicUO.Network;
using FluentAssertions;
using Xunit;

namespace ClassicUO.UnitTests.Game.UI;

public class TownMapSpotsTests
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
    public void EveryStartingTown_HasBothPicturesOfItsName(string town) => ShouldHaveBothPictures(TownDescriptions.GetKey(town));

    [Fact]
    public void TheGem_HasBothPictures() => ShouldHaveBothPictures(TownMapSpots.GEM_KEY);

    private static void ShouldHaveBothPictures(string key)
    {
        string[] pictures = typeof(ExternalImageLoader).Assembly.GetManifestResourceNames();

        pictures.Count(name => name.EndsWith(".gumpartassets." + TownMapSpots.GetPicture(key, false))).Should().Be(1);
        pictures.Count(name => name.EndsWith(".gumpartassets." + TownMapSpots.GetPicture(key, true))).Should().Be(1);
    }
}
