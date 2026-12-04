using System;

public partial class PositionRetainer : Node
{

    private RigidBody2D _body = null!;
    
    public bool IsEnabled { get; set; } = true;
    public float Force { get; set; } = 0.1f;
    public Vector2 PositionToRetain { get; set; }
    public Strength RetainStrength { get; set; } = Strength.Linear;

    public static PositionRetainer Attach(RigidBody2D body)
    {
        var node = new PositionRetainer();
        node._body = body;
        node.PositionToRetain = body.GlobalPosition;
        body.AddChild(node);
        return node;
    }
    
    public override void _PhysicsProcess(double delta)
    {
        if (!IsEnabled)
        {
            return;
        }
        
        var direction = PositionToRetain - _body.GlobalPosition;
        var strength = RetainStrength switch
        {
            Strength.Constant => 1,
            Strength.Linear => _body.GlobalPosition.DistanceTo(PositionToRetain),
            Strength.Square => _body.GlobalPosition.DistanceSquaredTo(PositionToRetain),
            _ => throw new ArgumentOutOfRangeException()
        };

        _body.ApplyCentralForce(strength * Force * direction);
    }

    public enum Strength
    {
        
        /// <summary>
        /// Distance to PositionToRetain is not considered
        /// </summary>
        Constant,
        
        /// <summary>
        /// The further body is from retained position, the stronger it tries to go back (linear relation)
        /// </summary>
        Linear,
        
        /// <summary>
        /// The further body is from retained position, the stronger it tries to go back (square relation)
        /// </summary>
        Square
        
    }
}