using System.Collections.Generic;

public partial class ExplosionModule : SpawnableModule
{

    public override ModuleType Type => ModuleTypeRegistry.Explosion;

    public override ISpawnableProducer CreateProducer()
    {
        return ExplosionModuleProducer.Instance;
    }

    private class ExplosionModuleProducer : ISpawnableProducer
    {

        public static readonly ExplosionModuleProducer Instance = new();

        public List<SpawnableStatType> GetStats() => [
            new ReloadStatType { Value = 3 },
            new ExplosionDamageStatType { Value = 10 },
            new ExplosionRadiusStatType { Value = 400 },
        ];

        public ISpawnable CreateSpawnable()
        {
            return Explosion.Create();
        }

    }

}
