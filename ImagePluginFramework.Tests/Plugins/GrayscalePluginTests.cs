using ImagePluginFramework.Plugins;

namespace ImagePluginFramework.Tests.Plugins;

[Collection("Sequential")]
public class GrayscalePluginTests
{
    [Fact]
    public void Constructor_Defaults()
    {
        var plugin = new GrayscalePlugin();
        Assert.Empty(plugin.Parameters);
    }

    [Fact]
    public async Task ApplyAsync_PrintsExpectedOutput()
    {
        var plugin = new GrayscalePlugin();
        var image = new ImageData("TestImage", "test/path.png");
        await using var sw = new StringWriter();
        Console.SetOut(sw);
        await plugin.ApplyAsync(image);
        var output = sw.ToString();
        Assert.Contains("[TestImage] -> [Convert to Grayscale]", output);
    }
}
