using System.Collections.Generic;

public abstract partial class DelegatorModule : Module
{
    public override List<SpawnableStatType> GetStats() => [];

    public abstract ISpawnableContextLifecycleDelegator CreateDelegator();

}