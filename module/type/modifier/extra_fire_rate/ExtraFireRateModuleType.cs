using System.Collections.Generic;

public class ExtraFireRateModuleType : ModifierModuleType
{

    public override Texture2D Texture => GD.Load<Texture2D>("uid://bet5sg5obim30");

    public override ModuleShape Shape => ModuleShapeRegistry.Double;

    public override string Name => "Extra Fire Rate";

    public override DynamicString Description => "Increases fire rate";

    public override int Price => 10;

    public override HashSet<HexCoordinates> OutgoingConnections => [HexCoordinates.Top * 2];

    public override Module CreateModule()
    {
        return new ExtraFireRateModule();
    }

}
