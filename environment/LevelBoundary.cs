using System.Collections.Immutable;
using System.Linq;

public partial class LevelBoundary : StaticBody2D
{

    private const float DefaultGlowStrength = 2;
    private const float TweenDuration = 0.25f;
    private const float GlowTweenDuration = 0.5f;

    public ImmutableList<RectGlow> Glows { get; private set; } = null!;

    private Tween? _glowColorTween;
    private Tween? _glowTween;
    private uint _initialCollisionLayer;
    
    public override void _Ready()
    {
        _initialCollisionLayer = CollisionLayer;
        
        Glows = GetChildren().OfType<RectGlow>().ToImmutableList();
    }
    
    public void DisableGlow()
    {
        _glowTween?.Kill();
        _glowTween = CreateTween().SetEase(Tween.EaseType.InOut).SetTrans(Tween.TransitionType.Quad);
        foreach (var glow in Glows)
        {
            _glowTween.TweenProperty(glow, RectGlow.StrengthProperty, 0, TweenDuration);
            _glowTween.TweenProperty(glow, RectGlow.RadiusProperty, 0, TweenDuration);
        }
    }

    public void SetGlow(Color color, GlowStrength strength = GlowStrength.Normal)
    {
        _glowTween?.Kill();
        _glowColorTween?.Kill();
        _glowTween = CreateTween().SetEase(Tween.EaseType.InOut).SetTrans(Tween.TransitionType.Quad);
        _glowColorTween = CreateTween().SetEase(Tween.EaseType.InOut).SetTrans(Tween.TransitionType.Quad);
        foreach (var glow in Glows)
        {
            if (glow.Strength <= 0 || glow.Radius <= 0 || glow.Color.A == 0)
            {
                glow.Color = color.AsTransparent();
            }
            
            _glowTween.TweenProperty(glow, RectGlow.StrengthProperty, DefaultGlowStrength, TweenDuration);
            _glowTween.TweenProperty(glow, RectGlow.RadiusProperty, (float)strength, TweenDuration);
            _glowColorTween.TweenProperty(glow, RectGlow.GlowColorProperty, color, GlowTweenDuration);
        }
    }

    public void DisableCollisions()
    {
        CollisionLayer = 0;
    }
    
    public void EnableCollisions()
    {
        CollisionLayer = _initialCollisionLayer;
    }

    public enum GlowStrength
    {
        Low = 64,
        Normal = 96,
        High = 128,
    }
    
}
