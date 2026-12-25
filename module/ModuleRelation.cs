public enum ModuleRelation
{
    
    Blaster,
    Player,
    Any
    
}

public static class ModuleRelationExtensions
{

    public static bool RelatesToPlayer(this ModuleRelation relation)
    {
        return relation is ModuleRelation.Any or ModuleRelation.Player;
    }
    
    public static bool RelatesToBlaster(this ModuleRelation relation)
    {
        return relation is ModuleRelation.Any or ModuleRelation.Blaster;
    }
    
}