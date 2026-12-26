public partial class HealthLabel : Label
{
    public override void _Ready()
    {
        ShapeGame.Instance.PostSetup += UpdateHealth;
        EntityManager.Instance.EntityHealthChanged += OnHealthChanged;
        EntityManager.Instance.EntityRemoved += OnEntityRemoved;
        PlayerManager.Instance.Respawned += UpdateHealth;
    }
    
    private void OnHealthChanged(EntityHealthChangedEventData eventData)
    {
        if (eventData.Entity is Player)
        {
            UpdateHealth();
        }
    }

    private void OnEntityRemoved(Entity entity)
    {
        if (entity is Player)
        {
            UpdateHealth();
        }
    }
    
    private void UpdateHealth()
    {
        var health = Player.FindPlayer()?.HealthController.Health;
        if (health.HasValue)
        {
            UpdateHealth(health.Value);   
        }
        else
        {
            UpdateHealth(0);
        }
    }
    
    private void UpdateHealth(float health)
    {
        Text = $"{RoundToInt(health)}";
    }
}
