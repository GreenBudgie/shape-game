public class FireballModuleType : SpawnableModuleType
{

    public override Texture2D Texture => GD.Load<Texture2D>("uid://6mt4l4488t80");

    public override ModuleShape Shape => ModuleShapeRegistry.Double;

    public override string Name => "Fireball";

    public override DynamicString Description => "Heavy, burning ball of fire";

    public override int Price => 8;

    public override Module CreateModule()
    {
        return new FireballModule();
    }

}
