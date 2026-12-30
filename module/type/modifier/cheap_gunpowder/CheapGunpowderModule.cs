using System.Collections.Generic;
using System.Linq;

public partial class CheapGunpowderModule : ModifierModule
{

    public override ModuleType Type => ModuleTypeRegistry.CheapGunpowder;

    public override ISpawnableModifier CreateModifier()
    {
        return CheapGunpowderModifier.Instance;
    }

    private class CheapGunpowderModifier : ISpawnableModifier
    {

        public static readonly CheapGunpowderModifier Instance = new();

        public List<SpawnableStat> GetStats() => [
            new(StatTypeRegistry.ExplosionRadius) { ValueMult = 2 },
            new(StatTypeRegistry.ExplosionDamage) { ValueMult = 0.5f },
        ];

        public void Modify(SpawnableContext context)
        {
        }

    }

}
