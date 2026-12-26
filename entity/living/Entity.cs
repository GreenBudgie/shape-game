public abstract partial class Entity : RigidBody2D, IAreaAware
{
    public HealthController HealthController { get; }
    public EntityEffectController EffectController { get; }
    public CollisionAreaSampler Area { get; }
    public CanvasGroup VisualEffectsGroup { get; private set; } = null!;
    public VisualEffects Effects { get; private set; } = null!;
    public Sprite2D Sprite { get; private set; } = null!;
    public bool IsRemoving { get; private set; }

    public Entity()
    {
        HealthController = new HealthController(this);
        EffectController = new EntityEffectController(this);
        Area = new CollisionAreaSampler(this);
    }

    public sealed override void _Ready()
    {
        EntityManager.Instance.RegisterEntity(this);
        
        VisualEffectsGroup = GetNode<CanvasGroup>("VisualEffectsGroup");
        Sprite = VisualEffectsGroup.GetNode<Sprite2D>("Sprite");
        Effects = VisualEffects.Attach(VisualEffectsGroup);
        Effects.PulseEnabled = true;
        Effects.GlowColor = GetColor();
        Setup();

        HealthController.DestroyAnimationFinished += QueueFree;
        AddChild(HealthController);
        AddChild(EffectController);

        HealthController.HealthChanged += OnHealthChange;
        HealthController.Destroyed += Destroy;
    }

    public sealed override void _ExitTree()
    {
        OnExitTree();
        
        if (IsRemoving)
        {
            return;
        }
        
        EntityManager.Instance.OnEntityRemoved(this);
    }

    public virtual void OnExitTree()
    {
    }

    public abstract Color GetColor();
    
    private void Destroy()
    {
        if (IsRemoving)
        {
            return;
        } 
        
        IsRemoving = true;
        CollisionLayer = 0;
        CollisionMask = 0;

        Callable.From(SpawnParticles).CallNextPhysicsFrame(GetTree());
        
        EntityManager.Instance.OnEntityRemoved(this);

        OnDestroy();
    }

    private void OnHealthChange(EntityHealthChangedEventData eventData)
    {
        EntityManager.Instance.OnEntityHealthChanged(this, eventData);
    }

    public virtual void OnDestroy()
    {
    }
    
    private void SpawnParticles()
    {
        BurstParticleEffect.Create(GlobalPosition)
            .AreaShape(Area)
            .WithTexture(ParticleTextures.Square)
            .WithAmountPerPixel(0.15f)
            .Color(GetColor())
            .InheritVelocity(this)
            .VelocitySpreadFactor(0.08f)
            .MinVelocity(300f)
            .VelocityDelta(150f)
            .MaxVelocity(2000f)
            .Configure()
            .Spawn();
    }

    protected abstract void Setup();
}
