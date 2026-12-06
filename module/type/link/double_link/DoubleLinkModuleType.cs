using System.Collections.Generic;

public class DoubleLinkModuleType : LinkModuleType
{

    public override Texture2D Texture => GD.Load<Texture2D>("uid://1pokh1b8yerw");

    public override ModuleShape Shape => ModuleShapeRegistry.Double;

    public override string Name => "Double Link";

    public override DynamicString Description => "Does nothing on itself, but allows to share connections between two modules";

    public override int Price => 10;

    public override HashSet<HexCoordinates> OutgoingConnections => [HexCoordinates.Top * 2, HexCoordinates.Bottom];

    public override ModuleRarity Rarity => ModuleRarityRegistry.Rare;

    public override Module CreateModule()
    {
        return new DoubleLinkModule();
    }

}
