using ImagePluginFramework.Core;

namespace ImagePluginFramework;

public class ImageTask(ImageData image)
{
    public ImageData Image { get; } = image;
    public List<IImageEffectPlugin> Effects { get; } = [];

    public void AddEffect(IImageEffectPlugin effect)
    {
        Effects.Add(effect);
    }

    public void RemoveEffect(IImageEffectPlugin effect)
    {
        Effects.Remove(effect);
    }

    public async Task ApplyEffectsAsync()
    {
        foreach (var effect in Effects)
        {
            await effect.ApplyAsync(Image);
        }
    }
}