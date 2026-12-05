using System.Collections.Generic;

public partial class YinYangModule : SpawnableModule
{

    public override ModuleType Type => ModuleTypeRegistry.YinYang;

    public override ISpawnableProducer CreateProducer()
    {
        return YinYangModuleProducer.Instance;
    }

    private class YinYangModuleProducer : ISpawnableProducer
    {

        public static readonly YinYangModuleProducer Instance = new();

        public List<SpawnableStat> GetStats() => [
            new(StatTypeRegistry.Damage) { Value = 2 },
            new(StatTypeRegistry.Lifetime) { Value = 10 },
            new(StatTypeRegistry.Reload) { Value = 0.5f },
            new(StatTypeRegistry.Speed) { Value = 800 },
        ];

        public ISpawnable CreateSpawnable()
        {
            return YinYang.Create();
        }

    }

}
