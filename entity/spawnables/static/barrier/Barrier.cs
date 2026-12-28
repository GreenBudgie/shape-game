public partial class Barrier : RigidBody2D, ISpawnable
{
    private static readonly PackedScene Scene = GD.Load<PackedScene>("uid://cgm0yfj1g1own");

    private static readonly Vector2 LeftCornerPosition = new(-225, 0);
    private static readonly Vector2 RightCornerPosition = new(225, 0);

    [Export]
    private AudioStream _appearSound = null!;
    
    [Export]
    private AudioStream _disappearSound = null!;
    
    public SpawnableContext Context { get; set; } = null!;
    public bool IsRemoving { get; private set; }

    private Sprite2D _sprite = null!;
    private VisualEffects _effects = null!;
    private GpuParticles2D _particles = null!;

    public static Barrier Create()
    {
        return Scene.Instantiate<Barrier>();
    }

    public void Prepare(SpawnableContext context)
    {
        RotationDegrees = RandomUtils.DeltaRange(0, 15);
        
        _particles = GetNode<GpuParticles2D>("GPUParticles2D");
        _particles.Emitting = false;
        
        _sprite = GetNode<Sprite2D>("Sprite2D");
        _effects = VisualEffects.Attach(_sprite);
        _effects.MaskEnabled = true;
        _effects.MaskProgress = 0f;
        _effects.GlowEnabled = true;
        _effects.GlowColor = ColorScheme.LightBlueGreen;
        _effects.GlowStrength = 1f;
        _effects.GlowRadius = 30f;

        const float yOffset = 250f;
        GlobalPosition += new Vector2(0, -yOffset);
    }

    private uint _initialCollisionLayer;
    private uint _initialCollisionMask;
    
    public override void _Ready()
    {
        _initialCollisionLayer = CollisionLayer;
        _initialCollisionMask = CollisionMask;
        CollisionLayer = 0;
        CollisionMask = 0;
        
        _sprite.Scale = new Vector2(0, 1);

        var source = Context.Source;
        if (IsInstanceValid(source))
        {
            PlaySpawnBeamEffectForSource(source);
        }

        PlayAppearEffect();
        
        var positionRetainer = PositionRetainer.Attach(this);
        positionRetainer.Force = 0.1f;
        positionRetainer.PositionToRetain = GlobalPosition;
        positionRetainer.RetainStrength = PositionRetainer.Strength.Square;
        
        var rotationRetainer = RotationRetainer.Attach(this);
        rotationRetainer.Force = 100000f;
        rotationRetainer.Threshold = 0;
    }

    private Beam? _leftBeam;
    private Beam? _rightBeam;
    private float _animationProgress;

    public override void _Process(double delta)
    {
        UpdateBeams();
    }

    private void UpdateBeams()
    {
        if (_leftBeam == null || _rightBeam == null)
        {
            return;
        }

        var source = Context.Source;
        if (!IsInstanceValid(source))
        {
            return;
        }

        if (IsInstanceValid(_leftBeam))
        {
            UpdateBeamFromTo(_leftBeam, source.GlobalPosition, LeftCornerPosition);
        }

        if (IsInstanceValid(_rightBeam))
        {
            UpdateBeamFromTo(_rightBeam, source.GlobalPosition, RightCornerPosition);
        }
    }
    
    
    private void UpdateBeamFromTo(Beam beam, Vector2 from, Vector2 toPosition)
    {
        var globalPos = ToGlobal(toPosition * _animationProgress);
        beam.SetFromTo(from, globalPos);
        beam.FadeDistance = beam.Length * 0.2f;
    }

    private const float RemoveDuration = 0.25f;

    public void Remove()
    {
        if (IsRemoving)
        {
            return;
        }
        IsRemoving = true;
        
        SoundManager.Instance.PlayPositionalSound(this, _disappearSound)
            .RandomizePitchOffset(0.1f);

        CollisionLayer = 0;
        CollisionMask = 0;
        
        if (_particles.Emitting)
        {
            _particles.Reparent(ShapeGame.Instance);
            _particles.Emitting = false;
            GetTree().CreateTimer(_particles.Lifetime, processAlways: false).Timeout += _particles.QueueFree;
        }
        
        var tween = CreateTween()
            .SetParallel()
            .SetEase(Tween.EaseType.InOut)
            .SetTrans(Tween.TransitionType.Quad);
        tween.TweenMaskProgress(_effects, 0f, RemoveDuration);
        tween.TweenScale(_sprite, new Vector2(0, 1), RemoveDuration);

        tween.Finished += QueueFree;
        
        Context.NotifyRemoved();
    }

    private const float EffectStartupDuration = 0.15f;
    private const float EffectDuration = 0.3f;
    private const float EffectEndDuration = 0.15f;

    private void PlayAppearEffect()
    {
        SoundManager.Instance.PlayPositionalSound(this, _appearSound)
            .RandomizePitchOffset(0.1f);
        
        var tween = CreateTween()
            .SetParallel()
            .SetEase(Tween.EaseType.InOut)
            .SetTrans(Tween.TransitionType.Quad);
        tween.TweenMaskProgress(_effects, 1f, EffectDuration)
            .SetDelay(EffectStartupDuration);
        
        tween.TweenScaleReset(_sprite, EffectDuration)
            .SetDelay(EffectStartupDuration);
        
        tween.Finished += OnAppear;
    }

    private void OnAppear()
    {
        if (IsRemoving)
        {
            return;
        }

        _particles.Emitting = true;
        CollisionLayer = _initialCollisionLayer;
        CollisionMask = _initialCollisionMask;
    }

    private void PlaySpawnBeamEffectForSource(Node2D source)
    {
        _leftBeam = CreateAndAnimateBeam(source);
        _rightBeam = CreateAndAnimateBeam(source);

        var tween = CreateTween();
        tween.TweenMethod(
                Callable.From<float>(progress => _animationProgress = progress),
                0f,
                1f,
                EffectDuration
            )
            .SetDelay(EffectStartupDuration)
            .SetEase(Tween.EaseType.InOut)
            .SetTrans(Tween.TransitionType.Quad);
    }

    private Beam CreateAndAnimateBeam(Node2D source)
    {
        var beam = Beam.Create();
        UpdateBeamFromTo(beam, source.GlobalPosition, Vector2.Zero);
        beam.Energy = 0;
        beam.Progress = 0;
        beam.OutlineThickness = 100;
        beam.OutlineColor = ColorScheme.LightBlueGreen;
        beam.BeamColor = ColorScheme.LightBlueGreen.Lightened(0.5f);

        var tween = beam.CreateTween();
        tween.TweenProperty(beam, Beam.ProgressProperty, 1f, EffectStartupDuration)
            .SetEase(Tween.EaseType.Out)
            .SetTrans(Tween.TransitionType.Quad);
        tween.TweenProperty(beam, Beam.ProgressProperty, 0f, EffectEndDuration)
            .SetDelay(EffectDuration)
            .SetEase(Tween.EaseType.In)
            .SetTrans(Tween.TransitionType.Quad);
        tween.Finished += beam.QueueFree;
        ShapeGame.Instance.AddChild(beam);

        return beam;
    }
}
