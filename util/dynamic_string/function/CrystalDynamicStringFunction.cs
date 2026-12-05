public class CrystalDynamicStringFunction : DynamicStringFunction
{
    public override string Name => "crystal";
    public override bool HasParameter => false;
    public override bool HasText => false;
    
    public override string Evaluate(string? parameter, string? text)
    {
        throw new System.NotImplementedException();
    }
}