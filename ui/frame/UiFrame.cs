public partial class UiFrame : PanelContainer
{

    private static readonly PackedScene Scene = GD.Load<PackedScene>("uid://djuknjngamaph");

    public static UiFrame Create()
    {
        var node = Scene.Instantiate<UiFrame>();
        return node;
    }

    private static readonly Vector2 MinSize = new(128, 128);

    private Vector2 _targetSize;
    private Tween? _tween;

    public override void _Ready()
    {
        _targetSize = Size;
    }

    public void SetOutlineColor(Color color)
    {
        GetNode<NinePatchRect>("Outline").Modulate = color;
    }
    
    public void SetFillColor(Color color)
    {
        GetNode<NinePatchRect>("Fill").Modulate = color;
    }

    public void HideInstantly()
    {
        Modulate = Modulate.AsTransparent();
        Callable.From(() => Size = MinSize).CallDeferred();
        Hide();
    }

    public void AnimateShow(float duration)
    {
        Show();
        _tween?.Kill();
        _tween = CreateTween().SetEase(Tween.EaseType.Out).SetTrans(Tween.TransitionType.Quad).SetParallel();
        _tween.TweenSize(this, _targetSize, duration);
        _tween.FadeIn(this, duration / 2);
    }
    
    public void AnimateHide(float duration)
    {
        _tween?.Kill();
        _tween = CreateTween().SetEase(Tween.EaseType.In).SetTrans(Tween.TransitionType.Quad).SetParallel();
        _tween.TweenSize(this, MinSize, duration);
        _tween.FadeOut(this, duration / 2).SetDelay(duration / 2f);
        _tween.Finished += Hide;
    }
    
}
