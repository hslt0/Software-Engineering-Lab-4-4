namespace LightHTML;

public class NetworkImageLoadingStrategy : IImageLoadingStrategy
{
    public string Load(string href)
    {
        // Simulate loading from network
        return $"Loaded from network: {href}";
    }
}