using System.Collections.Generic;

public class FirepowerModuleType : ModifierModuleType
{

    public override Texture2D Texture => GD.Load<Texture2D>("uid://v5cxc8yg4vfs");

    public override ModuleShape Shape => ModuleShapeRegistry.Single;

    public override string Name => "Firepower";

    public override DynamicString Description => $"+{FirepowerModule.PercentIncrease}% {{stat:damage}} when any enemy is destroyed directly by fire";

    public override int Price => 8;

    public override HashSet<HexCoordinates> OutgoingConnections => [HexCoordinates.Top];

    public override Module CreateModule()
    {
        return new FirepowerModule();
    }

}
