public partial class StatsContainer : GridContainer
{

    public void AddStat(SpawnableStatType statType)
    {
        var presentation = StatPresentation.Create(statType);
        AddChild(presentation);

        var value = StatValue.Create(statType);
        AddChild(value);
    }

}
