public partial class ShopFrame : PanelContainer
{

    private static readonly PackedScene Scene = GD.Load<PackedScene>("uid://djuknjngamaph");

    public static ShopFrame Create()
    {
        var node = Scene.Instantiate<ShopFrame>();
        return node;
    }

    private Tween? _tween;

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
        Hide();
    }

    public void AnimateShow(float duration)
    {
        Show();
        _tween?.Kill();
        _tween = CreateTween().SetEase(Tween.EaseType.Out).SetTrans(Tween.TransitionType.Quad).SetParallel();
        _tween.TweenOffsetScaleReset(this, duration);
        _tween.FadeIn(this, duration / 2);
    }
    
    public void AnimateHide(float duration)
    {
        _tween?.Kill();
        _tween = CreateTween().SetEase(Tween.EaseType.In).SetTrans(Tween.TransitionType.Quad).SetParallel();
        _tween.TweenOffsetScale(this, Vector2.Zero, duration);
        _tween.FadeOut(this, duration / 2).SetDelay(duration / 2f);
        _tween.Finished += Hide;
    }
    
}
