public partial class FirepowerModule : ModifierModule
{

    public const float PercentIncrease = 5;
    
    public override ModuleType Type => ModuleTypeRegistry.Firepower;

    private FirepowerModuleData _data = new();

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

        var lastDamage = enemy. HealthController.LastDamage;
        if (lastDamage is not { Source: DamageSource.Fire })
        {
            return;
        }

        _data.AdditionalDamagePercent += PercentIncrease;
        ShowEffect($"+{PercentIncrease}%", ColorScheme.Red);
    }

    public override ISpawnableModifier CreateModifier()
    {
        return new FirepowerModifier(_data.AdditionalDamagePercent);
    }

}
