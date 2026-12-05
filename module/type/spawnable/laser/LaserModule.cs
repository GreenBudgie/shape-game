using System.Collections.Generic;

public partial class LaserModule : SpawnableModule
{

    public override ModuleType Type => ModuleTypeRegistry.Laser;

    public override ISpawnableProducer CreateProducer()
    {
        return LaserModuleProducer.Instance;
    }

    private class LaserModuleProducer : ISpawnableProducer
    {

        public static readonly LaserModuleProducer Instance = new();

        public List<SpawnableStatType> GetStats() => [
            new ReloadStatType { Value = 1f },
            new LifetimeStatType { Value = 1.4f },
            new DamageStatType { Value = 5f },
        ];

        public ISpawnable CreateSpawnable()
        {
            return new Laser();
        }

    }

}
