#nullable enable

using System.IO;
using System.IO.Compression;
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
        using MemoryStream archive = Zip("README.md", ".github/check.py", "Utility/Kindling.py", "Training/Mining.py", "Training/Anatomy.py");

        ScriptLibrary.ReadArchive(archive)
            .Select(entry => $"{entry.Folder}: {entry.Name}: {entry.Purpose}")
            .Should()
            .Equal("Training: Anatomy: Works.", "Training: Mining: Works.", "Utility: Kindling: Works.");
    }

    [Fact]
    public void ReadsWhatAScriptSaysAboutItself()
    {
        LibraryEntry entry = LibraryEntry.FromPath("Training/Mining.py")!
            .WithDescription("# Mining\r\n#\r\n# Digs until\r\n# the ore runs out.\r\n#\r\n# Bring a shovel.\r\n#\r\n# More.\r\n\r\nimport API\r\n# Not this.");

        entry.Purpose.Should().Be("Digs until the ore runs out.");
        entry.Directions.Should().Be("Bring a shovel.");
    }

    [Fact]
    public void AScriptWithoutADescriptionIsStillListed()
    {
        LibraryEntry entry = LibraryEntry.FromPath("Training/Mining.py")!.WithDescription("import API");

        entry.Purpose.Should().BeEmpty();
        entry.Directions.Should().BeEmpty();
    }

    [Fact]
    public void KeepsTheTextToRun()
    {
        using MemoryStream archive = Zip("Training/Mining.py");

        ScriptLibrary.ReadArchive(archive).Single().Source.Should().Be("# Name\n#\n# Works.\n");
    }

    [Theory]
    [InlineData("Training/Mining.py", "Training/Mining.py")]
    [InlineData("Old Folder/Mining.py", "Training/Mining.py")]
    [InlineData("Training/Gone.py", null)]
    [InlineData("Old Folder/Twice.py", null)]
    public void FindsAScriptEvenWhenItMoved(string savedPath, string? foundPath)
    {
        using MemoryStream archive = Zip("Training/Mining.py", "Training/Twice.py", "Utility/Twice.py");
        var listing = new ScriptLibrary.Listing(ScriptLibrary.ReadArchive(archive));

        string? path = listing.Find(LibraryEntry.ID_PREFIX + savedPath)?.Path;

        path.Should().Be(foundPath);
    }

    private static MemoryStream Zip(params string[] paths)
    {
        var stream = new MemoryStream();

        using (var archive = new ZipArchive(stream, ZipArchiveMode.Create, leaveOpen: true))
        {
            foreach (string path in paths)
            {
                using var writer = new StreamWriter(archive.CreateEntry($"scripts-main/{path}").Open());
                writer.Write("# Name\n#\n# Works.\n");
            }
        }

        stream.Position = 0;

        return stream;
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
