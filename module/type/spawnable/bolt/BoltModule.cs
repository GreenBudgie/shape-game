using System.Collections.Generic;

public partial class BoltModule : SpawnableModule
{

    public override ModuleType Type => ModuleTypeRegistry.Bolt;

    public override ISpawnableProducer CreateProducer()
    {
        return BoltModuleProducer.Instance;
    }

    private class BoltModuleProducer : ISpawnableProducer
    {

        public static readonly BoltModuleProducer Instance = new();

        public List<SpawnableStatType> GetStats() => [
            new DamageStatType { Value = 5 },
            new SpeedStatType { Value = 3000 },
            new ReloadStatType { Value = 0.6f },
            new LifetimeStatType { Value = 4 },
        ];

        public ISpawnable CreateSpawnable()
        {
            return BoltProjectile.Create();
        }

    }

}
