public class StatDynamicStringFunction : DynamicStringFunction
{
    public override string Name => "stat";
    public override bool HasParameter => true;
    public override bool HasText => false;
    
    public override string Evaluate(string? parameter, string? text)
    {
        var type = StatTypeRegistry.GetByName(parameter!);
        var typeIconPath = type.Icon.ResourcePath;
        return $"[img valign=center width=0.9em]{typeIconPath}[/img] [color={type.Color.ToHtml()}]{type.Name}[/color]";
    }
}