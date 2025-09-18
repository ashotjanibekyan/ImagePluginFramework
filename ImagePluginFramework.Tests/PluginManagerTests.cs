using ImagePluginFramework.Core;

namespace ImagePluginFramework.Tests;

public class PluginManagerTests
{
    private class MockPlugin : IImageEffectPlugin
    {
        public string Name => "Mock";
        public List<Core.Parameters.EffectParameter> Parameters { get; } = [];
        public async Task ApplyAsync(ImageData image) => await Task.CompletedTask;
    }

    [Fact]
    public void RegisterPlugin_And_CreatePlugin_Works()
    {
        var manager = new PluginManager();
        manager.RegisterPlugin(typeof(MockPlugin), "Mock");
        var plugin = manager.CreatePlugin("Mock");
        Assert.IsType<MockPlugin>(plugin);
    }

    [Fact]
    public void RegisterPlugin_InvalidType_Throws()
    {
        var manager = new PluginManager();
        Assert.Throws<ArgumentException>(() => manager.RegisterPlugin(typeof(string), "Invalid"));
    }

    [Fact]
    public void UnregisterPlugin_RemovesPlugin()
    {
        var manager = new PluginManager();
        manager.RegisterPlugin(typeof(MockPlugin), "Mock");
        manager.UnregisterPlugin("Mock");
        Assert.Throws<ArgumentException>(() => manager.CreatePlugin("Mock"));
    }

    [Fact]
    public void CreatePlugin_NotRegistered_Throws()
    {
        var manager = new PluginManager();
        Assert.Throws<ArgumentException>(() => manager.CreatePlugin("NonExistent"));
    }

    [Fact]
    public void LoadFromConfig_ValidConfig_RegistersPlugins()
    {
        var manager = new PluginManager();
        var configPath = Path.GetTempFileName();
        var typeName = typeof(MockPlugin).AssemblyQualifiedName;
        var json = $"{{\"Mock\":\"{typeName}\"}}";
        File.WriteAllText(configPath, json);
        manager.LoadFromConfig(configPath);
        var plugin = manager.CreatePlugin("Mock");
        Assert.IsType<MockPlugin>(plugin);
        File.Delete(configPath);
    }

    [Fact]
    public void LoadFromConfig_InvalidType_Throws()
    {
        var manager = new PluginManager();
        var configPath = Path.GetTempFileName();
        var json = "{\"Invalid\":\"Non.Existent.Type\"}";
        File.WriteAllText(configPath, json);
        Assert.Throws<Exception>(() => manager.LoadFromConfig(configPath));
        File.Delete(configPath);
    }
}