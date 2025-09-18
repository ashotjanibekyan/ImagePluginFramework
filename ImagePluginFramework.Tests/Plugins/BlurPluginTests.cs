using ImagePluginFramework.Plugins;

namespace ImagePluginFramework.Tests.Plugins;

[Collection("Sequential")]
public class BlurPluginTests
{
    [Fact]
    public void Constructor_Defaults()
    {
        var plugin = new BlurPlugin();
        Assert.Single(plugin.Parameters);
        Assert.Equal("Radius", plugin.Parameters[0].Name);
        Assert.Equal(2d, plugin.Parameters[0].Value);
    }

    [Fact]
    public void Parameter_Modification()
    {
        var plugin = new BlurPlugin();
        plugin.Parameters[0].Value = 5d;
        Assert.Equal(5d, plugin.Parameters[0].Value);
    }

    [Fact]
    public async Task ApplyAsync_PrintsExpectedOutput()
    {
        var plugin = new BlurPlugin();
        plugin.Parameters[0].Value = 7d;
        var image = new ImageData("TestImage", "test/path.png");
        await using var sw = new StringWriter();
        Console.SetOut(sw);
        await plugin.ApplyAsync(image);
        var output = sw.ToString();
        Assert.Contains("[TestImage] -> [Blur with radius 7]", output);
    }
}
