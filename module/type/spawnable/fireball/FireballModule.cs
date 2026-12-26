using System.Collections.Generic;

public partial class FireballModule : SpawnableModule
{

    public override ModuleType Type => ModuleTypeRegistry.Fireball;

    public override ISpawnableProducer CreateProducer()
    {
        return FireballModuleProducer.Instance;
    }

    private class FireballModuleProducer : ISpawnableProducer
    {

        public static readonly FireballModuleProducer Instance = new();

        public List<SpawnableStat> GetStats() => [
            new(StatTypeRegistry.Damage) { Value = 5f },
            new(StatTypeRegistry.Speed) { Value = 3000 },
            new(StatTypeRegistry.Reload) { Value = 1f },
            new(StatTypeRegistry.Lifetime) { Value = 4f },
            new(StatTypeRegistry.Burning) { Value = 5f },
        ];

        public ISpawnable CreateSpawnable()
        {
            return FireballProjectile.Create();
        }

    }

}
