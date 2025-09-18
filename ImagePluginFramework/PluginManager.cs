using System.Text.Json;
using ImagePluginFramework.Core;

namespace ImagePluginFramework;

public class PluginManager
{
    private readonly Dictionary<string, Func<IImageEffectPlugin>> _pluginFactories = new();

    public void LoadFromConfig(string configPath)
    {
        var json = File.ReadAllText(configPath);
        var map = JsonSerializer.Deserialize<Dictionary<string, string>>(json);

        foreach (var kvp in map)
        {
            var type = Type.GetType(kvp.Value);
            if (type == null)
            {
                throw new Exception($"Type '{kvp.Value}' not found for plugin '{kvp.Key}'.");
            }
            RegisterPlugin(type, kvp.Key);
        }
    }
    
    public void RegisterPlugin(Type pluginType, string name)
    {
        if (!typeof(IImageEffectPlugin).IsAssignableFrom(pluginType))
        {
            throw new ArgumentException($"{pluginType} does not implement IImageEffectPlugin");
        }

        _pluginFactories.TryAdd(name, () => (IImageEffectPlugin)Activator.CreateInstance(pluginType)!);
    }

    public void UnregisterPlugin(string name)
    {
        _pluginFactories.Remove(name);
    }

    public IImageEffectPlugin CreatePlugin(string name)
    {
        if (_pluginFactories.TryGetValue(name, out var factory))
        {
            return factory();
        }

        throw new ArgumentException($"Plugin '{name}' not found.");
    }

    public IEnumerable<string> GetAvailablePlugins() => _pluginFactories.Keys;
}