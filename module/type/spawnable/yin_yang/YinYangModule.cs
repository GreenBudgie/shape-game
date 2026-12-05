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

        public List<SpawnableStatType> GetStats() => [
            new DamageStatType { Value = 2 },
            new LifetimeStatType { Value = 10 },
            new ReloadStatType { Value = 0.5f },
            new SpeedStatType { Value = 800 },
        ];

        public ISpawnable CreateSpawnable()
        {
            return YinYang.Create();
        }

    }

}
