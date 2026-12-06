public class ReloadStatType : SpawnableStatType
{
    private const string IconPath = "uid://oxosftrf543w";

    private static readonly Texture2D StatIcon = GD.Load<Texture2D>(IconPath);

    public override string Name => "reload";

    public override Texture2D Icon => StatIcon;
    
    public override Color Color => ColorScheme.Yellow;

    public override string ValuePostfix => "sec";
}