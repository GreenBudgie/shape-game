using System.Linq;

public partial class WorldModule : PlayerInteractable
{
    private const float DefaultDamp = 2.0f;
    private const float PinnedDamp = 6.0f;

    private const float AlphaTweenDuration = 0.2f;
    
    private static readonly PackedScene Scene = GD.Load<PackedScene>("uid://d2oibytyvv11i");
    private static readonly PackedScene ConnectionShapeScene = GD.Load<PackedScene>("uid://do5oc5gogcakt");
    private static readonly PackedScene HexShapeScene = GD.Load<PackedScene>("uid://cqy7bjj6axtb2");
    private static readonly PackedScene CenterShapeScene = GD.Load<PackedScene>("uid://ck6x6rcjytgyo");
    
    private static readonly AudioStream HoverSound = GD.Load<AudioStream>("uid://dwa5hifbjtvf5");

    public Module Module { get; private set; } = null!;

    private ModuleDisplay _display = null!;
    private VisualEffects _effects = null!;
    private HBoxContainer _priceContainer = null!;
    private Label _priceLabel = null!;
    private ModuleInfo? _moduleInfo;
    
    private bool _isInShop;
    private PositionRetainer _positionRetainer = null!;
    private RotationRetainer _rotationRetainer = null!;
    private bool _isInfoShown;
    
    private Tween? _animationTween;
    private Tween? _alphaTween;
    
    public static WorldModule CreateForShop(ModuleType moduleType)
    {
        var worldModule = Scene.Instantiate<WorldModule>();
        worldModule.Module = moduleType.CreateModule();
        return worldModule;
    }
    
    public static WorldModule CreateForDrop(Module module)
    {
        var worldModule = Scene.Instantiate<WorldModule>();
        worldModule.Module = module;
        
        var player = Player.FindPlayer();
        if (player != null)
        {
            worldModule.GlobalPosition = player.GlobalPosition;
        }
        else
        {
            worldModule.GlobalPosition = ShapeGame.Center;
        }

        worldModule.Rotation = GD.Randf() * Tau;
        
        return worldModule;
    }

    public override void _Ready()
    {
        base._Ready();
        
        _display = ModuleDisplay.Create(Module.Type);
        AddChild(_display);
        
        _effects = VisualEffects.Attach(_display.Fill);
        _effects.GlowEnabled = true;
        _effects.GlowColor = Module.Type.Color.AsTransparent();
        _effects.GlowStrength = 1f;
        _effects.GlowRadius = 0f;
        _effects.BaseTint = _display.Fill.SelfModulate;
        _display.Fill.SelfModulate = Colors.White;

        var hexPositions = Module.Type.Shape.CenteredPixelHexPositions;
        foreach (var hex in hexPositions)
        {
            var hexShape = HexShapeScene.Instantiate<CollisionPolygon2D>();
            hexShape.Position = hex.Value;
            AddChild(hexShape);
            PlayerDetectionArea.AddChild(hexShape.Duplicate());
        }

        // TODO only works when every hex is close to the next one, will not work if I add larger shapes
        var positions = hexPositions.Values.ToList();
        for (var i = 0; i < positions.Count; i++)
        {
            for (var j = i + 1; j < positions.Count; j++)
            {
                var connectionShape = ConnectionShapeScene.Instantiate<CollisionShape2D>();
                connectionShape.Position = (positions[i] + positions[j]) / 2;
                connectionShape.Rotation = (positions[j] - positions[i]).Angle();
                AddChild(connectionShape);
                PlayerDetectionArea.AddChild(connectionShape.Duplicate());
            }
        }

        // TODO will not work if I add larger shapes
        if (Module.Type.Shape == ModuleShapeRegistry.Triple)
        {
            var averageX = hexPositions.Values.Sum(hex => hex.X) / 3;
            var averageY = hexPositions.Values.Sum(hex => hex.Y) / 3;
            var center = new Vector2(averageX, averageY);
            
            var centerShape = CenterShapeScene.Instantiate<CollisionShape2D>();
            centerShape.Position = center;
            AddChild(centerShape);
            PlayerDetectionArea.AddChild(centerShape.Duplicate());
        }
        
        const float priceGap = 50f;
        var lowestY = PlayerDetectionArea.GetCollisionRects().MaxBy(rect => rect.End.Y).End.Y;
        
        _priceContainer = GetNode<HBoxContainer>("PriceContainer"); 
        _priceContainer.GlobalPosition = _priceContainer.GlobalPosition with { Y = lowestY + priceGap };
        _priceContainer.Visible = false;
        
        _priceLabel = GetNode<Label>("PriceContainer/PriceLabel");
        _priceLabel.Text = GetActualPrice().ToString();

        Modulate = Colors.Transparent;
        Scale = new Vector2(1.2f, 1.2f);
        PlayDropAnimation();

        ScreenManager.Instance.AnyScreenOpened += OnAnyScreenOpen;
        ScreenManager.Instance.AllScreensClosed += OnAllScreensClosed;

        _positionRetainer = PositionRetainer.Attach(this);
        _positionRetainer.IsEnabled = false;
        _positionRetainer.Force = 0.1f;
        _positionRetainer.RetainStrength = PositionRetainer.Strength.Square;
        
        _rotationRetainer = RotationRetainer.Attach(this);
        _rotationRetainer.IsEnabled = false;
        _rotationRetainer.Force = 10000f;
        _rotationRetainer.Threshold = 0;
    }

    private int GetActualPrice()
    {
        return Shop.Instance.GetCostWithInflation(Module.Type.Price);
    }

    private void OnAnyScreenOpen()
    {
        if (_isInfoShown && IsSelected)
        {
            RemoveInfo();
        }
    }
    
    private void OnAllScreensClosed()
    {
        if (!_isInfoShown && IsSelected)
        {
            ShowInfo();
        }
    }

    public override void _ExitTree()
    {
        RemoveModuleInfo();
        
        ScreenManager.Instance.AnyScreenOpened -= OnAnyScreenOpen;
        ScreenManager.Instance.AllScreensClosed -= OnAllScreensClosed;
    }

    public override void OnUse()
    {
        PickUp();
    }

    private Tween? _priceTween;

    public void SetInShop()
    {
        _isInShop = true;
        
        _positionRetainer.IsEnabled = true;
        _positionRetainer.PositionToRetain = GlobalPosition;
        _rotationRetainer.IsEnabled = true;

        LinearDamp = PinnedDamp;
        AngularDamp = PinnedDamp;

        _priceContainer.Modulate = _priceContainer.Modulate.AsTransparent();
        
        _priceTween?.Kill();
        _priceTween = CreateTween().SetEase(Tween.EaseType.In).SetTrans(Tween.TransitionType.Quad);
        _priceTween.FadeIn(_priceContainer, 0.2f);
        
        _priceContainer.Visible = true;
    }

    public override void OnSelect()
    {
        if (!ScreenManager.Instance.IsAnyScreenOpen())
        {
            ShowInfo();
        }

        const float duration = 0.1f;
        
        _animationTween?.Kill();
        _animationTween = CreateTween().SetParallel().SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.Out);
        _animationTween.TweenScale(_display, 1.1f, duration);
        _animationTween.TweenGlowRadius(_effects, 30, duration);
        
        var glowFadeInTweener = _animationTween.TweenGlowFadeIn(_effects, duration);
        if (_alphaTween != null && _alphaTween.IsRunning())
        {
            glowFadeInTweener.SetDelay(AlphaTweenDuration - _alphaTween.GetTotalElapsedTime());
        }
    }
    
    private void ShowInfo()
    {
        if (_isInfoShown)
        {
            return;
        }
        
        _isInfoShown = true;
        
        _moduleInfo = ModuleInfo.Create(Module);
        ShapeGame.Instance.AddChild(_moduleInfo);

        SoundManager.Instance.PlaySound(HoverSound).RandomizePitchOffset(0.1f);
        
        if (!_isInShop)
        {
            InfoLabel.Instance.ChangeText("Press [E] to pick up");
            return;
        }
        
        var isAffordable = CrystalManager.Instance.Crystals >= Module.Type.Price;
        if (!isAffordable)
        {
            InfoLabel.Instance.ChangeText("Not enough crystals to buy");
            return;
        }
        
        InfoLabel.Instance.ChangeText("Press [E] to buy");
    }

    public override void OnDeselect()
    {
        RemoveInfo();
        
        const float duration = 0.1f;
        
        _animationTween?.Kill();
        _animationTween = CreateTween().SetParallel().SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.In);
        _animationTween.TweenScaleReset(_display, duration);
        _animationTween.TweenGlowRadius(_effects, 0, duration);
        _animationTween.TweenGlowFadeOut(_effects, duration);
    }

    private void RemoveInfo()
    {
        if (!_isInfoShown)
        {
            return;
        }
        
        _isInfoShown = false;
        
        RemoveModuleInfo();
        InfoLabel.Instance.ClearText();
    }
    
    private bool _isFirstPhysicsFrame = true;

    public override void _IntegrateForces(PhysicsDirectBodyState2D state)
    {
        base._IntegrateForces(state);

        if (_isInShop || !_isFirstPhysicsFrame)
        {
            return;
        }
        
        _isFirstPhysicsFrame = false;

        var torque = RandomUtils.RandomSignedDeltaRange(20000, 5000);
        ApplyTorqueImpulse(torque);
        
        var impulseDirection = GD.Randf() * Tau;
        var impulseStrength = (float)GD.RandRange(50f, 300f);
        var impulse = Vector2.FromAngle(impulseDirection) * impulseStrength;
        ApplyCentralImpulse(impulse);
    }

    private void PickUp()
    {
        if (_isInShop)
        {
            var canBuy = CrystalManager.Instance.Crystals >= Module.Type.Price;
            if (!canBuy)
            {
                return;
            }
            
            CrystalManager.Instance.Crystals -= Module.Type.Price;
        }
        
        InventoryManager.Instance.PickUpModule(Module);
        Remove();
    }

    private void PlayDropAnimation()
    {
        if (IsRemoving)
        {
            return;
        }
        
        const float duration = 0.2f;
        
        _animationTween?.Kill();
        _animationTween = CreateTween().SetParallel().SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.In);
        _animationTween.TweenScaleReset(_display, duration);
        
        _alphaTween?.Kill();
        _alphaTween = CreateTween().SetParallel().SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.In);
        _alphaTween.FadeIn(this, AlphaTweenDuration);
    }
    
    public override void OnRemove()
    {
        RemoveModuleInfo();

        const float duration = 0.2f;
        
        _animationTween?.Kill();
        _animationTween = CreateTween().SetParallel().SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.Out);
        _animationTween.TweenScale(_display, 1.2f, duration);
        _animationTween.TweenGlowRadius(_effects, 0, duration / 4);
        _animationTween.TweenGlowFadeOut(_effects, duration / 4);
        
        _alphaTween?.Kill();
        _alphaTween = CreateTween().SetParallel().SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.Out);
        _alphaTween.FadeOut(this, AlphaTweenDuration);

        _alphaTween.Finished += QueueFree;
    }

    private void RemoveModuleInfo()
    {
        _moduleInfo?.Remove();
        _moduleInfo = null;
    }

}