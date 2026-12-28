public partial class EnemyTrapezoidProjectile : BasicRigidBodyProjectile
{

    private static readonly AudioStream LaunchSound = GD.Load<AudioStream>("uid://clxwi0ldjds1c");
    private static readonly PackedScene Scene = GD.Load<PackedScene>("uid://cboixn208ycke");
    
    public static EnemyTrapezoidProjectile Create()
    {
        return Scene.Instantiate<EnemyTrapezoidProjectile>();
    }
    
    public override void Setup(SpawnableContext context)
    {
        base.Setup(context);
        Rotation = context.Direction.Angle();
    }

    protected override void OnReady()
    {
        base.OnReady();

        SoundManager.Instance.PlayPositionalSound(this, LaunchSound).RandomizePitchOffset(0.2f);
    }

    public override void _IntegrateForces(PhysicsDirectBodyState2D state)
    {
        base._IntegrateForces(state);
      
        Rotation = LinearVelocity.Angle();
    }
}