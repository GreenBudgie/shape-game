public partial class DropArea : TextureButton
{

    private static readonly AudioStream HoverUnhoverSound = GD.Load<AudioStream>("uid://jd0bq1448iwt"); 

    public static DropArea Instance { get; private set; } = null!;

    [Signal]
    public delegate void HoveredEventHandler();
    
    [Signal]
    public delegate void UnhoveredEventHandler();
    

    private VisualEffects _effects = null!;
    private Tween? _animationTween;
    
    public DropArea()
    {
        Instance = this;
    }
    
    public override void _Ready()
    {
        _effects = VisualEffects.Attach(this);
        _effects.GlowEnabled = true;
        _effects.GlowColor = ColorScheme.Red;
        _effects.GlowStrength = 1f;
        _effects.GlowRadius = 0f;

        Modulate = Colors.Transparent;
        OffsetTransformScale = new Vector2(0.75f, 0.75f);
        OffsetTransformRotation = RandomUtils.DeltaRange(0, 0.1f);
        DoHide();

        MouseEntered += OnMouseEnter;
        MouseExited += OnMouseExit;
        Pressed += OnPress;
        
        InventoryManager.Instance.Connect(
            InventoryManager.SignalName.ModuleStartedFollowingCursor,
            Callable.From((InventoryModule _) => DoShow())
        );
        InventoryManager.Instance.Connect(
            InventoryManager.SignalName.ModuleStoppedFollowingCursor,
            Callable.From((InventoryModule _) => DoHide())
        );
        InventoryManager.Instance.Connect(
            InventoryManager.SignalName.ModuleRemoved,
            Callable.From((InventoryModule _) => DoHide())
        );
    }

    private const float AnimationDuration = 0.2f;

    private void OnPress()
    {
        InventoryManager.Instance.DraggingModule?.Drop();
    }

    private void OnMouseEnter()
    {
        _animationTween?.Kill();

        _animationTween = CreateTween().SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.Out).SetParallel();
        _animationTween.TweenGlowRadius(_effects, 30, AnimationDuration);
        _animationTween.TweenOffsetScale(this, 1.1f, AnimationDuration);
        _animationTween.TweenOffsetRotation(this, RandomUtils.DeltaRange(0, 0.1f), AnimationDuration);

        var sound = SoundManager.Instance.PlaySound(HoverUnhoverSound);
        sound.PitchScale = RandomUtils.Range(1.2f, 1.3f);
        
        EmitSignalHovered();
    }
    
    private void OnMouseExit()
    {
        _animationTween?.Kill();

        _animationTween = CreateTween().SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.In).SetParallel();
        _animationTween.TweenGlowRadius(_effects, 0, AnimationDuration);
        _animationTween.TweenOffsetScaleReset(this, AnimationDuration);
        _animationTween.TweenOffsetRotationReset(this, AnimationDuration);
        
        var sound = SoundManager.Instance.PlaySound(HoverUnhoverSound);
        sound.PitchScale = RandomUtils.Range(0.8f, 0.9f);
        
        EmitSignalUnhovered();
    }

    private void DoShow()
    {
        MouseFilter = MouseFilterEnum.Stop;
        
        _animationTween?.Kill();

        _animationTween = CreateTween().SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.Out).SetParallel();
        _animationTween.FadeIn(this, AnimationDuration);
        _animationTween.TweenGlowRadius(_effects, 0, AnimationDuration);
        _animationTween.TweenOffsetScaleReset(this, AnimationDuration);
        _animationTween.TweenOffsetRotationReset(this, AnimationDuration);
    }
    
    private void DoHide()
    {
        MouseFilter = MouseFilterEnum.Ignore;
        
        _animationTween?.Kill();

        _animationTween = CreateTween().SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.In).SetParallel();
        _animationTween.FadeOut(this, AnimationDuration);
        _animationTween.TweenGlowRadius(_effects, 0, AnimationDuration);
        _animationTween.TweenOffsetScale(this, 0.75f, AnimationDuration);
        _animationTween.TweenOffsetRotation(this, RandomUtils.DeltaRange(0, 0.1f), AnimationDuration);
    }
}
