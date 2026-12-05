using System;

public class ColorDynamicStringFunction : DynamicStringFunction
{
    
    public override string Name => "color";
    public override bool HasParameter => true;
    public override bool HasText => true;
    
    public override string Evaluate(string? parameter, string? text)
    {
        if (!ColorScheme.Colors.ContainsKey(parameter!))
        {
            throw new Exception($"Color {parameter} does not exist");
        }
        
        var color = ColorScheme.Colors[parameter!];
        return $"[color=#{color.ToHtml()}]{text}[/color]";
    }
}