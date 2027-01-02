#nullable enable

using ClassicUO.Game.Data;
using ClassicUO.Game.GameObjects;
using FluentAssertions;
using Xunit;

namespace ClassicUO.UnitTests.Game.GameObjects
{
    public class StepPacingTests
    {
        [Fact]
        public void AStepOnTimeTakesTheWholePace()
        {
            StepPacing.GetDuration(300, late: 0, movesBehind: 0).Should().Be(300);
        }

        [Theory]
        [InlineData(300, 30, 0, 270)]
        [InlineData(300, 300, 0, 225)]
        [InlineData(300, 0, 1, 225)]
        [InlineData(300, 900, 2, 225)]
        public void ALateStepCatchesUpALittleAtATime(int cadence, int late, int movesBehind, int expected)
        {
            StepPacing.GetDuration(cadence, late, movesBehind).Should().Be(expected);
        }

        [Fact]
        public void ALongQueueCatchesUpFaster()
        {
            StepPacing.GetDuration(300, late: 900, movesBehind: 3).Should().Be(150);
        }

        [Fact]
        public void AStepNeverReadsAsATeleport()
        {
            StepPacing.GetDuration(40, late: 200, movesBehind: 4).Should().Be(MovementSpeed.STEP_DELAY_MIN);
        }

        [Theory]
        [InlineData(300, 300, false)]
        [InlineData(360, 300, false)]
        [InlineData(900, 300, true)]
        [InlineData(900, 0, false)]
        public void OnlyALongGapIsAPause(int elapsed, int pace, bool expected)
        {
            StepPacing.IsPause(elapsed, pace).Should().Be(expected);
        }

        [Theory]
        [InlineData(400, false, 80)]
        [InlineData(200, true, 80)]
        [InlineData(300, false, 60)]
        [InlineData(250, true, 100)]
        [InlineData(175, false, 50)]
        [InlineData(600, true, 120)]
        public void LegsKeepUpWithTheGround(int pace, bool hasRunLegs, int expected)
        {
            StepPacing.GetLegDelay(pace, hasRunLegs).Should().Be(expected);
        }

        [Fact]
        public void AKindOfCreatureIsRememberedByItsBody()
        {
            const ushort body = 0xFFF0;

            StepPacing.GetRunPace(body).Should().Be(StepPacing.UNKNOWN_RUN);

            StepPacing.RememberRunPace(body, 300);
            StepPacing.GetRunPace(body).Should().Be(300);

            StepPacing.RememberRunPace(body, 500);
            StepPacing.GetRunPace(body).Should().Be(350);
        }
    }
}
