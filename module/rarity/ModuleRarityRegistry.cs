using System.Collections.Generic;

public static class ModuleRarityRegistry
{
    
    // Filled automatically in ModuleRarity constructor
    public static readonly List<ModuleRarity> Rarities = [];
    
    public static readonly CommonModuleRarity Common = new();
    public static readonly RareModuleRarity Rare = new();
    public static readonly BlackMarketModuleRarity BlackMarket = new();
    
}