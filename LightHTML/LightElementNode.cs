using System.Text;

namespace LightHTML;

public class LightElementNode(LightElementDefinition definition)
    : ILightNode
{
    private readonly List<ILightNode> _children = [];

    public void AddChild(ILightNode node)
    {
        _children.Add(node);
    }

    public string InnerHtml
    {
        get
        {
            var sb = new StringBuilder();
            foreach (var child in _children)
            {
                sb.Append(child.OuterHtml);
            }
            return sb.ToString();
        }
    }

    public string OuterHtml
    {
        get
        {
            var sb = new StringBuilder();
            sb.Append($"<{definition.TagName}");

            if (definition.CssClasses.Count > 0)
            {
                sb.Append($" class=\"{string.Join(" ", definition.CssClasses)}\"");
            }

            if (definition.ClosingType == "single")
            {
                sb.Append(" />");
            }
            else
            {
                sb.Append('>');
                sb.Append(InnerHtml);
                sb.Append($"</{definition.TagName}>");
            }

            return sb.ToString();
        }
    }
}