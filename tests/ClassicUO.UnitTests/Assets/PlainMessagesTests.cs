using System.Collections.Generic;
using ClassicUO.Assets;
using Xunit;

namespace ClassicUO.UnitTests.Assets;

public class PlainMessagesTests
{
    [Fact]
    public void Apply_ChangesOnlyListedMessagesTheFilesHave()
    {
        var entries = new Dictionary<int, string> { [502359] = "Thou art too encumbered to move.", [501548] = "I thank thee." };

        PlainMessages.Apply(entries);

        Assert.Equal("You are too encumbered to move.", entries[502359]);
        Assert.Equal("I thank thee.", entries[501548]);
        Assert.Equal(2, entries.Count);
    }
}
