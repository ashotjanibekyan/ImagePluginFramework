using ImagePluginFramework.Core;
using ImagePluginFramework.Core.Parameters;

namespace ImagePluginFramework.Plugins;

public class GrayscalePlugin : IImageEffectPlugin
{
    public static string Name => "Grayscale";
    public List<EffectParameter> Parameters { get; } = [];

    public async Task ApplyAsync(ImageData image)
    {
        await Task.Delay(new Random().Next(0, 500));
        Console.WriteLine($"[{image.Name}] -> [Convert to Grayscale]");
    }
}