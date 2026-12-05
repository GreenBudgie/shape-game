using System.Collections.Generic;

public abstract partial class ModifierModule : Module
{

    public override List<SpawnableStatType> GetStats()
    {
        return CreateModifier().GetStats();
    }
    
    public abstract ISpawnableModifier CreateModifier();

}
