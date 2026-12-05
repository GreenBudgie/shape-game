using System.Collections.Generic;

public class EnemyDamageModuleType : ModifierModuleType
{

    public override Texture2D Texture => GD.Load<Texture2D>("uid://ckttb5ut61hfs");

    public override ModuleShape Shape => ModuleShapeRegistry.Single;

    public override string Name => "Enemy Damage";

    public override DynamicString Description => "+1% {stat:damage} {color:red=damage} for every destroyed enemy";

    public override int Price => 8;

    public override HashSet<HexCoordinates> OutgoingConnections => [HexCoordinates.Top];

    public override Module CreateModule()
    {
        return new EnemyDamageModule();
    }

}
