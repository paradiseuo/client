using System.Collections.Generic;
using System.Linq;
using ClassicUO.Common.Enums;
using ClassicUO.Game.Managers;
using FluentAssertions;
using SDL3;
using Xunit;

namespace ClassicUO.UnitTests.Game;

/// <summary>Covers the keys and actions of the macros every account starts with.</summary>
public class DefaultMacrosTests
{
    [Theory]
    [InlineData("Target Self", SDL.SDL_Keycode.SDLK_SPACE, MacroType.TargetSelf)]
    [InlineData("Attack Closest Target", SDL.SDL_Keycode.SDLK_GRAVE, MacroType.SelectNearest, MacroType.AttackLast)]
    [InlineData("Toggle Inventory", SDL.SDL_Keycode.SDLK_B, MacroType.ToggleGump)]
    [InlineData("Toggle Paperdoll", SDL.SDL_Keycode.SDLK_C, MacroType.ToggleGump)]
    public void Create_BindsEachMacroToItsKeyAndActions(string name, SDL.SDL_Keycode key, params MacroType[] actions)
    {
        Macro macro = DefaultMacros.Create().Single(m => m.Name == name);

        macro.Key.Should().Be(key);
        (macro.Alt || macro.Ctrl || macro.Shift).Should().BeFalse();
        ActionsOf(macro).Select(action => action.Code).Should().Equal(actions);
    }

    [Theory]
    [InlineData("Attack Closest Target", MacroSubType.Hostile)]
    [InlineData("Toggle Inventory", MacroSubType.Backpack)]
    [InlineData("Toggle Paperdoll", MacroSubType.Paperdoll)]
    public void Create_AimsTheFirstActionAtTheRightThing(string name, MacroSubType expected) =>
        ActionsOf(DefaultMacros.Create().Single(m => m.Name == name)).First().SubCode.Should().Be(expected);

    private static IEnumerable<MacroObject> ActionsOf(Macro macro)
    {
        for (var action = (MacroObject)macro.Items; action != null; action = (MacroObject)action.Next)
            yield return action;
    }
}
