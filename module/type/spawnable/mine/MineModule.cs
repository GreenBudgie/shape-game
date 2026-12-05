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

        public List<SpawnableStat> GetStats() => [
            new(StatTypeRegistry.Speed) { Value = 5000 },
            new(StatTypeRegistry.Reload) { Value = 3 },
            new(StatTypeRegistry.ExplosionDamage) { Value = 10 },
            new(StatTypeRegistry.ExplosionRadius) { Value = 400 },
            new(StatTypeRegistry.Lifetime) { Value = 0.5f },
        ];

        public ISpawnable CreateSpawnable()
        {
            return MineProjectile.Create();
        }

    }

}
