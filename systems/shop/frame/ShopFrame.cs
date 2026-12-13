public partial class ShopFrame : PanelContainer
{

    private static readonly PackedScene Scene = GD.Load<PackedScene>("uid://djuknjngamaph");

    public static ShopFrame Create()
    {
        var node = Scene.Instantiate<ShopFrame>();
        node._outline = node.GetNode<NinePatchRect>("Outline");
        node._fill = node.GetNode<NinePatchRect>("Fill");
        node.HeaderLabel = node.GetNode<RichTextLabel>("%HeaderLabel");
        node.DescriptionLabel = node.GetNode<RichTextLabel>("%DescriptionLabel");
        node.PriceLabel = node.GetNode<RichTextLabel>("%PriceLabel");
        return node;
    }

    private NinePatchRect _outline = null!;
    private NinePatchRect _fill = null!;
    
    public RichTextLabel HeaderLabel { get; private set; } = null!;
    public RichTextLabel DescriptionLabel { get; private set; } = null!;
    public RichTextLabel PriceLabel { get; private set; } = null!;
    
    private Tween? _tween;

    public void SetOutlineColor(Color color)
    {
        _outline.Modulate = color;
    }
    
    public void SetFillColor(Color color)
    {
        _fill.Modulate = color;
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

    public void SetPrice(int price)
    {
        PriceLabel.Text = $"{{color:yellow={price}}} {{crystal}}".FormatDynamic();
    }

    public void SetSizeDeferred(Vector2 size)
    {
        SetDeferred(Control.PropertyName.Size, size);
    }
    
}
