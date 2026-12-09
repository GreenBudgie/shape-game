using System.Collections.Generic;

public partial class LessSpeedModule : ModifierModule
{

    public override ModuleType Type => ModuleTypeRegistry.LessSpeed;

    public override ISpawnableModifier CreateModifier()
    {
        return LessSpeedModifier.Instance;
    }

    private class LessSpeedModifier : ISpawnableModifier
    {

        public static readonly LessSpeedModifier Instance = new();

        public List<SpawnableStat> GetStats() => [
            new(StatTypeRegistry.Speed) { ValuePercent = -50 },
            new(StatTypeRegistry.Reload) { ValuePercent = -20 },
        ];

        public void Modify(SpawnableContext context)
        {
        }

    }

}
