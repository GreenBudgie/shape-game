public partial class BankCrystal : RigidBody2D
{

    private const float MaxDistanceFromBank = 128;

    private static readonly PackedScene Scene = GD.Load<PackedScene>("uid://crk44iixtjpq4");

    private bool _isRemoving;
    private Tween? _tween;
    private Sprite2D _sprite = null!;
    private bool _animateToPlayer;
    private Bank _bank = null!;
        
    public static BankCrystal Create(Bank bank, bool animateToPlayer)
    {
        var node = Scene.Instantiate<BankCrystal>();
        node._animateToPlayer = animateToPlayer;
        node._bank = bank;
        node.PlaceIntoBank();
        return node;
    }

    public override void _Ready()
    {
        _sprite = GetNode<Sprite2D>("Sprite2D");
        
        _tween = BankCrystalAnimations.AnimateAppear(this, _sprite, _animateToPlayer);

        GamePhaseManager.Instance.PhaseChanged += OnPhaseChange;
    }

    public override void _Process(double delta)
    {
        if (!IsInstanceValid(_bank))
        {
            QueueFree();
            return;
        }

        if (_bank.GlobalPosition.DistanceSquaredTo(GlobalPosition) > MaxDistanceFromBank * MaxDistanceFromBank)
        {
            PlaceIntoBank();
        }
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

    private void PlaceIntoBank()
    {
        GlobalPosition = RandomUtils.RandomPointInRadius(100) + _bank.GlobalPosition;
    }
}
