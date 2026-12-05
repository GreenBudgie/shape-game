public partial class EnemyRectangleProjectilePreview : Sprite2D
{

    private static readonly PackedScene Scene = GD.Load<PackedScene>("uid://cx5i17e1gcnmb");

    private EnemyRectangle _owner = null!;
    
    public static EnemyRectangleProjectilePreview Create(EnemyRectangle owner)
    {
        var node = Scene.Instantiate<EnemyRectangleProjectilePreview>();
        node._owner = owner;
        node.Scale = Vector2.Zero;
        return node;
    }
    
    public override void _Ready()
    {
        var tween = CreateTween()
            .SetParallel()
            .SetTrans(Tween.TransitionType.Quint)
            .SetEase(Tween.EaseType.Out);

        tween.TweenProperty(this, ScaleProperty, Vector2.One, EnemyRectangle.ProjectileChargeTime);
        tween.TweenProperty(this, RotationDegreesProperty, 360, EnemyRectangle.ProjectileChargeTime);

        _owner.HealthController.Destroyed += Remove;
    }

    public override void _ExitTree()
    {
        _owner.HealthController.Destroyed -= Remove;
    }

    public void Launch()
    {
        if (!IsInstanceValid(_owner))
        {
            return;
        }

        var direction = Vector2.FromAngle(_owner.Rotation + Pi / 2);
        var context = new SpawnableContext(new SingleSpawnableProducer(EnemyRectangleProjectile.Create()))
        {
            Position = GlobalPosition,
            Source = _owner,
            Direction = direction,
        };
        
        const float initialSpeed = 1500f;
        const float initialSpeedDelta = 250f;
        var speed = RandomUtils.DeltaRange(initialSpeed, initialSpeedDelta);
        context.AddStat(new(StatTypeRegistry.Speed) { Value = speed });
        context.AddStat(new(StatTypeRegistry.Damage) { Value = 5 });
        
        context.ForceSpawn();
        QueueFree();
    }

    private void Remove()
    {
        var effects = VisualEffects.Attach(this);
        effects.DissolveEnabled = true;
        var tween = CreateTween();
        tween.TweenDissolveValue(effects, 0f, 0.25f);
        tween.Finished += QueueFree;
    }

}
