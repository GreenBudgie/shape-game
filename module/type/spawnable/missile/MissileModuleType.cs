public partial class MissileModuleType : SpawnableModuleType
{
    public override Texture2D Texture => GD.Load<Texture2D>("uid://bqj0jnjof6b6p");

    public override ModuleShape Shape => ModuleShapeRegistry.Triple;

    public override string Name => "Missile";

    public override DynamicString Description => "An auto-targeting, explosive projectile";

    public override int Price => 20;

    public override ModuleRarity Rarity => ModuleRarityRegistry.Rare;

    public override Module CreateModule()
    {
        return new MissileModule();
    }
}