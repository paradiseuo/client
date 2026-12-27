using System;
using System.IO;
using System.Text.Json.Nodes;
using ClassicUO.Configuration;
using ClassicUO.UnitTests.Fixtures;
using FluentAssertions;
using Xunit;

namespace ClassicUO.UnitTests.Configuration;

/// <summary>Covers two open clients saving the same settings file.</summary>
[Collection(CorruptFileReportCollection.Name)]
public sealed class JsonSaveMergeTests : IDisposable
{
    private readonly string _directory = Directory.CreateTempSubdirectory("json-save-merge-").FullName;

    private string FilePath => Path.Combine(_directory, MigratingSave.TestFileName);

    public JsonSaveMergeTests() => File.WriteAllText(FilePath, """{"salutation":"hi","schema_version":1}""");

    public void Dispose() => Directory.Delete(_directory, true);

    [Fact]
    public void ChangedOnlyElsewhere_IsKept()
    {
        MigratingSave save = MigratingSave.LoadFromPath(FilePath);
        ChangeElsewhere("theirs");

        save.Save();
        File.ReadAllText(FilePath).Should().Contain("theirs");

        // The older value is still in memory, and must not come back on a later save either.
        save.Save();
        File.ReadAllText(FilePath).Should().Contain("theirs");
    }

    [Fact]
    public void ChangedInBoth_TakesTheNewest()
    {
        MigratingSave save = MigratingSave.LoadFromPath(FilePath);
        ChangeElsewhere("theirs");

        save.Salutation = "mine";
        save.Save();

        File.ReadAllText(FilePath).Should().Contain("mine").And.NotContain("theirs");
    }

    [Fact]
    public void DamagedElsewhere_IsReplaced()
    {
        MigratingSave save = MigratingSave.LoadFromPath(FilePath);
        File.WriteAllText(FilePath, "{ not json");

        save.Save();

        File.ReadAllText(FilePath).Should().Contain("hi");
    }

    [Fact]
    public void Merge_KeepsBothSidesAndDropsWhatWasReset()
    {
        var disk = (JsonObject)JsonNode.Parse("""{"sound":10,"color":1,"list":[1],"zoom":2}""")!;
        var before = (JsonObject)JsonNode.Parse("""{"sound":50,"color":1,"list":[1],"zoom":2}""")!;
        var after = (JsonObject)JsonNode.Parse("""{"sound":50,"color":7,"list":[1,2]}""")!;

        JsonMerge.Apply(disk, before, after);

        disk.ToJsonString().Should().Be("""{"sound":10,"color":7,"list":[1,2]}""");
    }

    private void ChangeElsewhere(string salutation) =>
        File.WriteAllText(FilePath, $$"""{"salutation":"{{salutation}}","schema_version":1}""");
}
