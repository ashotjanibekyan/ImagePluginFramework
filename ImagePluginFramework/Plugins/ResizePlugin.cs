using ImagePluginFramework.Core;
using ImagePluginFramework.Core.Parameters;

namespace ImagePluginFramework.Plugins;

public class ResizePlugin : IImageEffectPlugin
{
    public static string Name => "Resize";
    public List<EffectParameter> Parameters { get; } = [new NumericParameter("Size", 100)];
    public async Task ApplyAsync(ImageData image)
    {
        await Task.Delay(new Random().Next(0, 500));
        Console.WriteLine($"[{image.Name}] -> [Resize to {Parameters[0].Value}px]");
    }
}
