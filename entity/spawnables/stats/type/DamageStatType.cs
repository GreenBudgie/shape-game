public class DamageStatType : SpawnableStatType
{
    
    private const string IconPath = "uid://5nlmhh1tle03";

    private static readonly Texture2D StatIcon = GD.Load<Texture2D>(IconPath);

    public override string Name => "damage";
    
    public override Color Color => ColorScheme.Red;

    public override Texture2D Icon => StatIcon;

}