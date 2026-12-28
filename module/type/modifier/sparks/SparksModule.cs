using System.Collections.Generic;

public partial class SparksModule : ModifierModule
{

    public override ModuleType Type => ModuleTypeRegistry.Sparks;

    public override ISpawnableModifier CreateModifier()
    {
        return SparksModifier.Instance;
    }
    
    private class SparksModifier : ISpawnableModifier
    {
        
        public static readonly SparksModifier Instance = new();

        public List<SpawnableStat> GetStats() => [];

        public void Modify(SpawnableContext context)
        {
            if (context.IsModifierTypeApplied<SparksModifier>())
            {
                return;
            }
            
            context.DamageController.AfterEntityDamaged += AfterEntityDamaged;
        }

        private void AfterEntityDamaged(AfterEntityDamagedEvent @event)
        {
            var entity = @event.Entity;

            if (!entity.EffectController.HasActiveEffect(EntityEffectTypeRegistry.Burning))
            {
                return;
            }

            var sparksRadius = entity.Area.GetMaxRadius() * 2f;
            var entityPosition = entity.GlobalPosition;
            foreach (var otherEntity in EntityManager.Instance.GetAliveEntities())
            {
                if (otherEntity == entity)
                {
                    continue;
                }

                if (otherEntity.GlobalPosition.DistanceSquaredTo(entityPosition) > sparksRadius * sparksRadius)
                {
                    continue;
                }
                
                otherEntity.EffectController.AddEffect(
                    EntityEffectTypeRegistry.Burning,
                    BurningEntityEffect.BaseFireDuration
                );
            }
            
            SpawnParticles(entity);
        }

        private void SpawnParticles(Entity entity)
        {
            BurstParticleEffect.Create(entity.GlobalPosition)
                .WithAmount(8, 1)
                .Color(ColorScheme.Orange)
                .WithTexture(ParticleTextures.Line)
                .AreaShape(entity.Area)
                .WithLifetime(0.5f)
                .WithScale(1f, 0.2f)
                .WithVelocity(700, 100)
                .Spawn();
        }

    }

}