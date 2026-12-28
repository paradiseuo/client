using ClassicUO.Game.Data;
using FluentAssertions;
using Xunit;

namespace ClassicUO.UnitTests.Game;

/// <summary>Covers when a character who ran out of stamina can run again.</summary>
public class RunningBreathTests
{
    [Fact]
    public void Update_MakesASpentCharacterWalkUntilTheyRecover()
    {
        var breath = new RunningBreath();

        StepsOf(breath, 100, 5, 2, 1, 2, 9, 10, 5).Should().Equal(false, false, true, true, true, false, false);
    }

    [Fact]
    public void Update_LetsALowMaximumRecoverWhenFull()
    {
        var breath = new RunningBreath();

        StepsOf(breath, 6, 1, 5, 6).Should().Equal(true, true, false);
    }

    [Fact]
    public void Update_IgnoresStaminaTheServerHasNotSentYet()
    {
        var breath = new RunningBreath();

        StepsOf(breath, 0, 0).Should().Equal(false);
    }

    private static bool[] StepsOf(RunningBreath breath, int maximum, params int[] stamina)
    {
        var spent = new bool[stamina.Length];

        for (int i = 0; i < stamina.Length; i++)
        {
            breath.Update(stamina[i], maximum);
            spent[i] = breath.IsSpent;
        }

        return spent;
    }
}
