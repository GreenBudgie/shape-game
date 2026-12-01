public partial class EnemyTrapezoidProjectilePreview : Sprite2D
{

    private const float OffsetX = -54;

    [Signal]
    public delegate void PreviewAnimationFinishedEventHandler();

    private static readonly PackedScene Scene = GD.Load<PackedScene>("uid://c7uy7rg76s53r");

    public static EnemyTrapezoidProjectilePreview Create()
    {
        var node = Scene.Instantiate<EnemyTrapezoidProjectilePreview>();
        return node;
    }
    
    public override void _Ready()
    {
        Offset = new Vector2(OffsetX, 0);

        var tween = CreateTween().SetEase(Tween.EaseType.In).SetTrans(Tween.TransitionType.Quad);
        tween.TweenSpriteOffset(this, Vector2.Zero, 0.5f);
        tween.Finished += Remove;
    }

    private void Remove()
    {
        EmitSignalPreviewAnimationFinished();
        QueueFree();
    }
}