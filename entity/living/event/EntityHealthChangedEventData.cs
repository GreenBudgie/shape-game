public partial class EntityHealthChangedEventData(Entity entity, float delta, DamageSource? source) : RefCounted
{
    
    public Entity Entity => entity;

    public float Delta => delta;

    public DamageSource? Source => source;

    public bool IsDamage => Delta < 0;

    private bool IsHealing => Delta > 0;

}