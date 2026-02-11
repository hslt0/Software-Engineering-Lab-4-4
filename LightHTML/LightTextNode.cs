namespace LightHTML;

public class LightTextNode(string text) : ILightNode
{
    public string OuterHtml => text;
    public string InnerHtml => text;
}