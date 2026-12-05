public abstract class ModuleRarity
{
    
    public ModuleRarity()
    {
        ModuleRarityRegistry.Rarities.Add(this);
    }
    
    public abstract Texture2D Icon { get; }
    
    public abstract string Name { get; }
    
    public abstract Color Color { get; }
    
    public abstract int Weight { get; }
    
}