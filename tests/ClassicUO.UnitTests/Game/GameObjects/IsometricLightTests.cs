#nullable enable

using ClassicUO.Game.GameObjects;
using Xunit;

namespace ClassicUO.UnitTests.Game.GameObjects;

public class IsometricLightTests
{
    private const float DARK = 2 / 32f;

    private uint _now = 10_000;

    [Fact]
    public void EnteringADarkPlace_FadesInsteadOfJumping()
    {
        IsometricLight light = CreateInDaylight();

        light.Overall = 30;

        Assert.Equal(1f, light.IsometricLevel);
        Assert.True(light.IsFading);

        _now += 750;
        Assert.InRange(light.IsometricLevel, DARK + 0.1f, 0.9f);

        _now += 750;
        Assert.Equal(DARK, light.IsometricLevel);
        Assert.False(light.IsFading);
    }

    [Fact]
    public void RepeatedLight_DoesNotRestartTheFade()
    {
        IsometricLight light = CreateInDaylight();

        light.Overall = 30;
        _now += 1000;
        light.Overall = 30;
        _now += 500;

        Assert.False(light.IsFading);
        Assert.Equal(DARK, light.IsometricLevel);
    }

    [Fact]
    public void TurningBack_FadesFromTheCurrentBrightness()
    {
        IsometricLight light = CreateInDaylight();

        light.Overall = 30;
        _now += 750;
        float halfway = light.IsometricLevel;
        light.Overall = 0;

        Assert.Equal(halfway, light.IsometricLevel);

        _now += 1500;
        Assert.Equal(1f, light.IsometricLevel);
    }

    [Fact]
    public void Flash_IsInstantAndKeepsTheDarkness()
    {
        IsometricLight light = CreateInDaylight();
        light.Overall = 30;
        _now += 1500;

        light.BeginFlash();
        Assert.Equal(1f, light.IsometricLevel);

        light.EndFlash();
        Assert.Equal(DARK, light.IsometricLevel);
    }

    [Fact]
    public void Login_AppliesEveryLightAtOnce()
    {
        IsometricLight light = CreateInDaylight();

        light.BeginLogin();
        light.Overall = 30;
        Assert.Equal(DARK, light.IsometricLevel);

        light.Personal = 26;
        Assert.Equal(26 / 32f, light.IsometricLevel);
        Assert.False(light.IsFading);
    }

    private IsometricLight CreateInDaylight()
    {
        var light = new IsometricLight(() => _now) { Overall = 0, Personal = 0 };
        _now += 5000;

        return light;
    }
}
