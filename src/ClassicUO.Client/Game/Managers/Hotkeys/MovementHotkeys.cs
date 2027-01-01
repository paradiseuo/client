#nullable enable

using System;
using System.Collections.Generic;
using SDL3;

namespace ClassicUO.Game.Managers.Hotkeys;

/// <summary>The ways a key can move the character, as seen on the screen. Each is one bit.</summary>
[Flags]
internal enum MoveDirections : byte
{
    None = 0,
    Up = 1,
    Left = 2,
    Down = 4,
    Right = 8
}

/// <summary>
/// The keys that move the character: two for each direction, which players can change, and the number pad. Keeps
/// track of which are held, so letting go of one doesn't stop a direction that another still holds.
/// </summary>
internal sealed class MovementHotkeys
{
    /// <summary>How many directions there are, in the order of <see cref="MoveDirections"/>.</summary>
    public const int DIRECTION_COUNT = 4;

    private const string CATEGORY = "Movement";
    private const string SECOND_KEY = ".second";

    private static readonly (string Id, string Name, SDL.SDL_Scancode Main, SDL.SDL_Scancode Second)[] _directions =
    [
        ("move.up", "Move up", SDL.SDL_Scancode.SDL_SCANCODE_W, SDL.SDL_Scancode.SDL_SCANCODE_UP),
        ("move.left", "Move left", SDL.SDL_Scancode.SDL_SCANCODE_A, SDL.SDL_Scancode.SDL_SCANCODE_LEFT),
        ("move.down", "Move down", SDL.SDL_Scancode.SDL_SCANCODE_S, SDL.SDL_Scancode.SDL_SCANCODE_DOWN),
        ("move.right", "Move right", SDL.SDL_Scancode.SDL_SCANCODE_D, SDL.SDL_Scancode.SDL_SCANCODE_RIGHT)
    ];

    private readonly Dictionary<SDL.SDL_Keycode, MoveDirections> _held = new();

    /// <summary>Registers the keys, so they're listed and changed with every other hotkey.</summary>
    /// <param name="usesMainKeys">False for a player who chose the arrow keys alone, before each direction had two.</param>
    /// <param name="keyAt">
    /// Gives the key at a place on the keyboard. The defaults are places, not letters, so that the main ones are
    /// together on any layout: WASD on QWERTY, and ZQSD on AZERTY.
    /// </param>
    public static void Register(bool usesMainKeys, Func<SDL.SDL_Scancode, SDL.SDL_Keycode> keyAt)
    {
        foreach ((string id, string name, SDL.SDL_Scancode main, SDL.SDL_Scancode second) in _directions)
        {
            HotKeyEntry entry = RegisterKey(id, name, keyAt(main));

            // A default isn't saved, which would pin its letter. It is for this player, or their choice would come back.
            entry.SavesDefault = !usesMainKeys;

            if (!usesMainKeys && !HotKeys.IsSaved(id))
                entry.Binding.Clear();

            RegisterKey(id + SECOND_KEY, name + ", second key", keyAt(second)).SavesDefault = false;
        }
    }

    /// <summary>Gives the key that the player's keyboard has at a place.</summary>
    /// <param name="place">The place, named after the key that a US keyboard has there.</param>
    /// <returns>The key, as key events report it.</returns>
    public static SDL.SDL_Keycode GetKeyAt(SDL.SDL_Scancode place) =>
        (SDL.SDL_Keycode)SDL.SDL_GetKeyFromScancode(place, SDL.SDL_Keymod.SDL_KMOD_NONE, true);

    /// <summary>Takes a key press.</summary>
    /// <param name="key">The key.</param>
    /// <param name="mod">The modifiers held with it.</param>
    /// <returns>The directions it moves in, or none if it isn't a movement key.</returns>
    public MoveDirections Press(SDL.SDL_Keycode key, SDL.SDL_Keymod mod)
    {
        MoveDirections directions = Find(key, HotkeyUtil.NormalizeMods(mod));

        if (directions != MoveDirections.None)
            _held[key] = directions;

        return directions;
    }

    /// <summary>Takes a key release.</summary>
    /// <param name="key">The key.</param>
    /// <returns>The directions that no key holds anymore.</returns>
    public MoveDirections Release(SDL.SDL_Keycode key)
    {
        if (!_held.Remove(key, out MoveDirections released))
            return MoveDirections.None;

        foreach (MoveDirections directions in _held.Values)
            released &= ~directions;

        return released;
    }

    /// <summary>Whether a mouse or controller button bound to a direction is held. Key events never report those.</summary>
    /// <param name="direction">The direction's place in <see cref="MoveDirections"/>, from 0.</param>
    /// <returns>True if one is held.</returns>
    public static bool IsButtonHeld(int direction)
    {
        string id = _directions[direction].Id;

        return IsButtonHeld(HotKeys.Get(id)) || IsButtonHeld(HotKeys.Get(id + SECOND_KEY));
    }

    private static bool IsButtonHeld(HotKeyEntry? entry) =>
        entry is { Binding: { } binding } && (binding.HasMouseButton || binding.HasController) && entry.IsPressed();

    private static HotKeyEntry RegisterKey(string id, string name, SDL.SDL_Keycode key)
    {
        HotKeyEntry entry = HotKeys.Register(id, name, new HotkeyBinding { Key = key }, CATEGORY);

        // Turning hotkeys off is for the ones that do things, and shouldn't root the character.
        entry.IgnoresGlobalDisable = true;

        return entry;
    }

    private static MoveDirections Find(SDL.SDL_Keycode key, SDL.SDL_Keymod mod)
    {
        var found = MoveDirections.None;

        for (int i = 0; i < DIRECTION_COUNT; i++)
        {
            string id = _directions[i].Id;
            var direction = (MoveDirections)(1 << i);

            if (IsOn(HotKeys.Get(id), key, mod))
                found |= direction;
            else if (IsOn(HotKeys.Get(id + SECOND_KEY), key, mod) && !IsTaken(key, mod))
                found |= direction;
        }

        if (found != MoveDirections.None)
            return found;

        MoveDirections numberPad = FindOnNumberPad(key);

        return numberPad != MoveDirections.None && !IsTaken(key, mod) ? numberPad : MoveDirections.None;
    }

    // Extra modifiers don't matter, since Shift walks.
    private static bool IsOn(HotKeyEntry? entry, SDL.SDL_Keycode key, SDL.SDL_Keymod mod) =>
        entry is { Enabled: true, Binding: { HasKey: true, HasMouseButton: false, HasController: false, WheelScroll: false } binding }
        && binding.Key == key
        && (mod & binding.Mod) == binding.Mod;

    /// <summary>
    /// Whether another hotkey does something on this key. The second keys and the number pad give way to it, so a
    /// player who put a spell on an arrow key doesn't start walking with it.
    /// </summary>
    private static bool IsTaken(SDL.SDL_Keycode key, SDL.SDL_Keymod mod)
    {
        foreach (HotKeyEntry entry in HotKeys.AllRegistered())
        {
            if (entry is { Enabled: true, OnPressed: not null, Binding.HasKey: true } && entry.Binding.Key == key && entry.Binding.Mod == mod)
                return true;
        }

        return false;
    }

    private static MoveDirections FindOnNumberPad(SDL.SDL_Keycode key) => key switch
    {
        SDL.SDL_Keycode.SDLK_KP_8 => MoveDirections.Up,
        SDL.SDL_Keycode.SDLK_KP_2 => MoveDirections.Down,
        SDL.SDL_Keycode.SDLK_KP_4 => MoveDirections.Left,
        SDL.SDL_Keycode.SDLK_KP_6 => MoveDirections.Right,
        SDL.SDL_Keycode.SDLK_KP_7 => MoveDirections.Up | MoveDirections.Left,
        SDL.SDL_Keycode.SDLK_KP_9 => MoveDirections.Up | MoveDirections.Right,
        SDL.SDL_Keycode.SDLK_KP_1 => MoveDirections.Down | MoveDirections.Left,
        SDL.SDL_Keycode.SDLK_KP_3 => MoveDirections.Down | MoveDirections.Right,
        _ => MoveDirections.None
    };
}
