public class StatDynamicStringFunction : DynamicStringFunction
{
    public override string Name => "stat";
    public override bool HasParameter => true;
    public override bool HasText => false;
    
    public override string Evaluate(string? parameter, string? text)
    {
        throw new System.NotImplementedException();
    }
}