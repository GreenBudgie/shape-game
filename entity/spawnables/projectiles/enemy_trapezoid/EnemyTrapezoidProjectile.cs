public partial class EnemyTrapezoidProjectile : BasicRigidBodyProjectile
{

    private static readonly PackedScene Scene = GD.Load<PackedScene>("uid://cboixn208ycke");
    
    public static EnemyTrapezoidProjectile Create()
    {
        return Scene.Instantiate<EnemyTrapezoidProjectile>();
    }

    public override void _PhysicsProcess(double delta)
    {
        base._PhysicsProcess(delta);
        
        Rotation = LinearVelocity.Angle();
    }
}