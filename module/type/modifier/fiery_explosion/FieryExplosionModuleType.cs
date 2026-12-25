using System.Collections.Generic;

public class FieryExplosionModuleType : ModifierModuleType
{

    public override Texture2D Texture => GD.Load<Texture2D>("uid://dpxve8vl5j6iu");

    public override ModuleShape Shape => ModuleShapeRegistry.Single;

    public override string Name => "Fiery Explosion";

    public override DynamicString Description => "Explosions caused by projectile set affected enemies on fire";

    public override int Price => 8;

    public override HashSet<HexCoordinates> OutgoingConnections => [HexCoordinates.Top];

    public override Module CreateModule()
    {
        return new FieryExplosionModule();
    }

}
