using System.Collections.Generic;
using System.Linq;

public partial class ExtremeHeatModule : ModifierModule
{

    public override ModuleType Type => ModuleTypeRegistry.ExtremeHeat;

    public override ISpawnableModifier CreateModifier()
    {
        return ExtremeHeatModifier.Instance;
    }
    
    private class ExtremeHeatModifier : ISpawnableModifier
    {
        
        public static readonly ExtremeHeatModifier Instance = new();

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

            var burningEntities = EntityManager.Instance.GetAliveEntities()
                .Count(ent => ent.EffectController.HasActiveEffect(EntityEffectTypeRegistry.Burning));

            if (burningEntities == 0)
            {
                return;
            }
            
            burningEffect.FireDamage += burningEntities;
            SpawnParticles(entity);
        }

        private void SpawnParticles(Entity entity)
        {
            BurstParticleEffect.Create(entity.GlobalPosition)
                .WithAmount(6, 1)
                .Color(ColorScheme.LightBlue)
                .WithTexture(ParticleTextures.Triangle)
                .AreaShape(entity.Area)
                .WithLifetime(0.5f)
                .WithScale(1.2f, 0.2f)
                .Spawn();
        }

    }

}