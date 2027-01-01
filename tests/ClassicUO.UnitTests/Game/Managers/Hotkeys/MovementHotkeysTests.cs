using System;
using System.Linq;
using ClassicUO.Game.Managers.Hotkeys;
using FluentAssertions;
using SDL3;
using Xunit;

namespace ClassicUO.UnitTests.Game.Managers.Hotkeys
{
    public class MovementHotkeysTests : IDisposable
    {
        private const SDL.SDL_Keymod NO_MOD = SDL.SDL_Keymod.SDL_KMOD_NONE;
        private const string SPELL = "test.spell";

        private readonly MovementHotkeys _keys = new();

        public MovementHotkeysTests() => MovementHotkeys.Register(true, Qwerty);

        public void Dispose()
        {
            foreach (HotKeyEntry entry in HotKeys.AllRegistered().Where(e => e.Id.StartsWith("move.") || e.Id == SPELL).ToArray())
                HotKeys.Unregister(entry.Id);
        }

        private static SDL.SDL_Keycode Qwerty(SDL.SDL_Scancode place) => place switch
        {
            SDL.SDL_Scancode.SDL_SCANCODE_W => SDL.SDL_Keycode.SDLK_W,
            SDL.SDL_Scancode.SDL_SCANCODE_A => SDL.SDL_Keycode.SDLK_A,
            SDL.SDL_Scancode.SDL_SCANCODE_S => SDL.SDL_Keycode.SDLK_S,
            SDL.SDL_Scancode.SDL_SCANCODE_D => SDL.SDL_Keycode.SDLK_D,
            SDL.SDL_Scancode.SDL_SCANCODE_UP => SDL.SDL_Keycode.SDLK_UP,
            SDL.SDL_Scancode.SDL_SCANCODE_LEFT => SDL.SDL_Keycode.SDLK_LEFT,
            SDL.SDL_Scancode.SDL_SCANCODE_DOWN => SDL.SDL_Keycode.SDLK_DOWN,
            SDL.SDL_Scancode.SDL_SCANCODE_RIGHT => SDL.SDL_Keycode.SDLK_RIGHT,
            _ => SDL.SDL_Keycode.SDLK_UNKNOWN
        };

        private static SDL.SDL_Keycode Azerty(SDL.SDL_Scancode place) => place switch
        {
            SDL.SDL_Scancode.SDL_SCANCODE_W => SDL.SDL_Keycode.SDLK_Z,
            SDL.SDL_Scancode.SDL_SCANCODE_A => SDL.SDL_Keycode.SDLK_Q,
            _ => Qwerty(place)
        };

        [Fact]
        public void BothKeys_MoveTheSameWay()
        {
            _keys.Press(SDL.SDL_Keycode.SDLK_W, NO_MOD).Should().Be(MoveDirections.Up);
            _keys.Press(SDL.SDL_Keycode.SDLK_UP, NO_MOD).Should().Be(MoveDirections.Up);
        }

        [Fact]
        public void Shift_StillMoves() =>
            _keys.Press(SDL.SDL_Keycode.SDLK_D, SDL.SDL_Keymod.SDL_KMOD_LSHIFT).Should().Be(MoveDirections.Right);

        [Fact]
        public void LettingGoOfOneKey_KeepsADirectionTheOtherHolds()
        {
            _keys.Press(SDL.SDL_Keycode.SDLK_W, NO_MOD);
            _keys.Press(SDL.SDL_Keycode.SDLK_KP_7, NO_MOD);

            _keys.Release(SDL.SDL_Keycode.SDLK_KP_7).Should().Be(MoveDirections.Left);
            _keys.Release(SDL.SDL_Keycode.SDLK_W).Should().Be(MoveDirections.Up);
        }

        [Fact]
        public void Defaults_FollowTheLayout()
        {
            MovementHotkeys.Register(true, Azerty);

            _keys.Press(SDL.SDL_Keycode.SDLK_Z, NO_MOD).Should().Be(MoveDirections.Up);
            _keys.Press(SDL.SDL_Keycode.SDLK_Q, NO_MOD).Should().Be(MoveDirections.Left);
            _keys.Press(SDL.SDL_Keycode.SDLK_W, NO_MOD).Should().Be(MoveDirections.None);
        }

        [Fact]
        public void ArrowKeysAlone_LeavesTheMainKeysEmpty()
        {
            MovementHotkeys.Register(false, Qwerty);

            _keys.Press(SDL.SDL_Keycode.SDLK_W, NO_MOD).Should().Be(MoveDirections.None);
            _keys.Press(SDL.SDL_Keycode.SDLK_UP, NO_MOD).Should().Be(MoveDirections.Up);
        }

        [Fact]
        public void ChangedKey_MovesAndTheOldOneDoesNot()
        {
            HotKeys.Get("move.up").Binding = new HotkeyBinding { Key = SDL.SDL_Keycode.SDLK_E };

            _keys.Press(SDL.SDL_Keycode.SDLK_E, NO_MOD).Should().Be(MoveDirections.Up);
            _keys.Press(SDL.SDL_Keycode.SDLK_W, NO_MOD).Should().Be(MoveDirections.None);
        }

        [Theory]
        [InlineData(SDL.SDL_Keycode.SDLK_UP)]
        [InlineData(SDL.SDL_Keycode.SDLK_KP_8)]
        public void SecondKeysAndNumberPad_GiveWayToAnotherHotkey(SDL.SDL_Keycode key)
        {
            HotKeys.Register(SPELL, "Spell", new HotkeyBinding { Key = key }, onPressed: () => { });

            _keys.Press(key, NO_MOD).Should().Be(MoveDirections.None);
        }
    }
}
