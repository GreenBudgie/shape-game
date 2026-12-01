public partial class EnemyTrapezoidProjectilePreview : Sprite2D
{

    private const float OffsetX = -54;

    [Signal]
    public delegate void PreviewAnimationFinishedEventHandler();

    private static readonly PackedScene Scene = GD.Load<PackedScene>("uid://c7uy7rg76s53r");

    private EnemyTrapezoid _owner = null!;
    
    public static EnemyTrapezoidProjectilePreview Create(EnemyTrapezoid owner)
    {
        var node = Scene.Instantiate<EnemyTrapezoidProjectilePreview>();
        node._owner = owner;
        return node;
    }
    
    public override void _Ready()
    {
        Offset = new Vector2(OffsetX, 0);

        var tween = CreateTween().SetEase(Tween.EaseType.In).SetTrans(Tween.TransitionType.Quad);
        tween.TweenSpriteOffset(this, Vector2.Zero, 0.5f);
        tween.Finished += Remove;

        _owner.HealthController.Destroyed += QueueFree;
    }

    public override void _ExitTree()
    {
        _owner.HealthController.Destroyed -= QueueFree;
    }

    private void Remove()
    {
        EmitSignalPreviewAnimationFinished();
        QueueFree();
    }
}