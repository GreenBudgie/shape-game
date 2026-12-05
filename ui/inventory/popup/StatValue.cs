public partial class StatValue : Label
{
    
    private static readonly PackedScene Scene = GD.Load<PackedScene>("uid://dnqq1umhkun6x");

    public static StatValue Create(SpawnableStatType statType)
    {
        var node = Scene.Instantiate<StatValue>();
        node.Text = statType.Formatted();
        return node;
    }
    
}
