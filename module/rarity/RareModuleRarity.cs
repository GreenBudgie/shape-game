public class RareModuleRarity : ModuleRarity
{
    public override Texture2D Icon => GD.Load<Texture2D>("uid://dgqbelp75ijxd");

    public override string Name => "Rare";
    
    public override Color Color => ColorScheme.LightGreen;

    public override int Weight => 2;
}