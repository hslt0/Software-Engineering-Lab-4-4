namespace LightHTML;

public class FileSystemImageLoadingStrategy : IImageLoadingStrategy
{
    public string Load(string href)
    {
        // Simulate loading from file system
        return $"Loaded from file system: {href}";
    }
}