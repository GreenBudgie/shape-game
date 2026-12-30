using System.Collections.Generic;

public class CheapGunpowderModuleType : ModifierModuleType
{

    public override Texture2D Texture => GD.Load<Texture2D>("uid://mh62jh0yroll");

    public override ModuleShape Shape => ModuleShapeRegistry.Single;

    public override string Name => "Cheap Gunpowder";

    public override DynamicString Description => "Provides additional damage at the cost of reload time";

    public override int Price => 8;

    public override HashSet<HexCoordinates> OutgoingConnections => [HexCoordinates.Top];

    public override Module CreateModule()
    {
        return new CheapGunpowderModule();
    }

}
