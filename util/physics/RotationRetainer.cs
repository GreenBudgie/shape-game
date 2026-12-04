using System;

public partial class RotationRetainer : Node
{

    private RigidBody2D _body = null!;
    
    public bool IsEnabled { get; set; } = true;
    public float Force { get; set; } = 1000;
    public float RotationToRetain { get; set; } = 0f;
    public float Threshold { get; set; } = 0f;

    public static RotationRetainer Attach(RigidBody2D body)
    {
        var node = new RotationRetainer();
        node._body = body;
        body.AddChild(node);
        return node;
    }
    
    public override void _PhysicsProcess(double delta)
    {
        if (!IsEnabled)
        {
            return;
        }
        
        var remainingDegrees = RadToDeg(AngleDifference(_body.Rotation, RotationToRetain));
        var actualThreshold = Max(Threshold, Epsilon);
        if (Abs(remainingDegrees) < actualThreshold)
        {
            return;
        }

        var torque = remainingDegrees * Force;
        _body.ApplyTorque(torque);
    }

}