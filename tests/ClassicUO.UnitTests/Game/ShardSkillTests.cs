using System.Collections.Generic;
using System.Linq;
using ClassicUO.Assets;
using ClassicUO.Common.Enums;
using ClassicUO.Game.Managers;
using FluentAssertions;
using Xunit;

namespace ClassicUO.UnitTests.Game;

public class ShardSkillTests
{
    [Fact]
    public void DefaultSkillGroups_HoldEveryShardSkillExactlyOnce()
    {
        IEnumerable<int> grouped = DefaultSkillGroups.All.SelectMany(group => group.Skills).Select(skill => (int)skill);

        grouped.OrderBy(index => index).Should().Equal(Enumerable.Range(0, SkillEntry.SHARD_SKILL_COUNT));
    }

    [Fact]
    public void GetSubTypes_LeavesOutSkillsThatAreNotOnTheShard()
    {
        MacroSubType[] subTypes = Macro.GetSubTypes(MacroType.UseSkill);

        subTypes.Should().NotContain(MacroSubType.Imbuing);
        subTypes.Should().Contain([MacroSubType.Anatomy, MacroSubType.Hiding, MacroSubType.Tracking]);
    }

    [Fact]
    public void GetSubTypes_KeepsEverySubTypeOfOtherActions()
    {
        int count = 0, offset = 0;
        Macro.GetBoundByCode(MacroType.Open, ref count, ref offset);

        Macro.GetSubTypes(MacroType.Open).Should().HaveCount(count);
    }
}
