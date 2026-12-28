using System.Collections.Generic;

public class HeatModuleType : ModifierModuleType
{

    public override Texture2D Texture => GD.Load<Texture2D>("uid://brund1n41jn8h");

    public override ModuleShape Shape => ModuleShapeRegistry.Single;

    public override string Name => "Heat";

    public override DynamicString Description => "Hitting a burning enemy increases fire tick damage by 1";

    public override int Price => 8;

    public override HashSet<HexCoordinates> OutgoingConnections => [HexCoordinates.Top];

    public override Module CreateModule()
    {
        return new HeatModule();
    }

}