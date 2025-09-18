using ImagePluginFramework.Core;
using ImagePluginFramework.Core.Parameters;

namespace ImagePluginFramework.Plugins;

public class BlurPlugin : IImageEffectPlugin
{
    public static string Name => "Blur";
    public List<EffectParameter> Parameters { get; } = [new NumericParameter("Radius", 2)];

    public async Task ApplyAsync(ImageData image)
    {
        await Task.Delay(new Random().Next(0, 500));
        Console.WriteLine($"[{image.Name}] -> [Blur with radius {Parameters[0].Value}]");
    }
}