using System.Collections.Generic;

public partial class TargetingModule : ModifierModule
{

    public override ModuleType Type => ModuleTypeRegistry.Targeting;

    public override ISpawnableModifier CreateModifier()
    {
        return TargetingModifier.Instance;
    }

    private class TargetingModifier : ISpawnableModifier
    {

        public static readonly TargetingModifier Instance = new();
        
        public List<SpawnableStat> GetStats() => [
            new(StatTypeRegistry.Reload) { ValueMult = 2 },
        ];

        
        public void Modify(SpawnableContext context)
        {
            context.Spawnable.AddComponentIfPossible(ComponentTypeRegistry.Targeting);
        }
        
    }

}
