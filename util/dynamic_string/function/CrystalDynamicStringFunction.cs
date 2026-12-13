public class CrystalDynamicStringFunction : DynamicStringFunction
{
    public override string Name => "crystal";
    public override bool HasParameter => false;
    public override bool HasText => false;
    
    public override string Evaluate(string? parameter, string? text)
    {
        return "[img valign=center width=1.2em]uid://3ir7ic650er4[/img]";
    }
}