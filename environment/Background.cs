public partial class Background : CanvasLayer
{

    private const float ParallaxStartStopSpeed = 0.5f;
    private const float ParallaxScrollSpeed = 100f;

    public static Background Instance { get; private set; } = null!;

    public Background()
    {
        Instance = this;
    }
    
    private Parallax2D _parallax = null!;
    private Tween? _parallaxTween;

    public override void _Ready()
    {
        _parallax = GetNode<Parallax2D>("BackgroundParallax");
        GamePhaseManager.Instance.PhaseChanged += OnPhaseChange;
    }

    private void OnPhaseChange(GamePhase phase)
    {
        if (phase == GamePhase.Shop)
        {
            SlowBackgroundMovement();
        }
        
        if (phase == GamePhase.Level)
        {
            ResumeBackgroundMovement();
        }
    }

    public void SlowBackgroundMovement()
    {
        _parallaxTween?.Kill();
        _parallaxTween = CreateTween().SetEase(Tween.EaseType.Out).SetTrans(Tween.TransitionType.Quad);
        _parallaxTween.TweenParallaxAutoscroll(_parallax, new Vector2(0, ParallaxScrollSpeed / 2), ParallaxStartStopSpeed);
    }
    
    public void ResumeBackgroundMovement()
    {
        _parallaxTween?.Kill();
        _parallaxTween = CreateTween().SetEase(Tween.EaseType.In).SetTrans(Tween.TransitionType.Quad);
        _parallaxTween.TweenParallaxAutoscroll(_parallax, new Vector2(0, ParallaxScrollSpeed), ParallaxStartStopSpeed);
    }
}
