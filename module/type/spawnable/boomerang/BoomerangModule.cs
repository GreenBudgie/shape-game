using System.Collections.Generic;

public partial class BoomerangModule : SpawnableModule
{

    public override ModuleType Type => ModuleTypeRegistry.Boomerang;

    public override ISpawnableProducer CreateProducer()
    {
        return BoomerangModuleProducer.Instance;
    }

    private class BoomerangModuleProducer : ISpawnableProducer
    {

        public static readonly BoomerangModuleProducer Instance = new();

        public List<SpawnableStatType> GetStats() => [
            new DamageStatType { Value = 6 },
            new SpeedStatType { Value = 3000 },
            new ReloadStatType { Value = 1f },
            new LifetimeStatType { Value = 3 },
            new PiercingStatType { Value = 4 },
        ];

        public ISpawnable CreateSpawnable()
        {
            return Boomerang.Create();
        }

    }

}
