using System.IO;
using ClassicUO.Configuration;
using Xunit;

namespace ClassicUO.UnitTests.Configuration;

public class LangIniSerializerTests
{
    [Fact]
    public void RefreshEnglish_ReplacesOldWording()
    {
        string path = Path.GetTempFileName();

        try
        {
            File.WriteAllText(path, "assistantwindow_title=Old Title\n");

            LangIniSerializer.RefreshEnglish(path);

            Assert.Equal("Assistant", LangIniSerializer.Parse(File.ReadAllText(path))["assistantwindow_title"]);
        }
        finally
        {
            File.Delete(path);
        }
    }
}
