public partial class Bank : PlayerInteractable
{

    private static readonly PackedScene Scene = GD.Load<PackedScene>("uid://domwef86u4mlg");

    public static Bank Create()
    {
        var node = Scene.Instantiate<Bank>();
        return node;
    }
  
    private Sprite2D _sprite = null!;

    public override void _Ready()
    {
        _sprite = GetNode<Sprite2D>("Sprite");
        
        base._Ready();
        
        Effects.GlowColor = ColorScheme.Yellow;

        Rotation = Pi / 4;
        
        PositionRetainer.IsEnabled = true;
        RotationRetainer.IsEnabled = true;
        RotationRetainer.RotationToRetain = Pi / 4;

        PlayAppearAnimation();
    }

    protected override Sprite2D GetMainSprite()
    {
        return _sprite;
    }

    protected override Node2D GetMainVisualNode()
    {
        return _sprite;
    }

    public override void OnUse()
    {
        var crystal = BankCrystal.Create();
        crystal.GlobalPosition = GlobalPosition;
        ShapeGame.Instance.AddChild(crystal);
    }

    public override void OnSelect()
    {
        PlaySelectAnimation();
    }

    public override void OnDeselect()
    {
        PlayDeselectAnimation();
    }
    
    public override void OnRemove()
    {
        PlayRemoveAnimationAndRemove();
    }

}