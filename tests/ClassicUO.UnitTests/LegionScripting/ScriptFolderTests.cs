#nullable enable

using System;
using System.IO;
using ClassicUO.LegionScripting;
using FluentAssertions;
using Xunit;

namespace ClassicUO.UnitTests.LegionScripting;

public sealed class ScriptFolderTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());

    private string OldFolder => Path.Combine(_root, "LegionScripts");
    private string Folder => Path.Combine(_root, "Data", "Scripts");

    public ScriptFolderTests() => Directory.CreateDirectory(_root);

    public void Dispose() => Directory.Delete(_root, true);

    [Fact]
    public void UsesTheNewFolderOnAFreshInstall() => ScriptFolder.Resolve(_root).Should().Be(Folder);

    [Fact]
    public void MovesTheOldFolderWithItsGroups()
    {
        Write(Path.Combine(OldFolder, "group", "loot.py"), "old");
        Write(Path.Combine(OldFolder, "LegionScripts.csproj"), "generated");

        ScriptFolder.Resolve(_root).Should().Be(Folder);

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

        ScriptFolder.Resolve(_root).Should().Be(Folder);

        File.ReadAllText(Path.Combine(Folder, "same.py")).Should().Be("new");
        File.ReadAllText(Path.Combine(Folder, "other.py")).Should().Be("other");
        File.ReadAllText(Path.Combine(OldFolder, "same.py")).Should().Be("old");
    }

    [Fact]
    public void MovesTheMacrosFolderAndPrefersItOverTheOldestOne()
    {
        string macros = Path.Combine(_root, "Data", "Macros");
        Write(Path.Combine(macros, "group", "same.py"), "newer");
        Write(Path.Combine(macros, "Macros.csproj"), "generated");
        Write(Path.Combine(OldFolder, "group", "same.py"), "older");

        ScriptFolder.Resolve(_root).Should().Be(Folder);

        File.ReadAllText(Path.Combine(Folder, "group", "same.py")).Should().Be("newer");
        File.Exists(Path.Combine(Folder, "Macros.csproj")).Should().BeFalse();
        Directory.Exists(macros).Should().BeFalse();
        File.ReadAllText(Path.Combine(OldFolder, "group", "same.py")).Should().Be("older");
    }

    private static void Write(string path, string contents)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, contents);
    }
}
