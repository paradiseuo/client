#nullable enable

using System.Linq;
using ClassicUO.LegionScripting;
using FluentAssertions;
using Xunit;

namespace ClassicUO.UnitTests.LegionScripting;

public class ScriptLibraryTests
{
    [Fact]
    public void ListsScriptsByFolderAndName()
    {
        const string json = """
            {"sha":"1","truncated":false,"tree":[
                {"path":"README.md","type":"blob"},
                {"path":".github","type":"tree"},
                {"path":"Utility","type":"tree"},
                {"path":"Utility/Auto Bandage.py","type":"blob"},
                {"path":"Training","type":"tree"},
                {"path":"Training/Mining.py","type":"blob"},
                {"path":"Training/Anatomy.py","type":"blob"}
            ]}
            """;

        ScriptLibrary.ParseTree(json)
            .Select(entry => $"{entry.Folder}: {entry.Name}")
            .Should()
            .Equal("Training: Anatomy", "Training: Mining", "Utility: Auto Bandage");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("Loose.py")]
    [InlineData("Training/Notes.txt")]
    [InlineData("Training/Deeper/Anatomy.py")]
    [InlineData(".github/check_macros.py")]
    [InlineData("../Anatomy.py")]
    [InlineData("Training/..\\Anatomy.py")]
    [InlineData("Training/C:Anatomy.py")]
    [InlineData("Training/.py")]
    public void RefusesAnythingElse(string? path) => LibraryEntry.FromPath(path).Should().BeNull();
}
