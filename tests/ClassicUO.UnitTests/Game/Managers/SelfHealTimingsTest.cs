using ClassicUO.Game.Managers;
using FluentAssertions;
using Xunit;

namespace ClassicUO.UnitTests.Game.Managers
{
    public class SelfHealTimingsTest
    {
        [Fact]
        public void CastStartGrace_OutlastsTheShardsCure()
        {
            // Cure takes 750ms on the shard, so a shorter grace would recast on top of it.
            SelfHealTimings.CAST_START_GRACE_MS.Should().BeGreaterThan(750);
            SelfHealTimings.RECAST_DELAY_MS.Should().Be(750);
        }

        [Fact]
        public void CureVerifyWindow_PadsByTwicePing()
        {
            // 150-200ms ping: the fixed 600ms base was too short to see the poison-cleared packet,
            // causing a redundant second cure. Padding by 2x ping widens it to land comfortably after.
            SelfHealTimings.CureVerifyWindow(600, 0).Should().Be(600);
            SelfHealTimings.CureVerifyWindow(600, 200).Should().Be(1000);   // 600 + 2*200
        }

        [Fact]
        public void CureVerifyWindow_ClampsGarbagePing()
        {
            // A bad/huge ping reading must not blow the window up unbounded (clamped at 1000ms ping).
            SelfHealTimings.CureVerifyWindow(600, 999999).Should().Be(600 + 2 * 1000);
            SelfHealTimings.CureVerifyWindow(600, -50).Should().Be(600);    // negative ping ignored
        }
    }
}
