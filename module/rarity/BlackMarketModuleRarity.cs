public class BlackMarketModuleRarity : ModuleRarity
{
    public override Texture2D Icon => GD.Load<Texture2D>("uid://bgdib1d4falxa");

    public override string Name => "Black Market";
    
    public override Color Color => ColorScheme.Purple;

    public override int Weight => 1;
}