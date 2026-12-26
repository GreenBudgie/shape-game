public partial class MeltingModule : PlayerModule
{

    public override ModuleType Type => ModuleTypeRegistry.Melting;

    protected override void OnActivate()
    {
        EntityManager.Instance.EntityHealthChanged += OnEntityHealthChanged;
    }

    protected override void OnDeactivate()
    {
        EntityManager.Instance.EntityHealthChanged -= OnEntityHealthChanged;
    }

    private void OnEntityHealthChanged(EntityHealthChangedEventData eventData)
    {
        if (eventData.Entity is not Enemy enemy)
        {
            return;
        }
        
        if (enemy.IsEnvironmental)
        {
            return;
        }

        if (eventData.Source is not DamageSource.Fire)
        {
            return;
        }

        if (!enemy.EffectController.HasActiveEffect(EntityEffectTypeRegistry.Burning))
        {
            return;
        }
        
        FallingCrystal.Spawn(enemy.Area.GetRandomGlobalPoint());
    }
    
}