using System.Collections.Generic;

public partial class Bank : PlayerInteractable
{

    private const int MaxInvestTicks = 10;
    private const float FullInvestTime = 2;

    private static readonly PackedScene Scene = GD.Load<PackedScene>("uid://domwef86u4mlg");

    public static Bank Create()
    {
        var node = Scene.Instantiate<Bank>();
        return node;
    }

    private static readonly List<InvestTiming> Timings = [];

    static Bank()
    {
        for (var i = 0; i < MaxInvestTicks; i++)
        {
            var x = MaxInvestTicks - i - 1;
            var time = Sqrt(i) / (3f / FullInvestTime);
            var percent = 1 / Pow(1.5f, x);
            
            Timings.Add(new InvestTiming(time, percent));
        }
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

    private record struct InvestTiming(float Time, float Percent);

}