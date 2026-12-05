public abstract class SpawnableStatType
{

    public SpawnableStatType()
    {
        StatTypeRegistry.Stats.Add(this);
    }

    public abstract string Name { get; }
    
    public abstract Texture2D Icon { get; }
    
    public virtual string ValuePostfix => "";
    
}