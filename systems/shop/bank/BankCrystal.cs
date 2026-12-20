public partial class BankCrystal : RigidBody2D
{

    private static readonly PackedScene Scene = GD.Load<PackedScene>("uid://crk44iixtjpq4");

    public static BankCrystal Create()
    {
        var node = Scene.Instantiate<BankCrystal>();
        return node;
    }

    private const float TweenDuration = 0.25f;

    private bool _isRemoving;
    private Tween? _tween;
    private Sprite2D _sprite = null!;

    public override void _Ready()
    {
        _sprite = GetNode<Sprite2D>("Sprite2D");
        _sprite.Scale = new Vector2(2, 2);
        
        Modulate = Modulate.AsTransparent();

        _tween = CreateTween().SetEase(Tween.EaseType.Out).SetTrans(Tween.TransitionType.Quad).SetParallel();
        _tween.FadeIn(this, TweenDuration);
        _tween.TweenScaleReset(_sprite, TweenDuration);
                
        var player = Player.FindPlayer();
        if (player != null)
        {
            _sprite.GlobalPosition = player.GlobalPosition;
            _tween.TweenPosition(_sprite, Vector2.Zero, TweenDuration);
        }

        GamePhaseManager.Instance.PhaseChanged += OnPhaseChange;
    }

    public override void _ExitTree()
    {
        GamePhaseManager.Instance.PhaseChanged -= OnPhaseChange;
    }

    private void OnPhaseChange(GamePhase phase)
    {
        if (phase != GamePhase.Shop)
        {
            Remove();
        }
    }

    public void Remove()
    {
        if (_isRemoving)
        {
            return;
        }

        CollisionLayer = 0;
        CollisionMask = 0;
        Freeze = true;

        _isRemoving = true;
        _tween?.Kill();
        _tween = CreateTween().SetEase(Tween.EaseType.Out).SetTrans(Tween.TransitionType.Quad).SetParallel();
        _tween.FadeOut(this, TweenDuration);
        _tween.TweenScale(_sprite, 2, TweenDuration);
        
        var player = Player.FindPlayer();
        if (player != null)
        {
            _tween.TweenGlobalPosition(_sprite, player.GlobalPosition, TweenDuration);
        }

        _tween.Finished += QueueFree;
    }
}
