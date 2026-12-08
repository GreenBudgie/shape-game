public partial class EnemyTrapezoid : Enemy
{

    private const float SideDistance = 800f; 
    private const float MinToFloor = 200f;
    
    private readonly float _distanceFromEdge = RandomUtils.Range(150, 300);
    private readonly float _distanceFromPlayerY = RandomUtils.Range(-50, 50);
    private readonly float _followSpeed = RandomUtils.Range(3, 4);
    private Side _preferredSide;

    private readonly Vector2 _previewSpawnPosition = new(77, 0);
    private readonly FloatRange _timeToAttack = new(0.4f, 0.8f);

    private double _attackTimer;
    private RotationRetainer _rotationRetainer = null!;
    
    protected override void Setup()
    {
        base.Setup();

        _attackTimer = _timeToAttack.Random() * 2;
        HealthController.MaxHealth = 25;
        
        _preferredSide = GlobalPosition.X < ShapeGame.Center.X ? Side.Left : Side.Right;
        
        _rotationRetainer = RotationRetainer.Attach(this);
        _rotationRetainer.IsEnabled = false;
        _rotationRetainer.Force = 1000f;
        _rotationRetainer.Threshold = 2f;
    }

    public override void _Process(double delta)
    {
        base._Process(delta);

        if (!IsActive || HealthController.IsDestroyed())
        {
            return;
        }
        
        _attackTimer -= delta;
        if (_attackTimer < 0)
        {
            PrepareAttack();
            _attackTimer = _timeToAttack.Random();
        }
    }

    private void PrepareAttack()
    {
        var preview = EnemyTrapezoidProjectilePreview.Create(this);
        preview.Position = _previewSpawnPosition;
        AddChild(preview);
        MoveChild(preview, 0);

        preview.PreviewAnimationFinished += Attack;
    }

    private void Attack()
    {
        const float speedFactor = 1.5f;
        const float minSpeed = 1000f;
        
        var playerPosition = Player.FindPlayer()?.GlobalPosition ?? ShapeGame.Center;
        var distanceToPlayer = GlobalPosition.DistanceTo(playerPosition);

        var direction = Vector2.FromAngle(Rotation);
        var context = new SpawnableContext(new SingleSpawnableProducer(EnemyTrapezoidProjectile.Create()))
        {
            Position = ToGlobal(_previewSpawnPosition),
            Source = this,
            Direction = direction,
        };

        var speed = Max(minSpeed, distanceToPlayer * speedFactor);
        context.AddStat(new(StatTypeRegistry.Speed) { Value = speed });
        context.AddStat(new(StatTypeRegistry.Damage) { Value = 2 });
        
        context.ForceSpawn();
        
        const float impulseOffset = 10f;
        var randomOffset = new Vector2(
            (float)GD.RandRange(-impulseOffset, impulseOffset),
            (float)GD.RandRange(-impulseOffset, impulseOffset)
        );

        ApplyImpulse(-direction * speed * 0.1f, randomOffset);
    }

    public override void _PhysicsProcess(double delta)
    {
        base._PhysicsProcess(delta);

        if (!IsActive)
        {
            _rotationRetainer.IsEnabled = false;
            return;
        }

        var playerPosition = Player.FindPlayer()?.GlobalPosition ?? ShapeGame.Center;
        var preferredPosition = GetPreferredPosition(playerPosition);
        var direction = GlobalPosition.DirectionTo(preferredPosition);
        var distance = GlobalPosition.DistanceTo(preferredPosition);

        ApplyCentralForce(direction * distance * _followSpeed);
        
        LookAtPlayer(playerPosition);
        AvoidPlayer(playerPosition);
    }

    private void AvoidPlayer(Vector2 playerPosition)
    {
        if (GlobalPosition.Y > ShapeGame.PlayableArea.End.Y - MinToFloor)
        {
            return;
        }
        
        const float maxAvoidDistance = 1000f;
        const float avoidSpeed = 7f;

        var distanceToPlayerSq = GlobalPosition.DistanceSquaredTo(playerPosition);
        if (distanceToPlayerSq > maxAvoidDistance * maxAvoidDistance)
        {
            return;
        }

        var distanceToPlayer = Sqrt(distanceToPlayerSq);
        var vectorAgainstPlayer = playerPosition.Y > GlobalPosition.Y ? Vector2.Up : Vector2.Down;
        
        var force = vectorAgainstPlayer * (avoidSpeed * distanceToPlayer);
        ApplyCentralForce(force);
    }

    private void LookAtPlayer(Vector2 playerPosition)
    {
        const float targetElevationPerDistance = 0.2f;
        
        var distanceToPlayer = GlobalPosition.DistanceTo(playerPosition);
        var elevation = distanceToPlayer * targetElevationPerDistance;
        var elevationVector = new Vector2(0, elevation);
        
        var preferredAngle = GlobalPosition.AngleToPoint(playerPosition - elevationVector);
        
        _rotationRetainer.IsEnabled = true;
        _rotationRetainer.RotationToRetain = preferredAngle;
    }

    private Vector2 GetPreferredPosition(Vector2 playerPosition)
    {
        var occupyingSide = GetOccupyingSide(playerPosition);
        
        var x = occupyingSide == Side.Left ? _distanceFromEdge : ShapeGame.PlayableArea.End.X - _distanceFromEdge;
        var y = playerPosition.Y + _distanceFromPlayerY;
        return new Vector2(x, y);
    }

    private Side GetOccupyingSide(Vector2 playerPosition)
    {
        var playerSide = GetSideByPosition(playerPosition);
        if (!playerSide.HasValue)
        {
            return _preferredSide;
        }

        return playerSide.Value == Side.Left ? Side.Right : Side.Left;
    }

    private Side? GetSideByPosition(Vector2 position)
    {
        if (position.X < SideDistance)
        {
            return Side.Left;
        }
        
        if (position.X > ShapeGame.PlayableArea.End.X - SideDistance)
        {
            return Side.Right;
        }

        return null;
    }

    public override Color GetColor() => ColorScheme.Orange;

    public override float GetCrystalsToDrop()
    {
        return 3;
    }

    private enum FleeState
    {
        Safe,
        Fleeing,
        Fled
    }

    private enum Side
    {
        Left,
        Right
    }
}
