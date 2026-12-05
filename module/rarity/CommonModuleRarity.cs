public class CommonModuleRarity : ModuleRarity
{
    public override Texture2D Icon => GD.Load<Texture2D>("uid://7t6ldnwhfoaq");

    public override string Name => "Common";

    public override Color Color => ColorScheme.LightBlue;

    public override int Weight => 3;
}