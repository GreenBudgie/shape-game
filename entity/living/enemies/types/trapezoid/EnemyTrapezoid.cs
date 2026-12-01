using System;

public partial class EnemyTrapezoid : Enemy
{

    private const float SideDistance = 800f; 
    private const float MinToFloor = 200f; 
    
    private readonly float _distanceFromEdge = RandomUtils.Range(150, 300);
    private readonly float _distanceFromPlayerY = RandomUtils.Range(-50, 50);
    private readonly Side _preferredSide = Enum.GetValues<Side>().GetRandom();
    private readonly float _followSpeed = RandomUtils.Range(3, 4);
    
    protected override void Setup()
    {
        base.Setup();

        HealthController.MaxHealth = 20;
    }
    
    public override void _PhysicsProcess(double delta)
    {
        base._PhysicsProcess(delta);

        if (!IsActive)
        {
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
        var preferredAngleDegrees = GlobalPosition.AngleToPoint(playerPosition);
        
        const float noTorqueThresholdDegrees = 2f;
        var remainingDegrees = RadToDeg(AngleDifference(Rotation, preferredAngleDegrees));
        if (Abs(remainingDegrees) < noTorqueThresholdDegrees)
        {
            return;
        }

        const float torqueByDegree = 500f;
        var torque = remainingDegrees * torqueByDegree;
        ApplyTorque(torque);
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
