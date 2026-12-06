public partial class ModuleInfo : Control
{

    private const float MaxWidth = 840;

    private static readonly PackedScene Scene = GD.Load<PackedScene>("uid://c47f74u04f8m2");
    
    private Module _module = null!;

    private RichTextLabel _title = null!;
    private RichTextLabel _rarity = null!;
    private RichTextLabel _description = null!;
    private StatsContainer _statsContainer = null!;
    private PanelContainer _panel = null!;
    private NinePatchRect _frameFill = null!;
    private NinePatchRect _frameOutline = null!;

    private Tween? _scaleTween;
    private bool _isRemoving;
    private bool _isInInventory;
    
    public static ModuleInfo Create(Module module)
    {
        var node = Scene.Instantiate<ModuleInfo>();
        node._module = module;
        return node;
    }

    public override void _Ready()
    {
        _isInInventory = InventoryManager.Instance.IsOpen;
        
        _panel = GetNode<PanelContainer>("PanelContainer");
        _title = GetNode<RichTextLabel>("%Title");
        _rarity = GetNode<RichTextLabel>("%Rarity");
        _description = GetNode<RichTextLabel>("%Description");
        _statsContainer = GetNode<StatsContainer>("%StatsContainer");
        _frameFill = GetNode<NinePatchRect>("%FrameFill");
        _frameOutline = GetNode<NinePatchRect>("%FrameOutline");

        _title.Clear();
        _title.PushBold();
        _title.AppendText(_module.Type.Name);
        _title.Pop();
        
        _rarity.Clear();
        _rarity.AddImage(_module.Type.Rarity.Icon, width: 40);
        _rarity.AppendText(" " + _module.Type.Rarity.Name);
        
        _description.Text = _module.Type.Description;

        _frameFill.Modulate = ColorScheme.DarkOrange.WithAlpha(0.9f);
        _frameOutline.Modulate = _module.Type.Color;
        
        AddStats();

        Scale = Vector2.Zero;
        PlayScaleEffect(finalScale: 1, xDuration: 0.1f, yDuration: 0.2f);
    }

    public override void _Process(double delta)
    {
        if (_isRemoving)
        {
            return;
        }

        SelectPosition();
    }

    private void SelectPosition()
    {
        Vector2 position;
        if (_isInInventory)
        {
            position = GetGlobalMousePosition();
        }
        else
        {
            position = Player.FindPlayer()?.GlobalPosition ?? ShapeGame.Center;
        }

        var size = _panel.Size;
        var offset = new Vector2(0, size.Y / 2f);
        var realStartPosition = position - offset;

        var clampedStartPositionX = Clamp(realStartPosition.X, 0, ShapeGame.WindowSize.X - size.X);
        var clampedStartPositionY = Clamp(realStartPosition.Y, 0, ShapeGame.WindowSize.Y - size.Y);
        var clampedStartPosition = new Vector2(clampedStartPositionX, clampedStartPositionY);

        GlobalPosition = clampedStartPosition + offset;
    }

    public void Remove()
    {
        _isRemoving = true;
        var tween = PlayScaleEffect(finalScale: 0, xDuration: 0.2f, yDuration: 0.1f);
        tween.Finished += QueueFree;
    }

    private Tween PlayScaleEffect(float finalScale, float xDuration, float yDuration)
    {
        _scaleTween?.Kill();
        _scaleTween = CreateTween().SetEase(Tween.EaseType.Out).SetTrans(Tween.TransitionType.Sine);
        _scaleTween.TweenProperty(this, "scale:x", finalScale, xDuration);
        _scaleTween.Parallel().TweenProperty(this, "scale:y", finalScale, yDuration);
        return _scaleTween;
    }

    private void AddStats()
    {
        if (_module.GetStats().Count == 0)
        {
            _statsContainer.QueueFree();
            return;
        }
        
        foreach (var stat in _module.GetStats())
        {
            AddStat(stat);
        }
    }

    private void AddStat(SpawnableStat statType)
    {
        _statsContainer.AddStat(statType);
    }

}