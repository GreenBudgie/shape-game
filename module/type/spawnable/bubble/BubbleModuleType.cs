public class BubbleModuleType : SpawnableModuleType
{

    public override Texture2D Texture => GD.Load<Texture2D>("uid://dadnl2140mrcf");

    public override ModuleShape Shape => ModuleShapeRegistry.Single;

    public override string Name => "Bubbles";

    public override DynamicString Description => "Soap bubbles. They actually can damage!";

    public override int Price => 4;

    public override Module CreateModule()
    {
        return new BubbleModule();
    }

}
