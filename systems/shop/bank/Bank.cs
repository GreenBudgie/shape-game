using System.Collections.Generic;

public partial class Bank : PlayerInteractable
{

    private const int MaxInvestTicks = 10;
    private const float FullInvestTime = 2;
    private const int MaxPhysicalCrystals = 20;

    private static readonly PackedScene Scene = GD.Load<PackedScene>("uid://domwef86u4mlg");
    private static readonly AudioStream DepositSound = GD.Load<AudioStream>("uid://b7dnlks4ugkp0");
    private static readonly AudioStream TakeSound = GD.Load<AudioStream>("uid://b17latfiqpcwq");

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
            var time = Sqrt(i) / (3f / FullInvestTime);
            var percent = 1 / Pow(1.5f, MaxInvestTicks - i - 1);
            
            Timings.Add(new InvestTiming(time, percent));
        }
    }
  
    private Sprite2D _sprite = null!;

    private List<BankCrystal> _crystals = [];
    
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
    
    private double _useTime = 0;
    private int _lastTimingIndex = -1;

    public override void OnUse()
    {
        _useTime = 0;
        _lastTimingIndex = -1;
    }

    public override void ProcessUse(double delta)
    {
        var timing = UpdateTimingAndGetNew(delta);
        if (!timing.HasValue)
        {
            return;
        }
        
        Take(timing.Value.Key, timing.Value.Value.Percent);
    }

    public override void OnStopUse()
    {
        _useTime = 0;
        _lastTimingIndex = -1;
    }
    
    public override void OnAltUse()
    {
        _useTime = 0;
        _lastTimingIndex = -1;
    }

    public override void ProcessAltUse(double delta)
    {
        var timing = UpdateTimingAndGetNew(delta);
        if (!timing.HasValue)
        {
            return;
        }
        
        Deposit(timing.Value.Key, timing.Value.Value.Percent);
    }

    private KeyValuePair<int, InvestTiming>? UpdateTimingAndGetNew(double delta)
    {
        _useTime += delta;
        var timingIndex = Timings.FindLastIndex(timing => timing.Time <= _useTime);
        if (timingIndex <= _lastTimingIndex)
        {
            return null;
        }

        _lastTimingIndex = timingIndex;
        return new KeyValuePair<int, InvestTiming>(timingIndex, Timings[timingIndex]);
    }

    public override void OnStopAltUse()
    {
        _useTime = 0;
        _lastTimingIndex = -1;
    }

    protected override bool AnimateScale => false;

    private void Deposit(int step, float percent)
    {
        var currentCrystals = CrystalManager.Instance.Crystals;
        if (currentCrystals <= 0)
        {
            return;
        }
        
        var crystalsToDeposit = Clamp(CeilToInt(currentCrystals * percent), 1, currentCrystals);
        if (crystalsToDeposit == 0)
        {
            return;
        }

        if (_crystals.Count < MaxPhysicalCrystals)
        {
            AddPhysicalCrystal();
        }

        CrystalManager.Instance.Crystals -= crystalsToDeposit;
        Shop.Instance.InvestedCrystals += crystalsToDeposit;

        const float pitchPerStep = 0.05f;
        
        var sound = SoundManager.Instance.PlaySound(DepositSound);
        sound.PitchScale = 1 + step * pitchPerStep;
        
        Shake(true);
    }
    
    private void Take(int step, float percent)
    {
        var crystalsInBank = Shop.Instance.InvestedCrystals;
        if (crystalsInBank <= 0)
        {
            return;
        }
        
        var crystalsToTake = Clamp(CeilToInt(crystalsInBank * percent), 1, crystalsInBank);
        if (crystalsToTake == 0)
        {
            return;
        }

        var randomCrystal = _crystals.GetRandomOrNull();
        if (randomCrystal != null)
        {
            randomCrystal.Remove();
            _crystals.Remove(randomCrystal);
        }

        Shop.Instance.InvestedCrystals -= crystalsToTake;
        CrystalManager.Instance.Crystals += crystalsToTake;

        const float pitchPerStep = 0.05f;
        
        var sound = SoundManager.Instance.PlaySound(TakeSound);
        sound.PitchScale = 1 + (MaxInvestTicks - step - 1) * pitchPerStep;
        
        Shake(true);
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
        
        foreach (var crystal in _crystals)
        {
            crystal.Remove();
        }
        _crystals.Clear();
    }

    private void AddPhysicalCrystal()
    {
        var crystal = BankCrystal.Create();
        crystal.GlobalPosition = GlobalPosition;
        ShapeGame.Instance.AddChild(crystal);
        _crystals.Add(crystal);
    }

    private record struct InvestTiming(float Time, float Percent);

}