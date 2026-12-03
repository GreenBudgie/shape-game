public partial class ShopBackground : Sprite2D
{

    private const float ShowHideDuration = 0.4f;

    [Signal]
    public delegate void ShownEventHandler();

    private VisualEffects _effects = null!;
    
    public override void _Ready()
    {
        _effects = VisualEffects.Attach(this);
        _effects.MaskEnabled = true;
        _effects.MaskOrigin = MaskOrigin.Left;
        _effects.MaskProgress = 0;
    }

    private Tween? _tween;
    
    public void ShowBackground()
    {
        _tween?.Kill();
        _tween = CreateTween().SetEase(Tween.EaseType.Out).SetTrans(Tween.TransitionType.Quad);
        _tween.TweenMaskProgress(_effects, 1, ShowHideDuration);

        _tween.Finished += OnFullyShown;
    }

    private void OnFullyShown()
    {
        _effects.MaskOrigin = MaskOrigin.Right;
        EmitSignalShown();
    }
    
    public void HideBackground()
    {
        _tween?.Kill();
        _tween = CreateTween().SetEase(Tween.EaseType.In).SetTrans(Tween.TransitionType.Quad);
        _tween.TweenMaskProgress(_effects, 0, ShowHideDuration);
        
        _tween.Finished += OnFullyHidden;
    }

    private void OnFullyHidden()
    {
        _effects.MaskOrigin = MaskOrigin.Left;
    }
}
