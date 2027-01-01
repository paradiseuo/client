using ClassicUO.Game.Managers.Hotkeys;
using FluentAssertions;
using SDL3;
using Xunit;

namespace ClassicUO.UnitTests.Game.Managers.Hotkeys;

public class HotKeyEntryTests
{
    private const SDL.SDL_Keymod CTRL = SDL.SDL_Keymod.SDL_KMOD_LCTRL;
    private const SDL.SDL_Keymod CTRL_SHIFT = CTRL | SDL.SDL_Keymod.SDL_KMOD_LSHIFT;

    private readonly HotKeyEntry _entry = new("test", "Test", new HotkeyBinding(SDL.SDL_Keycode.SDLK_Q, CTRL), null);

    [Fact]
    public void IsFor_TakesItsOwnKey() => _entry.IsFor(SDL.SDL_Keycode.SDLK_Q, CTRL).Should().BeTrue();

    [Theory]
    [InlineData(SDL.SDL_Keycode.SDLK_Q, SDL.SDL_Keymod.SDL_KMOD_NONE)]
    [InlineData(SDL.SDL_Keycode.SDLK_Q, CTRL_SHIFT)]
    [InlineData(SDL.SDL_Keycode.SDLK_W, CTRL)]
    public void IsFor_RefusesOthers(SDL.SDL_Keycode key, SDL.SDL_Keymod mod) => _entry.IsFor(key, mod).Should().BeFalse();

    [Fact]
    public void IsFor_CanAllowMoreModifiers() => _entry.IsFor(SDL.SDL_Keycode.SDLK_Q, CTRL_SHIFT, true).Should().BeTrue();

    [Fact]
    public void IsFor_RefusesEverythingWhileOff()
    {
        _entry.Enabled = false;

        _entry.IsFor(SDL.SDL_Keycode.SDLK_Q, CTRL).Should().BeFalse();
    }
}
