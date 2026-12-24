using System.Collections.Generic;
using System.Linq;
using ClassicUO.Assets;
using ClassicUO.Game.UI.Gumps.CharCreation;
using FluentAssertions;
using Xunit;

namespace ClassicUO.UnitTests.Game.UI;

/// <summary>
///     The server drops the stats or skills of a new character that break its rules, without a message,
///     so every starting point has to follow them.
/// </summary>
public class StartingPointTests
{
    [Fact]
    public void ReadyMade_SkillsFollowTheServersRules()
    {
        foreach (StartingPoint start in StartingPoint.ReadyMade)
        {
            start.Skills.Should().HaveCount(StartingPoint.SKILL_COUNT, start.NameKey);
            start.Skills.Sum(s => s.Points).Should().Be(StartingPoint.SKILL_POINTS, start.NameKey);
            start.Skills.Select(s => s.Skill).Should().OnlyHaveUniqueItems(start.NameKey);
            start.Skills.All(s => s.Points <= StartingPoint.MAX_SKILL).Should().BeTrue(start.NameKey);
            start.Skills.All(s => StartingPoint.IsOffered((int)s.Skill)).Should().BeTrue(start.NameKey);
        }
    }

    [Fact]
    public void EveryStart_StatsStayInsideTheLimits()
    {
        IEnumerable<StartingPoint> all = StartingPoint.ReadyMade.Append(StartingPoint.Custom);

        foreach (StartingPoint start in all)
        {
            start.Dexterity.Should().BeInRange
                (StartingPoint.MIN_STAT, StartingPoint.SHARED_STAT_POINTS - StartingPoint.MIN_STAT, start.NameKey);
        }

        (StartingPoint.STRENGTH + StartingPoint.SHARED_STAT_POINTS).Should().Be(90);
    }

    [Theory]
    [InlineData(SkillEntry.HardCodedName.Begging)]
    [InlineData(SkillEntry.HardCodedName.Stealth)]
    [InlineData(SkillEntry.HardCodedName.Disarm)]
    [InlineData(SkillEntry.HardCodedName.Necromancy)]
    [InlineData(SkillEntry.HardCodedName.Throwing)]
    public void IsOffered_LeavesOutSkillsNewCharactersCannotUse(SkillEntry.HardCodedName skill)
    {
        StartingPoint.IsOffered((int)skill).Should().BeFalse();
    }
}
