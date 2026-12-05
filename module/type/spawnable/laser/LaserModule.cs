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

        public List<SpawnableStat> GetStats() => [
            new(StatTypeRegistry.Reload) { Value = 1f },
            new(StatTypeRegistry.Lifetime) { Value = 1.4f },
            new(StatTypeRegistry.Damage) { Value = 5f },
        ];

        public ISpawnable CreateSpawnable()
        {
            return new Laser();
        }

    }

}
