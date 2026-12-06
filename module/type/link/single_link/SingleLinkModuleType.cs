using System.Collections.Generic;

public class SingleLinkModuleType : LinkModuleType
{

    public override Texture2D Texture => GD.Load<Texture2D>("uid://cfphh5raup52e");

    public override ModuleShape Shape => ModuleShapeRegistry.Single;

    public override string Name => "Link";

    public override DynamicString Description => "Does nothing on itself, but allows to redirect a module link";

    public override int Price => 1;

    public override HashSet<HexCoordinates> OutgoingConnections => [HexCoordinates.Top];

    public override Module CreateModule()
    {
        return new SingleLinkModule();
    }

}
