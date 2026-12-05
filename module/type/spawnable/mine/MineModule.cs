using System.Collections.Generic;

public partial class MineModule : SpawnableModule
{

    public override ModuleType Type => ModuleTypeRegistry.Mine;

    public override ISpawnableProducer CreateProducer()
    {
        return MineModuleProducer.Instance;
    }

    private class MineModuleProducer : ISpawnableProducer
    {

        public static readonly MineModuleProducer Instance = new();

        public List<SpawnableStatType> GetStats() => [
            new SpeedStatType { Value = 5000 },
            new ReloadStatType { Value = 3 },
            new ExplosionDamageStatType { Value = 10 },
            new ExplosionRadiusStatType { Value = 400 },
            new LifetimeStatType { Value = 0.5f },
        ];

        public ISpawnable CreateSpawnable()
        {
            return MineProjectile.Create();
        }

    }

}
