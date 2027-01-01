#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using ClassicUO.Common.Enums;
using SDL3;

namespace ClassicUO.Game.Managers;

/// <summary>The macros an account starts with. Players can change or delete them like any other.</summary>
internal static class DefaultMacros
{
    /// <summary>Counts the changes made to these, so accounts that started with older ones get each change once.</summary>
    public const int VERSION = 2;

    private const string TARGET_SELF = "Target Self";
    private const string ATTACK_CLOSEST = "Attack Closest Target";
    private const string TOGGLE_OPTIONS = "Toggle Options";

    /// <summary>Creates a fresh copy of each macro.</summary>
    /// <param name="keyAt">Gives the key at a place on the keyboard, for the one that's a place and not a letter.</param>
    public static List<Macro> Create(Func<SDL.SDL_Scancode, SDL.SDL_Keycode> keyAt) =>
    [
        // Under Escape on any layout.
        Build(TARGET_SELF, keyAt(SDL.SDL_Scancode.SDL_SCANCODE_GRAVE), new MacroObject(MacroType.TargetSelf, MacroSubType.MSC_NONE)),

        // Selecting also sets the last target. The Set Last Target action would ask for one with a cursor.
        Build(
            ATTACK_CLOSEST,
            SDL.SDL_Keycode.SDLK_SPACE,
            new MacroObject(MacroType.SelectNearest, MacroSubType.Hostile),
            new MacroObject(MacroType.AttackLast, MacroSubType.MSC_NONE)
        ),
        Build("Toggle Inventory", SDL.SDL_Keycode.SDLK_B, new MacroObject(MacroType.ToggleGump, MacroSubType.Backpack)),
        Build("Toggle Paperdoll", SDL.SDL_Keycode.SDLK_C, new MacroObject(MacroType.ToggleGump, MacroSubType.Paperdoll)),
        CreateToggleOptions()
    ];

    /// <summary>Brings an account's macros up to date, leaving alone any key that the player chose.</summary>
    /// <param name="macros">The account's macros.</param>
    /// <param name="version">The <see cref="VERSION"/> they were last saved with, or 0 if they were saved before there was one.</param>
    /// <returns>The macros to add to them.</returns>
    public static List<Macro> Update(IReadOnlyCollection<Macro> macros, int version)
    {
        if (version >= VERSION)
            return [];

        Macro? targetSelf = macros.FirstOrDefault(macro => macro.Name == TARGET_SELF);
        Macro? attackClosest = macros.FirstOrDefault(macro => macro.Name == ATTACK_CLOSEST);

        // The two started out with each other's key.
        if (IsOn(targetSelf, SDL.SDL_Keycode.SDLK_SPACE) && IsOn(attackClosest, SDL.SDL_Keycode.SDLK_GRAVE))
        {
            targetSelf!.Key = SDL.SDL_Keycode.SDLK_GRAVE;
            attackClosest!.Key = SDL.SDL_Keycode.SDLK_SPACE;
        }

        bool isTaken = macros.Any(macro => macro.Name == TOGGLE_OPTIONS || IsOn(macro, SDL.SDL_Keycode.SDLK_ESCAPE));

        return isTaken ? [] : [CreateToggleOptions()];
    }

    private static bool IsOn(Macro? macro, SDL.SDL_Keycode key) =>
        macro != null && macro.Key == key && !macro.Alt && !macro.Ctrl && !macro.Shift;

    private static Macro CreateToggleOptions() =>
        Build(TOGGLE_OPTIONS, SDL.SDL_Keycode.SDLK_ESCAPE, new MacroObject(MacroType.ToggleGump, MacroSubType.Configuration));

    private static Macro Build(string name, SDL.SDL_Keycode key, params MacroObject[] actions)
    {
        var macro = new Macro(name, key, false, false, false);

        foreach (MacroObject action in actions)
            macro.PushToBack(action);

        return macro;
    }
}
