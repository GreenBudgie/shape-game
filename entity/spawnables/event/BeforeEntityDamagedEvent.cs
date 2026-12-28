public class BeforeEntityDamagedEvent(Entity entity, float initialDamage)
{

    public Entity Entity { get; } = entity;

    public float Damage { get; set; } = initialDamage;

}