using System.Collections.Generic;

public partial class BubbleModule : SpawnableModule
{

    public override ModuleType Type => ModuleTypeRegistry.Bubble;

    public override ISpawnableProducer CreateProducer()
    {
        return BubbleModuleProducer.Instance;
    }

    private class BubbleModuleProducer : ISpawnableProducer
    {

        public static readonly BubbleModuleProducer Instance = new();

        public List<SpawnableStat> GetStats() => [
            new(StatTypeRegistry.Damage) { Value = 0.5f },
            new(StatTypeRegistry.Speed) { Value = 1000 },
            new(StatTypeRegistry.Reload) { Value = 0.08f },
            new(StatTypeRegistry.Lifetime) { Value = 0.8f, ValueDelta = 0.15f },
        ];

        public ISpawnable CreateSpawnable()
        {
            return BubbleProjectile.Create();
        }

    }

}
