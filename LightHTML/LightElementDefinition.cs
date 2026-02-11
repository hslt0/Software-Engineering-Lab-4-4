namespace LightHTML;

public record LightElementDefinition(
    string TagName,
    string DisplayType,
    string ClosingType,
    List<string> CssClasses);