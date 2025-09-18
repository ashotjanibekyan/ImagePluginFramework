using ImagePluginFramework;
using ImagePluginFramework.MyCustomNonDefaultPlugin;
using ImagePluginFramework.Plugins;

var pluginManager = new PluginManager();
if (File.Exists("./plugins.json"))
{
    pluginManager.LoadFromConfig("./plugins.json");
}
else
{
    pluginManager.RegisterPlugin(typeof(ResizePlugin), ResizePlugin.Name);
    pluginManager.RegisterPlugin(typeof(BlurPlugin), BlurPlugin.Name);
    pluginManager.RegisterPlugin(typeof(GrayscalePlugin), GrayscalePlugin.Name);
    pluginManager.RegisterPlugin(typeof(MyCustomNonDefaultPlugin), MyCustomNonDefaultPlugin.Name);
}

var images = new List<ImageTask>
{
    new ImageTask(new ImageData("Image#1", "some/path/image1.jpg")),
    new ImageTask(new ImageData("Image#2", "some/path/image2.png")),
    new ImageTask(new ImageData("Image#3", "some/path/image3.bmp"))
};

var resize1 = pluginManager.CreatePlugin(ResizePlugin.Name);
var blur1 = pluginManager.CreatePlugin(BlurPlugin.Name);
resize1.Parameters[0].Value = 100;
blur1.Parameters[0].Value = 2;
images[0].AddEffect(resize1);
images[0].AddEffect(blur1);

var resize2 = pluginManager.CreatePlugin(ResizePlugin.Name);
resize2.Parameters[0].Value = 100;
images[1].AddEffect(resize2);

var resize3 = pluginManager.CreatePlugin(ResizePlugin.Name);
var blur3 = pluginManager.CreatePlugin(BlurPlugin.Name);
var grayscale3 = pluginManager.CreatePlugin(GrayscalePlugin.Name);
resize3.Parameters[0].Value = 150;
blur3.Parameters[0].Value = 5;
images[2].AddEffect(resize3);
images[2].AddEffect(blur3);
images[2].AddEffect(grayscale3);
if (pluginManager.GetAvailablePlugins().Contains(MyCustomNonDefaultPlugin.Name))
{
    images[2].AddEffect(new MyCustomNonDefaultPlugin());
}

var applyTasks = images.Select(imgTask => imgTask.ApplyEffectsAsync());
await Task.WhenAll(applyTasks);