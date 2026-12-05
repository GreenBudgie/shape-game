using System.Collections.Generic;

public static class StatTypeRegistry
{

    public static readonly List<SpawnableStatType> Stats = [];

    public static readonly BurningStatType Burning = new();
    public static readonly DamageStatType Damage = new();
    public static readonly ExplosionDamageStatType ExplosionDamage = new();
    public static readonly ExplosionRadiusStatType ExplosionRadius = new();
    public static readonly LifetimeStatType Lifetime = new();
    public static readonly PiercingStatType Piercing = new();
    public static readonly ReloadStatType Reload = new();
    public static readonly SpeedStatType Speed = new();

}