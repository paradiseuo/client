#nullable enable

using System.Collections.Generic;
using System.Linq;
using ClassicUO.Game.Managers;
using ClassicUO.LegionScripting;
using FluentAssertions;
using Xunit;

namespace ClassicUO.UnitTests.LegionScripting;

/// <summary>Covers how the shared scripts are sorted into the skills window's categories.</summary>
public class LibraryCategoriesTests
{
    // Every training script in the scripts repository.
    private static readonly string[] _trainingScripts =
    [
        "Alchemy", "Anatomy", "Animal Lore", "Archery", "Arms Lore",
        "Begging", "Blacksmithing", "Camping", "Carpentry", "Cartography",
        "Cooking", "Detecting Hidden", "Discordance", "Evaluating Intelligence", "Fencing",
        "Fishing", "Fletching", "Forensic Evaluation", "Healing", "Herding",
        "Hiding", "Inscription", "Item Identification", "Lockpicking", "Lumberjacking",
        "Mace Fighting", "Magery", "Meditation", "Mining", "Musicianship",
        "Parrying", "Peacemaking", "Poisoning", "Provocation", "Remove Trap",
        "Resisting Spells", "Snooping", "Spirit Speak", "Stealth", "Swordsmanship",
        "Tactics", "Tailoring", "Taste Identification", "Tinkering", "Tracking",
        "Veterinary", "Wrestling"
    ];

    [Fact]
    public void EveryTrainingScriptFitsASkillCategory()
    {
        List<(string Name, HashSet<int> Skills)> groups = DefaultSkillGroups.All
            .Select(group => (group.NameKey, group.Skills.Select(skill => (int)skill).ToHashSet()))
            .ToList();
        LibraryEntry[] entries = _trainingScripts.Select(name => Entry("Training", name)).ToArray();

        List<(string Name, List<LibraryEntry> Entries)> categories = LibraryCategories.Sort(entries, groups).Skills;

        categories.Select(category => category.Name).Should().Equal(groups.Select(group => group.Name));
        categories.Sum(category => category.Entries.Count).Should().Be(entries.Length);
    }

    [Fact]
    public void OtherScriptsKeepTheirFolder()
    {
        LibraryCategories.Sort([Entry("Utility", "Auto Bandage"), Entry("Utility", "7")], [("Magic", [7])]).Others
            .Select(category => $"{category.Name}: {category.Entries.Count}")
            .Should()
            .Equal("Utility: 2");
    }

    [Fact]
    public void AFolderNamedAfterACategoryJoinsIt()
    {
        LibraryCategories.Sort([Entry("Gathering", "Kindling"), Entry("Training", "Mining")], [("Gathering", [45])]).Skills
            .Select(category => $"{category.Name}: {category.Entries.Count}")
            .Should()
            .Equal("Gathering: 2");
    }

    private static LibraryEntry Entry(string folder, string name) => new($"{folder}/{name}.py", folder, $"{name}.py");
}
