using System.Collections.Generic;

public partial class FieryExplosionModule : ModifierModule
{

    public override ModuleType Type => ModuleTypeRegistry.FieryExplosion;

    private EnemyDamageModuleData _data = new();

    public override ISpawnableModifier CreateModifier()
    {
        return FieryExplosionModifier.Instance;
    }
    
    private class FieryExplosionModifier : ISpawnableModifier
    {

        public static readonly FieryExplosionModifier Instance = new();

        public List<SpawnableStat> GetStats() => [];

        public void Modify(SpawnableContext context)
        {
            var spawnable = context.Spawnable;
            if (spawnable is Explosion explosion)
            {
                explosion.IsFiery = true;
            }

            var component = spawnable.GetSingleComponentOrNull<RemoveExplosionComponent>();
            component?.IsFiery = true;
        }

    }

}
