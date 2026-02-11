namespace LightHTML;

public class ImageNode : LightElementNode
{
    private readonly string _href;
    private IImageLoadingStrategy _strategy;

    public ImageNode(string href) 
        : base(new LightElementDefinition("img", "inline", "single", new List<string>()))
    {
        _href = href;
        if (href.StartsWith("http"))
        {
            _strategy = new NetworkImageLoadingStrategy();
        }
        else
        {
            _strategy = new FileSystemImageLoadingStrategy();
        }
    }

    public void SetStrategy(IImageLoadingStrategy strategy)
    {
        _strategy = strategy;
    }

    public string LoadImage()
    {
        return _strategy.Load(_href);
    }

    public new string OuterHtml => $"<img src=\"{_href}\" />";
}