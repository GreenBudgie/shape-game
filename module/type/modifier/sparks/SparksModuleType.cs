using System.Collections.Generic;

public class SparksModuleType : ModifierModuleType
{

    public override Texture2D Texture => GD.Load<Texture2D>("uid://db4o1ee0rmtu5");

    public override ModuleShape Shape => ModuleShapeRegistry.Single;

    public override string Name => "Sparks";

    public override DynamicString Description => "Hitting a burning enemy with projectile causes the fire to spread to nearby entities";

    public override int Price => 8;

    public override HashSet<HexCoordinates> OutgoingConnections => [HexCoordinates.Top];

    public override Module CreateModule()
    {
        return new SparksModule();
    }

}