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
        hitEvent.Entity.EffectController.AddEffect(
            EntityEffectTypeRegistry.Burning,
            BurningEntityEffect.BaseFireDuration
        );
    }
}