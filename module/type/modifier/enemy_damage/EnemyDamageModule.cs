public partial class EnemyDamageModule : ModifierModule
{

    public override ModuleType Type => ModuleTypeRegistry.EnemyDamage;

    private EnemyDamageModuleData _data = new();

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

        _data.AdditionalDamagePercent++;
        ShowEffect("+1%", ColorScheme.LightGreen);
    }

    public override ISpawnableModifier CreateModifier()
    {
        return new EnemyDamageModifier(_data.AdditionalDamagePercent);
    }

}
