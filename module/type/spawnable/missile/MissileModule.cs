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

        public List<SpawnableStat> GetStats() => [
            new(StatTypeRegistry.Damage) { Value = 3 },
            new(StatTypeRegistry.ExplosionDamage) { Value = 5 },
            new(StatTypeRegistry.ExplosionRadius) { Value = 200 },
            new(StatTypeRegistry.Speed) { Value = 500 },
            new(StatTypeRegistry.Reload) { Value = 1f },
            new(StatTypeRegistry.Lifetime) { Value = 4 },
        ];

        public ISpawnable CreateSpawnable()
        {
            return MissileProjectile.Create();
        }

    }

}
