public partial class EnemyTrapezoidProjectile : BasicRigidBodyProjectile
{

    private static readonly PackedScene Scene = GD.Load<PackedScene>("uid://cboixn208ycke");
    
    public static EnemyTrapezoidProjectile Create()
    {
        return Scene.Instantiate<EnemyTrapezoidProjectile>();
    }
    
    public override void Setup(SpawnableContext context)
    {
        Rotation = context.Direction.Angle();
    }

    public override void _IntegrateForces(PhysicsDirectBodyState2D state)
    {
        base._IntegrateForces(state);
      
        Rotation = LinearVelocity.Angle();
    }
}