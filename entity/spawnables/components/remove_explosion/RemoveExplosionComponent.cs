public partial class RemoveExplosionComponent : Component
{
    public override ComponentType Type => ComponentTypeRegistry.RemoveExplosion;
    
    public float FuseTime { get; set; }
    public bool IsFiery { get; set; }

    public override void Prepare(SpawnableContext context)
    {
        context.Spawnable.Removed += Explode;
    }

    public void Explode()
    {
        var explosion = Explosion.Create();
        explosion.IsFiery = IsFiery;
        
        var explosionContext = new SpawnableContext(new SingleSpawnableProducer(explosion))
        {
            Position = GlobalPosition,
            Source = Spawnable.Node,
            OriginalSource = Spawnable.Context.OriginalSource,
        };

        explosionContext.AddStats(Spawnable.Context.GetStats(StatTypeRegistry.ExplosionDamage));
        explosionContext.AddStats(Spawnable.Context.GetStats(StatTypeRegistry.ExplosionRadius));

        if (FuseTime > 0)
        {
            explosionContext.AddStat(new(StatTypeRegistry.Lifetime) { Value = FuseTime });
        }

        explosionContext.ForceSpawn();
    }
    
}