#nullable enable

using System;
using System.IO;
using System.Text.Json.Nodes;
using ClassicUO.Configuration;
using FluentAssertions;
using Xunit;

namespace ClassicUO.UnitTests.Configuration;

/// <summary>Covers bringing settings over from the folders that older versions used.</summary>
public sealed class OldSettingsTests : IDisposable
{
    private const string SERVER = "Paradise";

    private readonly string _root = Directory.CreateTempSubdirectory("old-settings-").FullName;

    private string Data => Path.Combine(_root, "ParadiseUO", "Data");
    private string Shared => Path.Combine(_root, "Settings", "Shared");
    private string Scripts => Path.Combine(_root, "Settings", "Scripts");
    private string Account => Path.Combine(_root, "Settings", "Account 1");

    public void Dispose() => Directory.Delete(_root, true);

    [Fact]
    public void SharedFiles_AreGatheredAndTheOldOnesStay()
    {
        Write("everyone", Data, "tooltip_overrides.json");
        Write("server", Data, SERVER, "tooltip_overrides.json");
        Write("friends", Data, SERVER, "friends.json");
        Write("sound", Data, "global_settings.json");
        Write("pins", Data, "Client", "userMarkers.usr");
        Write("mine", Data, SERVER, "MapMarkers", "mine.csv");
        Write("{}", Data, "Profiles", "rosalind", SERVER, "Ysolde", "profile.json");

        OldSettings.CopyShared(Data, Shared, Scripts);

        Read(Shared, "tooltip_overrides.json").Should().Be("everyone");
        Read(Shared, "server_tooltip_overrides.json").Should().Be("server");
        Read(Shared, "friends.json").Should().Be("friends");
        Read(Shared, "MapMarkers", "userMarkers.usr").Should().Be("pins");
        Read(Shared, "MapMarkers", "mine.csv").Should().Be("mine");
        File.Exists(Path.Combine(Shared, "global_settings.json")).Should().BeFalse("it belongs to the account now");
        Read(Data, SERVER, "friends.json").Should().Be("friends");
    }

    [Fact]
    public void Scripts_ComeFromTheNewestFolderFirst()
    {
        Write("new", Data, "Macros", "group", "same.py");
        Write("old", _root, "ParadiseUO", "LegionScripts", "group", "same.py");
        Write("other", _root, "ParadiseUO", "LegionScripts", "other.py");
        Write("generated", Data, "Macros", "Macros.csproj");

        OldSettings.CopyShared(Data, Shared, Scripts);

        Read(Scripts, "group", "same.py").Should().Be("new");
        Read(Scripts, "other.py").Should().Be("other");
        File.Exists(Path.Combine(Scripts, "Macros.csproj")).Should().BeFalse();
    }

    [Fact]
    public void Shared_IsNeverFilledTwice()
    {
        Directory.CreateDirectory(Shared);
        Write("friends", Data, SERVER, "friends.json");
        Write("{}", Data, "Profiles", "rosalind", SERVER, "Ysolde", "profile.json");

        OldSettings.CopyShared(Data, Shared, Scripts);

        Directory.GetFiles(Shared).Should().BeEmpty();
    }

    [Fact]
    public void Account_StartsFromTheCharacterPlayedLast()
    {
        string old = Character("Ysolde", """{"speech_delay":10,"grab_bag_serial":1}""", DateTime.UtcNow.AddDays(-3));
        string recent = Character("Oswin", """{"speech_delay":70,"grab_bag_serial":2}""", DateTime.UtcNow);
        Write("old macros", old, "macros.xml");
        Write("new macros", recent, "macros.xml");
        Write("old hotkeys", old, "hotkeys.json");
        Write("new hotkeys", recent, "hotkeys.json");
        Write("her windows", old, "gumps.xml");
        Write("""{"bandage_agent_distance":5,"last_equipment_data":{"rosalind":"1"}}""", Data, SERVER, "Rosalind", "account_settings.json");

        // The server ignores how a name is capitalized, so the folder's may differ.
        OldSettings.CopyAccount(Data, null, "ROSALIND", SERVER, Account);

        Options().Should().ContainKey("speech_delay").And.NotContainKey("grab_bag_serial");
        ((int)Options()["speech_delay"]!).Should().Be(70);
        Read(Account, "hotkeys.json").Should().Be("new hotkeys");
        File.Exists(Path.Combine(Account, "macros.xml")).Should().BeFalse("accounts start with the default macros");
        Read(Account, "account_settings.json").Should().Contain("bandage_agent_distance").And.NotContain("rosalind");
        Read(Account, "Ysolde", "gumps.xml").Should().Be("her windows");
        File.Exists(Path.Combine(Account, "Ysolde", "macros.xml")).Should().BeFalse();

        JsonNode character = JsonNode.Parse(Read(Account, "Ysolde", SettingsFolders.CHARACTER_FILE))!;
        ((int)character["grab_bag_serial"]!).Should().Be(1);
        character.AsObject().Should().NotContainKey("speech_delay");
        File.Exists(Path.Combine(old, "profile.json")).Should().BeTrue();
    }

    [Fact]
    public void Account_WithOptionsIsLeftAlone()
    {
        Character("Oswin", """{"speech_delay":70}""", DateTime.UtcNow);
        Write("""{"speech_delay":5}""", Account, AccountOptions.FILE_NAME);

        OldSettings.CopyAccount(Data, null, "rosalind", SERVER, Account);

        ((int)Options()["speech_delay"]!).Should().Be(5);
        Directory.GetDirectories(Account).Should().BeEmpty();
    }

    private JsonObject Options() => JsonNode.Parse(Read(Account, AccountOptions.FILE_NAME))!.AsObject();

    private string Character(string name, string profile, DateTime played)
    {
        string folder = Path.Combine(Data, "Profiles", "rosalind", SERVER, name);
        Write(profile, folder, "profile.json");
        File.SetLastWriteTimeUtc(Path.Combine(folder, "profile.json"), played);

        return folder;
    }

    private static string Read(params string[] path) => File.ReadAllText(Path.Combine(path));

    private static void Write(string text, params string[] path)
    {
        string file = Path.Combine(path);
        Directory.CreateDirectory(Path.GetDirectoryName(file)!);
        File.WriteAllText(file, text);
    }
}
