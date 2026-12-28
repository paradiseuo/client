#nullable enable

using System.Collections.Generic;
using ClassicUO.Common.Enums;
using SDL3;

namespace ClassicUO.Game.Managers;

/// <summary>The macros an account starts with. Players can change or delete them like any other.</summary>
internal static class DefaultMacros
{
    /// <summary>Creates a fresh copy of each macro.</summary>
    public static List<Macro> Create() =>
    [
        Build("Target Self", SDL.SDL_Keycode.SDLK_GRAVE, new MacroObject(MacroType.TargetSelf, MacroSubType.MSC_NONE)),

        // Selecting also sets the last target. The Set Last Target action would ask for one with a cursor.
        Build(
            "Attack Closest Target",
            SDL.SDL_Keycode.SDLK_SPACE,
            new MacroObject(MacroType.SelectNearest, MacroSubType.Hostile),
            new MacroObject(MacroType.AttackLast, MacroSubType.MSC_NONE)
        ),
        Build("Toggle Inventory", SDL.SDL_Keycode.SDLK_B, new MacroObject(MacroType.ToggleGump, MacroSubType.Backpack)),
        Build("Toggle Paperdoll", SDL.SDL_Keycode.SDLK_C, new MacroObject(MacroType.ToggleGump, MacroSubType.Paperdoll))
    ];

    private static Macro Build(string name, SDL.SDL_Keycode key, params MacroObject[] actions)
    {
        var macro = new Macro(name, key, false, false, false);

        foreach (MacroObject action in actions)
            macro.PushToBack(action);

        return macro;
    }
}
