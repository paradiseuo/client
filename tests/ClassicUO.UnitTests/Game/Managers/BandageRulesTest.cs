using ClassicUO.Game.Managers;
using FluentAssertions;
using Xunit;

namespace ClassicUO.UnitTests.Game.Managers
{
    public class BandageRulesTest
    {
        [Theory]
        [InlineData(0, 16600)]
        [InlineData(50, 13600)]
        [InlineData(100, 10600)]
        [InlineData(120, 10600)]
        public void OnSelf_ShortensWithDexterityUpTo100(int dexterity, int expected) =>
            BandageRules.GetTimeMs(dexterity, onSelf: true).Should().Be(expected);

        [Theory]
        [InlineData(39, 5000)]
        [InlineData(40, 4000)]
        [InlineData(99, 4000)]
        [InlineData(100, 3000)]
        public void OnOthers_FollowsTheShardsSteps(int dexterity, int expected) =>
            BandageRules.GetTimeMs(dexterity, onSelf: false).Should().Be(expected);

        [Theory]
        [InlineData(60, 60, true)]
        [InlineData(59.9f, 100, false)]
        [InlineData(100, 59.9f, false)]
        public void Curing_NeedsBothSkillsAt60(float healing, float lore, bool expected) =>
            BandageRules.CanCure(healing, lore).Should().Be(expected);
    }
}
