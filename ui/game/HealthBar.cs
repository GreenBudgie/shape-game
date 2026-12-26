public partial class HealthBar : TextureProgressBar
{
    
    private VisualEffects _effects = null!;
    
    public override void _Ready()
    {
        _effects = VisualEffects.Attach(GetNode<TextureRect>("Background"));
        _effects.BaseTint = TintUnder;
        _effects.GlowColor = ColorScheme.Red;
        _effects.PulseEnabled = true;
        
        ShapeGame.Instance.PostSetup += PostSetup;
        
        EntityManager.Instance.EntityHealthChanged += OnHealthChanged;
        EntityManager.Instance.EntityRemoved += OnEntityRemoved;
        PlayerManager.Instance.Respawned += UpdateHealth;
    }

    private void PostSetup()
    {
        UpdateHealth();   
    }
    
    private void OnHealthChanged(EntityHealthChangedEventData eventData)
    {
        if (eventData.Entity is Player)
        {
            UpdateHealth();
        }
    }

    private void OnEntityRemoved(Entity entity)
    {
        if (entity is Player)
        {
            UpdateHealth();
        }
    }

    private Tween? _animationTween;

    private void UpdateHealth()
    {
        var player = Player.FindPlayer();
        float health;
        if (player != null)
        {
            MaxValue = player.HealthController.MaxHealth;
            health = player.HealthController.Health;
        }
        else
        {
            MaxValue = 1;
            health = 0;
        }

        const float dangerThreshold = 0.5f;
        var rawRatio = (float)Clamp(MaxValue > 0 ? health / MaxValue : 0, 0, 1);
        var ratio = 1f - Clamp(rawRatio * (1 / dangerThreshold), 0, 1);
        
        _effects.GlowEnabled = ratio > 0f;
        _effects.GlowRadius = 40f * ratio;
        _effects.GlowStrength = 2f * ratio;
        _effects.PulseRadiusDelta = 20f * ratio;
        _effects.PulseStrengthDelta = ratio;
        _effects.PulsesPerSecond = 1f + ratio;
        
        const float startDuration = 0.1f;
        const float endDuration = 0.2f;

        _animationTween?.Kill();
        _animationTween = CreateTween().SetEase(Tween.EaseType.Out).SetTrans(Tween.TransitionType.Quad);
        _animationTween.TweenRangeValue(this, health, 0.25f);
        _animationTween.Parallel()
            .TweenOffsetScale(this, (float)GD.RandRange(1.04f, 1.08f), startDuration);
        _animationTween.Parallel()
            .TweenOffsetRotation(this, RandomUtils.RandomSignedDeltaRange(0.1f, 0.05f), startDuration);
        
        _animationTween.TweenOffsetScaleReset(this, endDuration);
        _animationTween.Parallel().TweenOffsetRotationReset(this, endDuration);
    }
}
