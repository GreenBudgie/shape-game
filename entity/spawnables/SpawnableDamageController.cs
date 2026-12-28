using System;

public class SpawnableDamageController(SpawnableContext context)
{
    
    /// <summary>
    /// Called when entity is hit by a projectile, before any other events, before damage is dealt.
    /// On-hit effects should usually be applied here.
    /// </summary>
    public event Action<EntityHitEvent>? EntityHit;

    /// <summary>
    /// Called after on-hit effects and before damage is dealt, allowing for damage modification.
    /// </summary>
    public event Action<BeforeEntityDamagedEvent>? BeforeEntityDamaged;
    
    /// <summary>
    /// Called after entity was damaged by this spawnable. At this point, no additional modifications to the entity
    /// should be made. Read-only operations are allowed, as well as any operations that affect other game mechanics.
    ///
    /// It may be called after entity was actually removed because of dealt damage, so check for IsRemoving.
    /// </summary>
    public event Action<AfterEntityDamagedEvent>? AfterEntityDamaged;
    
    public void DamageEntity(Entity entity, DamageSource source = DamageSource.Projectile)
    {
        var damage = context.GetStat(StatTypeRegistry.Damage);
            
        DamageEntity(entity, damage, source);
    }

    public void DamageEntity(Entity entity, float damage, DamageSource source = DamageSource.Projectile)
    {
        var entityHitEvent = new EntityHitEvent(entity);
        EntityHit?.Invoke(entityHitEvent);
            
        var beforeEntityDamagedEvent = new BeforeEntityDamagedEvent(entity, damage);
        BeforeEntityDamaged?.Invoke(beforeEntityDamagedEvent);

        var actualDamage = beforeEntityDamagedEvent.Damage;
            
        entity.HealthController.Damage(source, actualDamage);
            
        var afterEntityDamagedEvent = new AfterEntityDamagedEvent(entity, actualDamage);
        AfterEntityDamaged?.Invoke(afterEntityDamagedEvent);
    }

}
