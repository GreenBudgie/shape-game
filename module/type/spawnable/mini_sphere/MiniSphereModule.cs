using System.Collections.Generic;

public partial class MiniSphereModule : SpawnableModule
{

    public override ModuleType Type => ModuleTypeRegistry.MiniSphere;

    public override ISpawnableProducer CreateProducer()
    {
        return MiniSphereModuleProducer.Instance;
    }

    private class MiniSphereModuleProducer : ISpawnableProducer
    {

        public static readonly MiniSphereModuleProducer Instance = new();

        public List<SpawnableStatType> GetStats() => [
            new DamageStatType { Value = 2 },
            new SpeedStatType { Value = 2000 },
            new ReloadStatType { Value = 0.2f },
            new LifetimeStatType { Value = 1, ValueDelta = 0.1f },
        ];

        public ISpawnable CreateSpawnable()
        {
            return MiniSphereProjectile.Create();
        }

    }

}
