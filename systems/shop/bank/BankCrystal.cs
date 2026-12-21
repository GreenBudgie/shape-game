public partial class BankCrystal : RigidBody2D
{

    private static readonly PackedScene Scene = GD.Load<PackedScene>("uid://crk44iixtjpq4");


    private const float TweenDuration = 0.25f;

    private bool _isRemoving;
    private Tween? _tween;
    private Sprite2D _sprite = null!;
    private bool _animateToPlayer;
        
    public static BankCrystal Create(bool animateToPlayer)
    {
        var node = Scene.Instantiate<BankCrystal>();
        node._animateToPlayer = animateToPlayer;
        return node;
    }

    public override void _Ready()
    {
        _sprite = GetNode<Sprite2D>("Sprite2D");
        
        _tween = BankCrystalAnimations.AnimateAppear(this, _sprite, _animateToPlayer);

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
            Remove(false);
        }
    }

    public void Remove(bool animateToPlayer)
    {
        if (_isRemoving)
        {
            return;
        }
        
        _isRemoving = true;
        
        CollisionLayer = 0;
        CollisionMask = 0;
        
        BankCrystalAnimations.AnimateTake(_tween, this, _sprite, animateToPlayer);
    }
}
