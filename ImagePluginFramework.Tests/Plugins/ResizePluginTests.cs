using ImagePluginFramework.Plugins;

namespace ImagePluginFramework.Tests.Plugins;

[Collection("Sequential")]
public class ResizePluginTests
{
    [Fact]
    public void Constructor_Defaults()
    {
        var plugin = new ResizePlugin();
        Assert.Single(plugin.Parameters);
        Assert.Equal("Size", plugin.Parameters[0].Name);
        Assert.Equal(100d, plugin.Parameters[0].Value);
    }

    [Fact]
    public void Parameter_Modification()
    {
        var plugin = new ResizePlugin();
        plugin.Parameters[0].Value = 250d;
        Assert.Equal(250d, plugin.Parameters[0].Value);
    }

    [Fact]
    public async Task ApplyAsync_PrintsExpectedOutput()
    {
        var plugin = new ResizePlugin();
        plugin.Parameters[0].Value = 300d;
        var image = new ImageData("TestImage", "test/path.png");
        await using var sw = new StringWriter();
        Console.SetOut(sw);
        await plugin.ApplyAsync(image);
        var output = sw.ToString();
        Assert.Contains("[TestImage] -> [Resize to 300px]", output);
    }
}
