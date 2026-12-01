using System.Collections.Generic;
using System.Linq;

public partial class EnemyRectangle : Enemy
{
    public const float ProjectileChargeTime = 0.2f;

    [Export] private AudioStream _chargeSound = null!;
    [Export] private AudioStream _launchSound = null!;

    private readonly FloatRange _fireDelay = new(0.5f, 2f);
    private readonly FloatRange _projectileLaunchDelay = new(0.1f, 0.2f);
    private const float PitchPerProjectileSpawn = 0.1f;

    private double _fireTimer;
    private List<ProjectileSpawn> _projectileSpawns = null!;
    private State _state = State.Idle;
    private readonly float _followHeight = RandomUtils.Range(300, 900);
    private readonly float _followXPositionDelta = RandomUtils.Range(-50, 50);
    private readonly float _followSpeed = RandomUtils.Range(5, 8);
    private Vector2? _followPoint;

    protected override void Setup()
    {
        base.Setup();

        _fireTimer = _fireDelay.Random();
        RotationDegrees = (float)GD.RandRange(-180f, 180f);

        var projectileSpawnPositionsNode = GetNode("ProjectileSpawnPositions");
        _projectileSpawns = projectileSpawnPositionsNode.GetChildren()
            .OfType<Marker2D>()
            .Select(node => new ProjectileSpawn(node))
            .ToList();

        HealthController.MaxHealth = 30;
    }

    public override void _PhysicsProcess(double delta)
    {
        base._PhysicsProcess(delta);

        if (HealthController.IsDestroyed())
        {
            return;
        }

        FollowPlayer();
        
        // Resist the tilt, trying to return to 0 degrees of rotation
        const float noTorqueThresholdDegrees = 2f;
        var rotationDegrees = RotationDegrees;
        if (Abs(rotationDegrees) < noTorqueThresholdDegrees)
        {
            return;
        }

        const float torqueByDegree = 1000f;
        var direction = rotationDegrees < 0 ? 1 : -1;
        var torque = Abs(rotationDegrees) * torqueByDegree;
        ApplyTorque(torque * direction);
    }

    private void FollowPlayer()
    {
        var player = Player.FindPlayer();
        if (player != null)
        {
            _followPoint = new Vector2(player.GlobalPosition.X + _followXPositionDelta, _followHeight);
        }

        if (!_followPoint.HasValue)
        {
            _followPoint = new Vector2(ShapeGame.Center.X, _followHeight);
        }

        var direction = GlobalPosition.DirectionTo(_followPoint.Value);
        var distance = GlobalPosition.DistanceTo(_followPoint.Value);

        ApplyCentralForce(direction * distance * _followSpeed);
    }

    public override void _Process(double delta)
    {
        base._Process(delta);

        if (HealthController.IsDestroyed())
        {
            return;
        }

        if (_state == State.Idle)
        {
            ProcessIdle(delta);
        }
        else if (_state == State.ChargingAttack)
        {
            ProcessChargeAttack(delta);
        } else if (_state == State.Attacking)
        {
            ProcessAttack(delta);
        }
    }

    public override Color GetColor() => ColorScheme.Purple;

    public override float GetCrystalsToDrop()
    {
        return 1;
    }

    private void SetIdle()
    {
        _fireTimer = _fireDelay.Random();
        _state = State.Idle;
    }

    private void ProcessIdle(double delta)
    {
        _fireTimer -= delta;

        if (_fireTimer <= 0)
        {
            ChargeAttack();
        }
    }

    private void ChargeAttack()
    {
        _nextProjectileChargeTime = 0;
        _state = State.ChargingAttack;
    }

    private const float ProjectileChargeDelay = 0.15f;

    private double _nextProjectileChargeTime;

    private void ProcessChargeAttack(double delta)
    {
        _nextProjectileChargeTime -= delta;

        if (_nextProjectileChargeTime <= 0)
        {
            ChargeProjectileOrAttack();
        }
    }

    private void ChargeProjectileOrAttack()
    {
        var availableProjectileSpawns = _projectileSpawns.Where(spawn => spawn.ProjectilePreview == null).ToList();

        if (availableProjectileSpawns.Count == 0)
        {
            Attack();
            return;
        }

        var randomSpawn = availableProjectileSpawns.GetRandom();
        var projectilePreview = EnemyRectangleProjectilePreview.Create(this);
        randomSpawn.Node.AddChild(projectilePreview);
        randomSpawn.ProjectilePreview = projectilePreview;

        var totalSpawns = _projectileSpawns.Count;
        var pitch = 1 + (totalSpawns - availableProjectileSpawns.Count) * PitchPerProjectileSpawn;
        var sound = SoundManager.Instance.PlayPositionalSound(projectilePreview, _chargeSound);
        sound.PitchScale = RandomUtils.DeltaRange(pitch, 0.05f);

        _nextProjectileChargeTime = ProjectileChargeDelay;
    }

    private double _nextProjectileLaunchTime;

    private void Attack()
    {
        _nextProjectileLaunchTime = ProjectileChargeTime;
        _state = State.Attacking;
    }

    private void ProcessAttack(double delta)
    {
        _nextProjectileLaunchTime -= delta;

        if (_nextProjectileLaunchTime <= 0)
        {
            LaunchProjectile();
        }
    }

    private void LaunchProjectile()
    {
        var availableProjectileSpawns = _projectileSpawns.Where(spawn => spawn.ProjectilePreview != null).ToList();

        if (availableProjectileSpawns.Count == 0)
        {
            SetIdle();
            return;
        }

        var randomSpawn = availableProjectileSpawns.GetRandom();
        var projectile = randomSpawn.ProjectilePreview!;
        projectile.Launch();
        randomSpawn.ProjectilePreview = null;

        const float midImpulseStrength = 100f;
        const float impulseStrengthDelta = 50f;
        var impulseStrength = RandomUtils.DeltaRange(midImpulseStrength, impulseStrengthDelta);
        var impulse = Vector2.FromAngle(Rotation - Pi / 2) * impulseStrength;
        ApplyImpulse(impulse, randomSpawn.Node.Position);

        var pitch = 1 + availableProjectileSpawns.Count * PitchPerProjectileSpawn;
        var sound = SoundManager.Instance.PlayPositionalSound(projectile, _launchSound);
        sound.PitchScale = RandomUtils.DeltaRange(pitch, 0.05f);

        _nextProjectileLaunchTime = _projectileLaunchDelay.Random();
    }

    private class ProjectileSpawn(Node2D node)
    {
        public Node2D Node { get; } = node;
        public EnemyRectangleProjectilePreview? ProjectilePreview { get; set; }
    }

    private enum State
    {
        Idle,
        ChargingAttack,
        Attacking
    }
}