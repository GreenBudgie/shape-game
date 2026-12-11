public partial class RerollButton : PlayerInteractable
{
    
    private const float StartRerollCost = 5;

    private static readonly PackedScene Scene = GD.Load<PackedScene>("uid://b2xvbpaavleki");

    public static RerollButton Create()
    {
        var node = Scene.Instantiate<RerollButton>();
        return node;
    }
  
    private Sprite2D _buttonSprite = null!;
    private Sprite2D _arrowSprite = null!;
    private HBoxContainer _priceContainer = null!;
    private Label _priceLabel = null!;
    
    private Tween? _arrowTween;

    private float _currentRerollCost = StartRerollCost;

    public override void _Ready()
    {
        _buttonSprite = GetNode<Sprite2D>("ButtonSprite");
        _arrowSprite = GetNode<Sprite2D>("ArrowSprite");
        
        base._Ready();
        
        Effects.GlowColor = ColorScheme.LightBlueGreen;
        _arrowSprite.Modulate = _arrowSprite.Modulate.AsTransparent();
        
        PositionRetainer.IsEnabled = true;
        RotationRetainer.IsEnabled = true;
        
        _priceContainer = GetNode<HBoxContainer>("PriceContainer"); 
        _priceLabel = GetNode<Label>("PriceContainer/PriceLabel");
        UpdateRerollCostText();

        PlayAppearAnimation();
    }

    protected override Sprite2D GetMainSprite()
    {
        return _buttonSprite;
    }

    protected override Node2D GetMainVisualNode()
    {
        return _buttonSprite;
    }

    private int GetActualRerollCost()
    {
        return Shop.Instance.GetCostWithInflation(_currentRerollCost);
    }
    
    private new void PlayAppearAnimation()
    {
        if (IsRemoving)
        {
            return;
        }

        _arrowSprite.RotationDegrees = 90;
        
        _arrowTween?.Kill();
        _arrowTween = CreateTween().SetEase(Tween.EaseType.Out).SetTrans(Tween.TransitionType.Quad);
        _arrowTween.FadeIn(_arrowSprite, AnimationDuration).SetDelay(AnimationDuration);
        _arrowTween.Parallel().TweenRotationDegrees(_arrowSprite, 0, AnimationDuration * 2).SetDelay(AnimationDuration);
        
        base.PlayAppearAnimation();
    }

    public override void OnUse()
    {
        var cost = GetActualRerollCost();
        if (!CrystalManager.Instance.HasCrystals(cost))
        {
            return;
        }
        
        const float duration = 0.3f;
        
        AnimationTween?.Kill();
        AnimationTween = CreateTween().SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.Out);
        AnimationTween.TweenScale(_buttonSprite, 0.9f, duration / 2);
        AnimationTween.TweenScale(_buttonSprite, 1.1f, duration / 2);
        
        _arrowTween?.Kill();
        _arrowTween = CreateTween().SetEase(Tween.EaseType.Out).SetTrans(Tween.TransitionType.Quad);
        _arrowTween.TweenRotationDegrees(_arrowSprite, 360, duration);
        _arrowTween.TweenCallback(Callable.From(() => _arrowSprite.RotationDegrees = 0 ));
        
        Shop.Instance.Reroll();
        CrystalManager.Instance.Crystals -= cost;
        _currentRerollCost += StartRerollCost;
        UpdateRerollCostText();
    }

    public override void OnSelect()
    {
        PlaySelectAnimation();
        
        _arrowTween?.Kill();
        _arrowTween = CreateTween().SetEase(Tween.EaseType.Out).SetTrans(Tween.TransitionType.Quad);
        _arrowTween.TweenRotationDegrees(_arrowSprite, 90, AnimationDuration);
        
        var isAffordable = CrystalManager.Instance.Crystals >= StartRerollCost;
        if (!isAffordable)
        {
            InfoLabel.Instance.ChangeText("Not enough crystals to reroll shop");
            return;
        }
        
        InfoLabel.Instance.ChangeText("Press [E] to reroll shop");
    }

    public override void OnDeselect()
    {
        PlayDeselectAnimation();
        
        _arrowTween?.Kill();
        _arrowTween = CreateTween().SetEase(Tween.EaseType.In).SetTrans(Tween.TransitionType.Quad);
        _arrowTween.TweenRotationDegrees(_arrowSprite, 0, AnimationDuration);
        
        InfoLabel.Instance.ClearText();
    }
    
    public override void OnRemove()
    {
        PlayRemoveAnimationAndRemove();
    }

    private void UpdateRerollCostText()
    {
        _priceLabel.Text = GetActualRerollCost().ToString();
    }
}
