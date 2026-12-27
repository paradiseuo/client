#nullable enable

using System.Text.Json;
using System.Text.Json.Nodes;
using ClassicUO.Configuration;
using FluentAssertions;
using Xunit;

namespace ClassicUO.UnitTests.Configuration;

/// <summary>Covers splitting a profile between the account and the character.</summary>
public sealed class ProfilePartsTests
{
    private static JsonObject Whole(Profile profile) =>
        JsonSerializer.SerializeToNode(profile, ProfileJsonContext.DefaultToUse.Profile)!.AsObject();

    [Fact]
    public void EverySetting_IsInExactlyOnePart()
    {
        JsonObject whole = Whole(new Profile());
        JsonObject character = ProfileParts.GetCharacterPart(whole);
        JsonObject account = ProfileParts.GetAccountPart(whole);

        (character.Count + account.Count).Should().Be(whole.Count);
        character.Should().ContainKey("grab_bag_serial").And.ContainKey("world_map_position");
        account.Should().ContainKey("speech_delay").And.ContainKey("always_run");
    }

    [Fact]
    public void Join_TakesEachSettingFromItsOwnSide()
    {
        var account = new JsonObject { ["speech_delay"] = 70, ["grab_bag_serial"] = 9 };
        var character = new JsonObject { ["speech_delay"] = 5, ["grab_bag_serial"] = 1 };

        JsonObject whole = ProfileParts.Join(account, character);

        whole.ToJsonString().Should().Be("""{"speech_delay":70,"grab_bag_serial":1}""");
    }

    [Fact]
    public void AccountOptions_SurviveTheFile()
    {
        string json = JsonSerializer.Serialize(
            new AccountOptions { Values = Whole(new Profile { SpeechDelay = 42 }) },
            AccountOptionsJsonContext.Default.AccountOptions
        );

        JsonObject values = JsonSerializer.Deserialize(json, AccountOptionsJsonContext.Default.AccountOptions)!.Values!;
        Profile back = ProfileParts.Join(values, new JsonObject()).Deserialize(ProfileJsonContext.DefaultToUse.Profile)!;

        back.SpeechDelay.Should().Be(42);
    }
}
