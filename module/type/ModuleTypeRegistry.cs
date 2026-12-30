using System.Collections.Generic;

public static class ModuleTypeRegistry
{
    
    static ModuleTypeRegistry()
    {
        //Initialize and validate DynamicString in module descriptions
        foreach (var type in Types)
        {
            _ = type.Description;
        }
    }
    
    // Filled automatically in Module constructor
    public static readonly List<ModuleType> Types = [];

    public static readonly ExtraDamageModuleType ExtraDamage = new();
    public static readonly ExtraFireRateModuleType ExtraFireRate = new();
    public static readonly PiercingModuleType Piercing = new();
    public static readonly MassiveShotModuleType MassiveShot = new();
    public static readonly BoltModuleType Bolt = new();
    public static readonly MineModuleType Mine = new();
    public static readonly MiniSphereModuleType MiniSphere = new();
    public static readonly BubbleModuleType Bubble = new();
    public static readonly BarrierModuleType Barrier = new();
    public static readonly YinYangModuleType YinYang = new();
    public static readonly TriggerModuleType Trigger = new();
    public static readonly EnemyDamageModuleType EnemyDamage = new();
    public static readonly IgnitionModuleType Ignition = new();
    public static readonly MissileModuleType Missile = new();
    public static readonly TargetingModuleType Targeting = new();
    public static readonly ExplosionModuleType Explosion = new();
    public static readonly TetherModuleType Tether = new();
    public static readonly ExtraSpeedModuleType ExtraSpeed = new();
    public static readonly LessSpeedModuleType LessSpeed = new();
    public static readonly LaserModuleType Laser = new();
    public static readonly BoomerangModuleType Boomerang = new();
    public static readonly SingleLinkModuleType Link = new();
    public static readonly DoubleLinkModuleType DoubleLink = new();
    public static readonly TripleLinkModuleType TripleLink = new();
    public static readonly FieryExplosionModuleType FieryExplosion = new();
    public static readonly FuelChargeModuleType FuelCharge = new();
    public static readonly FireballModuleType Fireball = new();
    public static readonly MeltingModuleType Melting = new();
    public static readonly SparksModuleType Sparks = new();
    public static readonly HeatModuleType Heat = new();
    public static readonly ExtremeHeatModuleType ExtremeHeat = new();
    public static readonly FirepowerModuleType Firepower = new();
    public static readonly CheapGunpowderModuleType CheapGunpowder = new();
    
}
