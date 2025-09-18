using ImagePluginFramework.Core.Parameters;

namespace ImagePluginFramework.Core;

public interface IImageEffectPlugin
{
    List<EffectParameter> Parameters { get; }
    Task ApplyAsync(ImageData image);
}