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
    [InlineData("Target Self", SDL.SDL_Keycode.SDLK_GRAVE, MacroType.TargetSelf)]
    [InlineData("Attack Closest Target", SDL.SDL_Keycode.SDLK_SPACE, MacroType.SelectNearest, MacroType.AttackLast)]
    [InlineData("Toggle Inventory", SDL.SDL_Keycode.SDLK_B, MacroType.ToggleGump)]
    [InlineData("Toggle Paperdoll", SDL.SDL_Keycode.SDLK_C, MacroType.ToggleGump)]
    [InlineData("Toggle Options", SDL.SDL_Keycode.SDLK_ESCAPE, MacroType.ToggleGump)]
    public void Create_BindsEachMacroToItsKeyAndActions(string name, SDL.SDL_Keycode key, params MacroType[] actions)
    {
        Macro macro = DefaultMacros.Create(Qwerty).Single(m => m.Name == name);

        macro.Key.Should().Be(key);
        (macro.Alt || macro.Ctrl || macro.Shift).Should().BeFalse();
        ActionsOf(macro).Select(action => action.Code).Should().Equal(actions);
    }

    [Theory]
    [InlineData("Attack Closest Target", MacroSubType.Hostile)]
    [InlineData("Toggle Inventory", MacroSubType.Backpack)]
    [InlineData("Toggle Paperdoll", MacroSubType.Paperdoll)]
    [InlineData("Toggle Options", MacroSubType.Configuration)]
    public void Create_AimsTheFirstActionAtTheRightThing(string name, MacroSubType expected) =>
        ActionsOf(DefaultMacros.Create(Qwerty).Single(m => m.Name == name)).First().SubCode.Should().Be(expected);

    [Fact]
    public void Update_SwapsTheKeysTheFirstAccountsStartedWith()
    {
        Macro targetSelf = On("Target Self", SDL.SDL_Keycode.SDLK_SPACE);
        Macro attack = On("Attack Closest Target", SDL.SDL_Keycode.SDLK_GRAVE);

        List<Macro> added = DefaultMacros.Update([targetSelf, attack], 0);

        targetSelf.Key.Should().Be(SDL.SDL_Keycode.SDLK_GRAVE);
        attack.Key.Should().Be(SDL.SDL_Keycode.SDLK_SPACE);
        added.Select(macro => macro.Name).Should().Equal("Toggle Options");
    }

    [Fact]
    public void Update_LeavesKeysThePlayerChose()
    {
        Macro targetSelf = On("Target Self", SDL.SDL_Keycode.SDLK_SPACE);
        Macro attack = On("Attack Closest Target", SDL.SDL_Keycode.SDLK_F);

        DefaultMacros.Update([targetSelf, attack, On("Mine", SDL.SDL_Keycode.SDLK_ESCAPE)], 0).Should().BeEmpty();

        targetSelf.Key.Should().Be(SDL.SDL_Keycode.SDLK_SPACE);
        attack.Key.Should().Be(SDL.SDL_Keycode.SDLK_F);
    }

    [Fact]
    public void Update_DoesNothingToMacrosThatAreUpToDate()
    {
        Macro targetSelf = On("Target Self", SDL.SDL_Keycode.SDLK_SPACE);
        Macro attack = On("Attack Closest Target", SDL.SDL_Keycode.SDLK_GRAVE);

        DefaultMacros.Update([targetSelf, attack], DefaultMacros.VERSION).Should().BeEmpty();

        targetSelf.Key.Should().Be(SDL.SDL_Keycode.SDLK_SPACE);
    }

    private static Macro On(string name, SDL.SDL_Keycode key) => new(name, key, false, false, false);

    private static IEnumerable<MacroObject> ActionsOf(Macro macro)
    {
        for (var action = (MacroObject)macro.Items; action != null; action = (MacroObject)action.Next)
            yield return action;
    }

    [Fact]
    public void Create_PutsTargetSelfUnderEscapeOnAnyLayout() =>
        DefaultMacros.Create(_ => SDL.SDL_Keycode.SDLK_CARET).Single(m => m.Name == "Target Self").Key.Should().Be(SDL.SDL_Keycode.SDLK_CARET);

    private static SDL.SDL_Keycode Qwerty(SDL.SDL_Scancode place) =>
        place == SDL.SDL_Scancode.SDL_SCANCODE_GRAVE ? SDL.SDL_Keycode.SDLK_GRAVE : SDL.SDL_Keycode.SDLK_UNKNOWN;
}
