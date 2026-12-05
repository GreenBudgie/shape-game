using System;
using System.Collections.Generic;
using System.Linq;

public static class StatTypeRegistry
{

    static StatTypeRegistry()
    {
        StatByName = Stats.ToDictionary(type => type.Name.ToLowerInvariant().ToSnakeCase(), type => type);
    }

    /// <summary>
    /// Gets stat type by name in snake_case
    /// </summary>
    public static SpawnableStatType GetByName(string stat)
    {
        var type = StatByName.GetValueOrDefault(stat);
        return type ?? throw new Exception($"Stat type with name {stat} does not exist");
    }

    public static readonly List<SpawnableStatType> Stats = [];
    private static readonly Dictionary<string, SpawnableStatType> StatByName;

    public static readonly BurningStatType Burning = new();
    public static readonly DamageStatType Damage = new();
    public static readonly ExplosionDamageStatType ExplosionDamage = new();
    public static readonly ExplosionRadiusStatType ExplosionRadius = new();
    public static readonly LifetimeStatType Lifetime = new();
    public static readonly PiercingStatType Piercing = new();
    public static readonly ReloadStatType Reload = new();
    public static readonly SpeedStatType Speed = new();

}