public class PiercingStatType : SpawnableStatType
{
    
    private const string IconPath = "uid://c216uw8unddjj";

    private static readonly Texture2D StatIcon = GD.Load<Texture2D>(IconPath);
    
    public override string Name => "piercing";
    
    public override Color Color => ColorScheme.LightBlue;
    
    public override Texture2D Icon => StatIcon;

}