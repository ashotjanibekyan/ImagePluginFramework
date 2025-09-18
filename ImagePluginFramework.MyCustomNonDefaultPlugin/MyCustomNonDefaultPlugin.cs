using ImagePluginFramework.Core;
using ImagePluginFramework.Core.Parameters;

namespace ImagePluginFramework.MyCustomNonDefaultPlugin;

public class MyCustomNonDefaultPlugin : IImageEffectPlugin
{
    public static string Name => "MyCustomNonDefaultPlugin";
    public List<EffectParameter> Parameters { get; } = [];
    public async Task ApplyAsync(ImageData image)
    {
        await Task.Delay(new Random().Next(0, 500));
        Console.WriteLine($"[{image.Name}] -> [Modified with MyCustomNonDefaultPlugin");
    }
}