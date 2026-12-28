using System.Linq;
using ClassicUO.Game;
using ClassicUO.Game.Data;
using FluentAssertions;
using Xunit;

namespace ClassicUO.UnitTests.Game;

/// <summary>Covers the list of effects behind the shelf above a health bar.</summary>
public class MobileEffectsTests
{
    [Fact]
    public void Set_ReplacesAnEffectWhereItStands()
    {
        var effects = new MobileEffects();
        effects.Set(Icon(BuffIconType.Weaken, "first"));
        effects.Set(Icon(BuffIconType.Poison, "poison"));
        effects.Set(Icon(BuffIconType.Weaken, "second"));

        effects.Icons.Select(icon => icon.Text).Should().Equal("second", "poison");
        effects.Version.Should().Be(3);
    }

    [Fact]
    public void Remove_OnlyCountsAsAChangeWhenTheEffectWasThere()
    {
        var effects = new MobileEffects();
        effects.Set(Icon(BuffIconType.Weaken, "weaken"));
        effects.Remove(BuffIconType.Poison);
        effects.Version.Should().Be(1);

        effects.Remove(BuffIconType.Weaken);
        effects.Icons.Should().BeEmpty();
        effects.Version.Should().Be(2);
    }

    [Fact]
    public void DropExpired_KeepsEffectsWithNoEnd()
    {
        var effects = new MobileEffects();
        effects.Set(Icon(BuffIconType.Weaken, "timed", 10));
        effects.Set(Icon(BuffIconType.Poison, "until removed"));

        effects.DropExpired((long)Time.Ticks + 9_000);
        effects.Icons.Should().HaveCount(2);

        effects.DropExpired((long)Time.Ticks + 10_000);
        effects.Icons.Should().ContainSingle(icon => icon.Text == "until removed");
    }

    private static BuffIcon Icon(BuffIconType type, string text, long seconds = 0) => new(type, 0, seconds, text);
}
