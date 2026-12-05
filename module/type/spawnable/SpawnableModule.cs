using System.Collections.Generic;

public abstract partial class SpawnableModule : Module
{
    public override List<SpawnableStatType> GetStats()
    {
        return CreateProducer().GetStats();
    }

    public abstract ISpawnableProducer CreateProducer();
    
}