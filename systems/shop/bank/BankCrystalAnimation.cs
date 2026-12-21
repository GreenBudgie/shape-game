/// <summary>
/// Non-physical crystal animation to provide feedback when player deposits to or takes from the bank
/// </summary>
public partial class BankCrystalAnimation : Node2D
{

    private static readonly PackedScene Scene = GD.Load<PackedScene>("uid://c4jwikc6fnb0y");

    private BankCrystal _actualCrystal = null!;
    private bool _isDeposit;
    
    public static BankCrystalAnimation Create(BankCrystal actualCrystal, bool isDeposit)
    {
        var node = Scene.Instantiate<BankCrystalAnimation>();
        node._actualCrystal = actualCrystal;
        node._isDeposit = isDeposit;
        
        node.GlobalPosition = actualCrystal.GlobalPosition;
        node.Rotation = actualCrystal.Rotation;
        
        return node;
    }

    public override void _Ready()
    {
        var player = Player.FindPlayer();
        if (player == null)
        {
            QueueFree();
            return;
        }
        
        var sprite = GetNode<Sprite2D>("Sprite2D");

        if (_isDeposit)
        {
            var tween = BankCrystalAnimations.AnimateAppear(this, sprite, true);
            tween.SetParallel(false);
            tween.FadeOut(this, BankCrystalAnimations.TweenDuration / 2);
            tween.Finished += QueueFree;
        }
        else
        {
            BankCrystalAnimations.AnimateTake(null, this, sprite, true);
        }
    }
    
    public override void _Process(double delta)
    {
        if (!IsInstanceValid(_actualCrystal))
        {
            return;
        }
        
        GlobalPosition = _actualCrystal.GlobalPosition;
        Rotation = _actualCrystal.Rotation;
    }

}