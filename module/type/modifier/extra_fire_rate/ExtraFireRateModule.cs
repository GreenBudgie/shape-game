using System.Collections.Generic;

public partial class ExtraFireRateModule : ModifierModule
{

    public override ModuleType Type => ModuleTypeRegistry.ExtraFireRate;

    public override ISpawnableModifier CreateModifier()
    {
        return ExtraFireRateModifier.Instance;
    }

    private class ExtraFireRateModifier : ISpawnableModifier
    {

        public static readonly ExtraFireRateModifier Instance = new();

        public List<SpawnableStatType> GetStats() => [
            new ReloadStatType { ValuePercent = -50f },
        ];

        public void Modify(SpawnableContext context)
        {
        }

    }

}
