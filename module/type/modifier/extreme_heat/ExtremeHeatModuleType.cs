using System.Collections.Generic;

public class ExtremeHeatModuleType : ModifierModuleType
{

    public override Texture2D Texture => GD.Load<Texture2D>("uid://bswc6t2v1atw5");

    public override ModuleShape Shape => ModuleShapeRegistry.Double;

    public override string Name => "Extreme Heat";

    public override DynamicString Description => "Hitting a burning enemy increases fire tick damage by the number of burning enemies on screen, +1 for each enemy";

    public override int Price => 12;

    public override HashSet<HexCoordinates> OutgoingConnections => [HexCoordinates.Top * 2];

    public override ModuleRarity Rarity => ModuleRarityRegistry.Rare;

    public override Module CreateModule()
    {
        return new ExtremeHeatModule();
    }

}