public partial class FuelChargeModule : PlayerModule
{
    private const float ExplosionDamage = 10;
    private const float ExplosionRadius = 400;

    public override ModuleType Type => ModuleTypeRegistry.FuelCharge;

    protected override void OnActivate()
    {
        EntityManager.Instance.EntityRemoved += OnEntityRemoved;
    }

    protected override void OnDeactivate()
    {
        EntityManager.Instance.EntityRemoved -= OnEntityRemoved;
    }

    private void OnEntityRemoved(Entity entity)
    {
        if (entity is not Enemy enemy)
        {
            return;
        }
        
        if (enemy.IsEnvironmental)
        {
            return;
        }

        if (!enemy.EffectController.HasActiveEffect(EntityEffectTypeRegistry.Burning))
        {
            return;
        }
        
        var explosion = Explosion.Create();
        
        var explosionContext = new SpawnableContext(new SingleSpawnableProducer(explosion))
        {
            Position = entity.GlobalPosition,
            Source = entity,
            OriginalSource = entity,
        };

        explosionContext.AddStat(new SpawnableStat(StatTypeRegistry.ExplosionDamage) { Value = ExplosionDamage });
        explosionContext.AddStat(new SpawnableStat(StatTypeRegistry.ExplosionRadius) { Value = ExplosionRadius });

        explosionContext.ForceSpawn();
    }
    
}
