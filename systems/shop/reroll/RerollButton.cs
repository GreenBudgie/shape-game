public partial class RerollButton : PlayerInteractable
{
    
    private const float AlphaTweenDuration = 0.2f;
    private const float StartRerollCost = 5;

    private static readonly PackedScene Scene = GD.Load<PackedScene>("uid://b2xvbpaavleki");

    public static RerollButton Create()
    {
        var node = Scene.Instantiate<RerollButton>();
        return node;
    }
    
    private PositionRetainer _positionRetainer = null!;
    private RotationRetainer _rotationRetainer = null!;

    private Sprite2D _buttonSprite = null!;
    private Sprite2D _arrowSprite = null!;
    private VisualEffects _effects = null!;
    private HBoxContainer _priceContainer = null!;
    private Label _priceLabel = null!;
    
    private Tween? _buttonTween;
    private Tween? _arrowTween;
    private Tween? _alphaTween;

    private float _currentRerollCost = StartRerollCost;

    public override void _Ready()
    {
        base._Ready();
        
        _buttonSprite = GetNode<Sprite2D>("ButtonSprite");
        _arrowSprite = GetNode<Sprite2D>("ArrowSprite");
        
        _buttonSprite.Scale = new Vector2(1.2f, 1.2f);
        _arrowSprite.Modulate = _arrowSprite.Modulate.AsTransparent();
        Modulate = Modulate.AsTransparent();
        
        _effects = VisualEffects.Attach(_buttonSprite);
        _effects.GlowEnabled = true;
        _effects.GlowColor = ColorScheme.LightBlueGreen;
        _effects.GlowStrength = 1f;
        _effects.GlowRadius = 0f;
        
        _positionRetainer = PositionRetainer.Attach(this);
        _positionRetainer.IsEnabled = true;
        _positionRetainer.Force = 0.1f;
        _positionRetainer.RetainStrength = PositionRetainer.Strength.Square;
        
        _rotationRetainer = RotationRetainer.Attach(this);
        _rotationRetainer.IsEnabled = true;
        _rotationRetainer.Force = 10000f;
        _rotationRetainer.Threshold = 0;
        
        _priceContainer = GetNode<HBoxContainer>("PriceContainer"); 
        _priceLabel = GetNode<Label>("PriceContainer/PriceLabel");
        UpdateRerollCostText();

        PlayAppearAnimation();
    }

    private int GetActualRerollCost()
    {
        return Shop.Instance.GetCostWithInflation(_currentRerollCost);
    }
    
    private void PlayAppearAnimation()
    {
        if (IsRemoving)
        {
            return;
        }

        _arrowSprite.RotationDegrees = 90;
        
        const float buttonAppearDuration = 0.2f;
        const float arrowAppearDuration = 0.2f;
        
        _buttonTween?.Kill();
        _buttonTween = CreateTween().SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.In);
        _buttonTween.TweenScaleReset(_buttonSprite, buttonAppearDuration);

        _arrowTween?.Kill();
        _arrowTween = CreateTween().SetEase(Tween.EaseType.Out).SetTrans(Tween.TransitionType.Quad);
        _arrowTween.FadeIn(_arrowSprite, arrowAppearDuration).SetDelay(buttonAppearDuration);
        _arrowTween.Parallel().TweenRotationDegrees(_arrowSprite, 0, arrowAppearDuration * 2).SetDelay(buttonAppearDuration);
        
        _alphaTween?.Kill();
        _alphaTween = CreateTween().SetParallel().SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.In);
        _alphaTween.FadeIn(this, AlphaTweenDuration);
    }

    public override void OnUse()
    {
        var cost = GetActualRerollCost();
        if (!CrystalManager.Instance.HasCrystals(cost))
        {
            return;
        }
        
        const float duration = 0.3f;
        
        _buttonTween?.Kill();
        _buttonTween = CreateTween().SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.Out);
        _buttonTween.TweenScale(_buttonSprite, 0.9f, duration / 2);
        _buttonTween.TweenScale(_buttonSprite, 1.1f, duration / 2);
        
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
        const float duration = 0.2f;
        
        _buttonTween?.Kill();
        _buttonTween = CreateTween().SetParallel().SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.Out);
        _buttonTween.TweenScale(_buttonSprite, 1.1f, duration);
        _buttonTween.TweenGlowRadius(_effects, 60, duration);
        
        _arrowTween?.Kill();
        _arrowTween = CreateTween().SetEase(Tween.EaseType.Out).SetTrans(Tween.TransitionType.Quad);
        _arrowTween.TweenRotationDegrees(_arrowSprite, 90, duration);
        
        var glowFadeInTweener = _buttonTween.TweenGlowFadeIn(_effects, duration);
        if (_alphaTween != null && _alphaTween.IsRunning())
        {
            glowFadeInTweener.SetDelay(AlphaTweenDuration - _alphaTween.GetTotalElapsedTime());
        }
        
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
        const float duration = 0.2f;
        
        _buttonTween?.Kill();
        _buttonTween = CreateTween().SetParallel().SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.In);
        _buttonTween.TweenScaleReset(_buttonSprite, duration);
        _buttonTween.TweenGlowRadius(_effects, 0, duration);
        _buttonTween.TweenGlowFadeOut(_effects, duration);
        
        _arrowTween?.Kill();
        _arrowTween = CreateTween().SetEase(Tween.EaseType.In).SetTrans(Tween.TransitionType.Quad);
        _arrowTween.TweenRotationDegrees(_arrowSprite, 0, duration);
        
        InfoLabel.Instance.ClearText();
    }
    
    public override void OnRemove()
    {
        const float duration = 0.2f;
        
        _buttonTween?.Kill();
        _buttonTween = CreateTween().SetParallel().SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.Out);
        _buttonTween.TweenScale(_buttonSprite, 1.2f, duration);
        _buttonTween.TweenGlowRadius(_effects, 0, duration / 4);
        _buttonTween.TweenGlowFadeOut(_effects, duration / 4);
        
        _alphaTween?.Kill();
        _alphaTween = CreateTween().SetParallel().SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.Out);
        _alphaTween.FadeOut(this, AlphaTweenDuration);

        _alphaTween.Finished += QueueFree;
    }

    private void UpdateRerollCostText()
    {
        _priceLabel.Text = GetActualRerollCost().ToString();
    }
}
