using ClassicUO.Game.UI.Controls;
using FluentAssertions;
using Xunit;

namespace ClassicUO.UnitTests.Game.UI;

public class StoryTextBoxTests
{
    [Theory]
    [InlineData("one\ntwo", 1, "one\ntwo")]
    [InlineData("one\ntwo\nthree", 1, "one\ntwothree")]
    [InlineData("\n\n\n", 0, "")]
    [InlineData("", 5, "")]
    public void LimitBreaks_KeepsOnlyTheFirstBreaks(string text, int allowed, string expected) =>
        StoryTextBox.LimitBreaks(text, allowed).Should().Be(expected);
}
