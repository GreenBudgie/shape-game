using System.Collections.Generic;

public partial class IgnitionModule : ModifierModule
{

    public override ModuleType Type => ModuleTypeRegistry.Ignition;

    public override ISpawnableModifier CreateModifier()
    {
        return IgnitionModifier.Instance;
    }

    private class IgnitionModifier : ISpawnableModifier
    {

        public static readonly IgnitionModifier Instance = new();

        public List<SpawnableStat> GetStats() => [
            new(StatTypeRegistry.Reload) { ValuePercent = 25 },
        ];

        public void Modify(SpawnableContext context)
        {
            context.Spawnable.AddComponentIfPossible(ComponentTypeRegistry.Ignition);
        }

    }

}
