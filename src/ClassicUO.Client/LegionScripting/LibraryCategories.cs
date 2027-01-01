#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using ClassicUO.Configuration;
using ClassicUO.Game.Managers;
using SkillId = ClassicUO.Assets.SkillEntry.HardCodedName;

namespace ClassicUO.LegionScripting;

/// <summary>Sorts the shared scripts into the categories of the skills window.</summary>
internal static class LibraryCategories
{
    // Scripts are named after the skill's page on the wiki, which these skills' names in the client differ from.
    private static readonly Dictionary<string, SkillId> _skillsByWikiName = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Blacksmithing"] = SkillId.Blacksmith,
        ["Detecting Hidden"] = SkillId.DetectHidden,
        ["Discordance"] = SkillId.Enticement,
        ["Evaluating Intelligence"] = SkillId.EvaluateIntelligence,
        ["Fletching"] = SkillId.Bowcraft,
        ["Item Identification"] = SkillId.ItemID,
        ["Musicianship"] = SkillId.Musicanship,
        ["Remove Trap"] = SkillId.Disarm
    };

    /// <summary>Finds the skill that a script is named after.</summary>
    /// <param name="name">The script's name.</param>
    /// <returns>The skill, or null when the name isn't a skill's.</returns>
    public static SkillId? FindSkill(string name)
    {
        if (_skillsByWikiName.TryGetValue(name, out SkillId skill))
            return skill;

        string joined = name.Replace(" ", "");

        // Letters only, since TryParse would also read a number as a skill.
        return joined.All(char.IsLetter) && Enum.TryParse(joined, true, out skill) ? skill : null;
    }

    /// <summary>
    /// Sorts scripts into the default skill groups, whatever a player has made of theirs, since those are only for the
    /// skills window.
    /// </summary>
    /// <param name="entries">The scripts, in the order they're shown.</param>
    /// <returns>The skill categories, and apart from them the folders of the scripts that fit none.</returns>
    public static (List<(string Name, List<LibraryEntry> Entries)> Skills, List<(string Name, List<LibraryEntry> Entries)> Others) Sort(
        IReadOnlyList<LibraryEntry> entries
    ) => Sort(
        entries,
        DefaultSkillGroups.All
            .Select(group => (TazLang.Get(group.NameKey), group.Skills.Select(skill => (int)skill).ToHashSet()))
            .ToList()
    );

    /// <summary>
    /// Sorts scripts into categories, leaving out empty ones. A script that isn't named after a skill joins the
    /// category that shares its folder's name, so the list never shows the same name twice.
    /// </summary>
    /// <param name="entries">The scripts, in the order they're shown.</param>
    /// <param name="skillGroups">Each skill category's name and the skills in it, in the order they're shown.</param>
    /// <returns>The skill categories, and apart from them the folders of the scripts that fit none.</returns>
    public static (List<(string Name, List<LibraryEntry> Entries)> Skills, List<(string Name, List<LibraryEntry> Entries)> Others) Sort(
        IReadOnlyList<LibraryEntry> entries,
        IReadOnlyList<(string Name, HashSet<int> Skills)> skillGroups
    )
    {
        var categories = new List<(string Name, List<LibraryEntry> Entries)>();
        List<LibraryEntry> left = entries.ToList();

        foreach ((string name, HashSet<int> skills) in skillGroups)
        {
            List<LibraryEntry> matches = left
                .Where(entry => FindSkill(entry.Name) is { } skill
                    ? skills.Contains((int)skill)
                    : entry.Folder.Equals(name, StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (matches.Count == 0)
                continue;

            left.RemoveAll(matches.Contains);
            categories.Add((name, matches));
        }

        return (categories, left.GroupBy(entry => entry.Folder).Select(folder => (folder.Key, folder.ToList())).ToList());
    }
}
