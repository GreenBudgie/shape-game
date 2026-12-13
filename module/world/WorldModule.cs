using System.Linq;

public partial class WorldModule : PlayerInteractable
{
    private const float DefaultDamp = 2.0f;
    private const float PinnedDamp = 6.0f;

    private static readonly PackedScene Scene = GD.Load<PackedScene>("uid://d2oibytyvv11i");
    private static readonly PackedScene ConnectionShapeScene = GD.Load<PackedScene>("uid://do5oc5gogcakt");
    private static readonly PackedScene HexShapeScene = GD.Load<PackedScene>("uid://cqy7bjj6axtb2");
    private static readonly PackedScene CenterShapeScene = GD.Load<PackedScene>("uid://ck6x6rcjytgyo");
    
    private static readonly AudioStream HoverSound = GD.Load<AudioStream>("uid://dwa5hifbjtvf5");

    public Module Module { get; private set; } = null!;

    private ModuleDisplay _display = null!;
    private ModuleInfo? _moduleInfo;
    
    private bool _isInShop;
    private bool _isInfoShown;
    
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
        _display = ModuleDisplay.Create(Module.Type);
        AddChild(_display);
        
        base._Ready();

        Effects.GlowColor = Module.Type.Color.AsTransparent();
        Effects.BaseTint = _display.Fill.SelfModulate;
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

        PlayAppearAnimation();

        ScreenManager.Instance.AnyScreenOpened += OnAnyScreenOpen;
        ScreenManager.Instance.AllScreensClosed += OnAllScreensClosed;
    }

    protected override Sprite2D GetMainSprite()
    {
        return _display.Fill;
    }

    protected override Node2D GetMainVisualNode()
    {
        return _display;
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

    public void SetInShop()
    {
        _isInShop = true;
        
        PositionRetainer.IsEnabled = true;
        PositionRetainer.PositionToRetain = GlobalPosition;
        RotationRetainer.IsEnabled = true;

        LinearDamp = PinnedDamp;
        AngularDamp = PinnedDamp;
    }

    public override void OnSelect()
    {
        if (!ScreenManager.Instance.IsAnyScreenOpen())
        {
            ShowInfo();
        }

        PlaySelectAnimation();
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

        var cost = Shop.Instance.GetCurrentModuleTypeCost(Module.Type);
        var isAffordable = CrystalManager.Instance.HasCrystals(cost);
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
        PlayDeselectAnimation();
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
            var cost = Shop.Instance.GetCurrentModuleTypeCost(Module.Type);
            var canBuy = CrystalManager.Instance.HasCrystals(cost);
            if (!canBuy)
            {
                return;
            }
            
            CrystalManager.Instance.Crystals -= cost;
        }
        
        InventoryManager.Instance.PickUpModule(Module);
        Remove();
    }
    
    public override void OnRemove()
    {
        RemoveModuleInfo();
        PlayRemoveAnimationAndRemove();
    }

    private void RemoveModuleInfo()
    {
        _moduleInfo?.Remove();
        _moduleInfo = null;
    }

}