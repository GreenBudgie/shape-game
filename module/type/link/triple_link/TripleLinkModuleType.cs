using System.Collections.Generic;

public class TripleLinkModuleType : LinkModuleType
{

    public override Texture2D Texture => GD.Load<Texture2D>("uid://c4jw8ktusft8f");

    public override ModuleShape Shape => ModuleShapeRegistry.Triple;

    public override string Name => "Triple Link";

    public override DynamicString Description => "Does nothing on itself, but allows to share connections between three modules";

    public override int Price => 20;

    public override HashSet<HexCoordinates> OutgoingConnections => [
        HexCoordinates.TopLeft,
        HexCoordinates.Top + HexCoordinates.TopRight,
        HexCoordinates.BottomRight
    ];
    
    public override ModuleRarity Rarity => ModuleRarityRegistry.BlackMarket;

    public override Module CreateModule()
    {
        return new TripleLinkModule();
    }

}
