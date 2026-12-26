public class MeltingModuleType : PlayerModuleType
{

    public override Texture2D Texture => GD.Load<Texture2D>("uid://i5be516017pk");

    public override ModuleShape Shape => ModuleShapeRegistry.Single;

    public override string Name => "Melting";

    public override DynamicString Description => "Every fire tick causes an enemy to drop 1 {crystal}";

    public override int Price => 15;

    public override Module CreateModule()
    {
        return new MeltingModule();
    }

}