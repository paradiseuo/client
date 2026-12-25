#nullable enable

using System;
using System.IO;
using ClassicUO.LegionScripting;
using FluentAssertions;
using Xunit;

namespace ClassicUO.UnitTests.LegionScripting;

public sealed class MacroFolderTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());

    private string OldFolder => Path.Combine(_root, "LegionScripts");
    private string Folder => Path.Combine(_root, "Data", "Macros");

    public MacroFolderTests() => Directory.CreateDirectory(_root);

    public void Dispose() => Directory.Delete(_root, true);

    [Fact]
    public void UsesTheNewFolderOnAFreshInstall() => MacroFolder.Resolve(_root).Should().Be(Folder);

    [Fact]
    public void MovesTheOldFolderWithItsGroups()
    {
        Write(Path.Combine(OldFolder, "group", "loot.py"), "old");
        Write(Path.Combine(OldFolder, "LegionScripts.csproj"), "generated");

        MacroFolder.Resolve(_root).Should().Be(Folder);

        File.ReadAllText(Path.Combine(Folder, "group", "loot.py")).Should().Be("old");
        File.Exists(Path.Combine(Folder, "LegionScripts.csproj")).Should().BeFalse();
        Directory.Exists(OldFolder).Should().BeFalse();
    }

    [Fact]
    public void KeepsBothCopiesWhenAFileIsInBothFolders()
    {
        Write(Path.Combine(OldFolder, "same.py"), "old");
        Write(Path.Combine(OldFolder, "other.py"), "other");
        Write(Path.Combine(Folder, "same.py"), "new");

        MacroFolder.Resolve(_root).Should().Be(Folder);

        File.ReadAllText(Path.Combine(Folder, "same.py")).Should().Be("new");
        File.ReadAllText(Path.Combine(Folder, "other.py")).Should().Be("other");
        File.ReadAllText(Path.Combine(OldFolder, "same.py")).Should().Be("old");
    }

    private static void Write(string path, string contents)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, contents);
    }
}
