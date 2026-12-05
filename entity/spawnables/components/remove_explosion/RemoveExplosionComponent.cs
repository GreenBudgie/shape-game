public partial class RemoveExplosionComponent : Component
{
    public override ComponentType Type => ComponentTypeRegistry.RemoveExplosion;
    
    public float FuseTime { get; set; }

    public override void Prepare(SpawnableContext context)
    {
        context.Spawnable.Removed += Explode;
    }

    public void Explode()
    {
        var explosion = Explosion.Create();
        var explosionContext = new SpawnableContext(new SingleSpawnableProducer(explosion))
        {
            Position = GlobalPosition,
            Source = Spawnable.Node,
            OriginalSource = Spawnable.Context.OriginalSource,
        };

        explosionContext.AddStats(Spawnable.Context.GetStats<ExplosionDamageStatType>());
        explosionContext.AddStats(Spawnable.Context.GetStats<ExplosionRadiusStatType>());

        if (FuseTime > 0)
        {
            explosionContext.AddStat(new LifetimeStatType { Value = FuseTime });
        }

        explosionContext.ForceSpawn();
    }
    
}