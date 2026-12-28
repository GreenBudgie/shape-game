using System.Collections.Generic;

public partial class HeatModule : ModifierModule
{

    public override ModuleType Type => ModuleTypeRegistry.Heat;

    public override ISpawnableModifier CreateModifier()
    {
        return HeatModifier.Instance;
    }
    
    private class HeatModifier : ISpawnableModifier
    {
        
        public static readonly HeatModifier Instance = new();

        public List<SpawnableStat> GetStats() => [];

        public void Modify(SpawnableContext context)
        {
            context.DamageController.AfterEntityDamaged += AfterEntityDamaged;
        }

        private void AfterEntityDamaged(AfterEntityDamagedEvent @event)
        {
            var entity = @event.Entity;

            var effect = entity.EffectController.GetActiveEffect(EntityEffectTypeRegistry.Burning);
            if (effect is not BurningEntityEffect burningEffect)
            {
                return;
            }

            burningEffect.FireDamage += 1;
            SpawnParticles(entity);
        }

        private void SpawnParticles(Entity entity)
        {
            BurstParticleEffect.Create(entity.GlobalPosition)
                .WithAmount(6, 1)
                .Color(ColorScheme.Red)
                .WithTexture(ParticleTextures.Triangle)
                .AreaShape(entity.Area)
                .WithLifetime(0.5f)
                .WithScale(1f, 0.2f)
                .Spawn();
        }

    }

}