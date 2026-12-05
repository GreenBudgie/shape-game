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

        public List<SpawnableStat> GetStats() => [
            new(StatTypeRegistry.Damage) { Value = 6 },
            new(StatTypeRegistry.Speed) { Value = 3000 },
            new(StatTypeRegistry.Reload) { Value = 1f },
            new(StatTypeRegistry.Lifetime) { Value = 3 },
            new(StatTypeRegistry.Piercing) { Value = 4 },
        ];

        public ISpawnable CreateSpawnable()
        {
            return Boomerang.Create();
        }

    }

}
