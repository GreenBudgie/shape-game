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

        public List<SpawnableStatType> GetStats() => [
            new DamageStatType { Value = 0.5f },
            new SpeedStatType { Value = 1000 },
            new ReloadStatType { Value = 0.08f },
            new LifetimeStatType { Value = 0.8f, ValueDelta = 0.15f },
        ];

        public ISpawnable CreateSpawnable()
        {
            return BubbleProjectile.Create();
        }

    }

}
