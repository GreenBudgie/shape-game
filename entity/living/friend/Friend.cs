public partial class Friend : Entity
{

    private static readonly PackedScene Scene = GD.Load<PackedScene>("uid://je71evfy46b3");

    public static Friend Create()
    {
        var node = Scene.Instantiate<Friend>();
        return node;
    }

    private PositionRetainer _positionRetainer = null!;
    private RotationRetainer _rotationRetainer = null!;
    
    protected override void Setup()
    {
        Rotation = RandomUtils.RandomAngle();

        HealthController.MaxHealth = 1;
        HealthController.IsInvulnerable = true;
        
        _positionRetainer = PositionRetainer.Attach(this);
        _positionRetainer.Force = 0.05f;
        _positionRetainer.PositionToRetain = GlobalPosition;
        _positionRetainer.RetainStrength = PositionRetainer.Strength.Linear;
        
        _rotationRetainer = RotationRetainer.Attach(this);
        _rotationRetainer.Force = 1000f;
        _rotationRetainer.Threshold = 2;
        _rotationRetainer.RotationToRetain = Pi;
    }

    public override Color GetColor()
    {
        return ColorScheme.LightGreen;
    }

    public void HoldPosition(Vector2 position)
    {
        _positionRetainer.PositionToRetain = position;
    }
    
    private bool _isFlyingBack;
    
    public void FlyBack(Vector2 position)
    {
        if (_isFlyingBack)
        {
            return;
        }

        _isFlyingBack = true;
        
        _positionRetainer.PositionToRetain = position;
        this.StartTimer(1f).Timeout += QueueFree;;
    }
    
}

