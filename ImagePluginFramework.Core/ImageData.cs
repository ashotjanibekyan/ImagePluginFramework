namespace ImagePluginFramework;

public class ImageData
{
    public string Name { get; set; }
    public string Path { get; set; }
    
    public ImageData(string name, string path)
    {
        Name = name;
        Path = path;
    }
}