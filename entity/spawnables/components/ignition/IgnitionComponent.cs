public partial class IgnitionComponent : Component
{
    public override ComponentType Type => ComponentTypeRegistry.Ignition;

    public override void Prepare(SpawnableContext context)
    {
        context.DamageController.EntityHit += OnEntityHit;
    }

    public override void Apply(SpawnableContext context)
    {
        FireDisplay.Attach((IAreaAware)Spawnable);
    }

    private void OnEntityHit(EntityHitEvent hitEvent)
    {
        var burningSeconds = Spawnable.Context.GetStat(StatTypeRegistry.Burning);
        if (burningSeconds > 0)
        {
            hitEvent.Entity.EffectController.AddEffect(EntityEffectTypeRegistry.Burning, burningSeconds);
        }
    }
    
}
