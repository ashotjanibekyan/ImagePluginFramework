using ImagePluginFramework.Core;

namespace ImagePluginFramework.Tests;

public class ImageTaskTests
{
    private class MockEffect : IImageEffectPlugin
    {
        public static int CallCount = 0;
        public List<Core.Parameters.EffectParameter> Parameters { get; } = [];
        public async Task ApplyAsync(ImageData image)
        {
            CallCount++;
            await Task.CompletedTask;
        }
    }

    [Fact]
    public void Constructor_InitializesProperties()
    {
        var image = new ImageData("TestImage", "test/path.png");
        var task = new ImageTask(image);
        Assert.Equal(image, task.Image);
        Assert.Empty(task.Effects);
    }

    [Fact]
    public void AddEffect_AddsEffectToList()
    {
        var image = new ImageData("TestImage", "test/path.png");
        var task = new ImageTask(image);
        var effect = new MockEffect();
        task.AddEffect(effect);
        Assert.Contains(effect, task.Effects);
    }

    [Fact]
    public void RemoveEffect_RemovesEffectFromList()
    {
        var image = new ImageData("TestImage", "test/path.png");
        var task = new ImageTask(image);
        var effect = new MockEffect();
        task.AddEffect(effect);
        task.RemoveEffect(effect);
        Assert.DoesNotContain(effect, task.Effects);
    }

    [Fact]
    public async Task ApplyEffectsAsync_CallsApplyAsyncOnAllEffects()
    {
        MockEffect.CallCount = 0;
        var image = new ImageData("TestImage", "test/path.png");
        var task = new ImageTask(image);
        var effect1 = new MockEffect();
        var effect2 = new MockEffect();
        task.AddEffect(effect1);
        task.AddEffect(effect2);
        await task.ApplyEffectsAsync();
        Assert.Equal(2, MockEffect.CallCount);
    }
}
