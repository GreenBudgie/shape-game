using System.Collections.Generic;

public partial class MissileModule : SpawnableModule
{

    public override ModuleType Type => ModuleTypeRegistry.Missile;

    public override ISpawnableProducer CreateProducer()
    {
        return MissileModuleProducer.Instance;
    }

    private class MissileModuleProducer : ISpawnableProducer
    {

        public static readonly MissileModuleProducer Instance = new();

        public List<SpawnableStatType> GetStats() => [
            new DamageStatType { Value = 3 },
            new ExplosionDamageStatType { Value = 5 },
            new ExplosionRadiusStatType { Value = 200 },
            new SpeedStatType { Value = 500 },
            new ReloadStatType { Value = 1f },
            new LifetimeStatType { Value = 4 },
        ];

        public ISpawnable CreateSpawnable()
        {
            return MissileProjectile.Create();
        }

    }

}
