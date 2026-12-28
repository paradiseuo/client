using ClassicUO.Game.Managers;
using FluentAssertions;
using Xunit;

namespace ClassicUO.UnitTests.Game;

/// <summary>Covers how often the Loot Helper asks for a corpse that doesn't open.</summary>
public class CorpseOpenAttemptsTests
{
    private const uint CORPSE = 0x40000001;
    private const uint OTHER = 0x40000002;

    [Fact]
    public void CanTry_WaitsForAnAnswerThenAllowsOneMore()
    {
        var attempts = new CorpseOpenAttempts();
        attempts.CanTry(CORPSE, 0).Should().BeTrue();

        attempts.Add(CORPSE, 0);
        attempts.CanTry(CORPSE, CorpseOpenAttempts.ANSWER_TIME_MS - 1).Should().BeFalse();
        attempts.CanTry(CORPSE, CorpseOpenAttempts.ANSWER_TIME_MS).Should().BeTrue();
        attempts.CanTry(OTHER, 0).Should().BeTrue();

        attempts.Add(CORPSE, CorpseOpenAttempts.ANSWER_TIME_MS);
        attempts.CanTry(CORPSE, long.MaxValue).Should().BeFalse();
    }

    [Fact]
    public void KeepOnly_StartsOverForACorpseThatWasLeftBehind()
    {
        var attempts = new CorpseOpenAttempts();
        attempts.Add(CORPSE, 0);
        attempts.Add(OTHER, 0);

        attempts.KeepOnly([OTHER]);

        attempts.CanTry(CORPSE, 0).Should().BeTrue();
        attempts.CanTry(OTHER, 0).Should().BeFalse();
    }
}
