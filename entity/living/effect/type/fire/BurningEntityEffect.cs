public partial class BurningEntityEffect(Entity owner, float duration) : EntityEffect(owner, duration)
{

    private static readonly AudioStream CatchFireSound = GD.Load<AudioStream>("uid://dhvrw7t1tiqij");

    public const float BaseFireDamage = 1f;
    public const float BaseFireTickDelay = 1f;
    public const float BaseFireDuration = 5f;
    
    public override EntityEffectType Type => EntityEffectTypeRegistry.Burning;
    
    public float FireDamage { get; set; } = BaseFireDamage; 
    public float FireTickDelay { get; set; } = BaseFireTickDelay; 

    private FireDisplay _fireDisplay = null!;
    private double _burnTimer;

    protected override void OnAttach()
    {
        _fireDisplay = FireDisplay.Attach(OwnerEntity);
        
        SoundManager.Instance.PlayPositionalSound(owner, CatchFireSound).RandomizePitchOffset(0.1f);
    }

    protected override void OnUpdate(double delta)
    {
        _burnTimer += delta;
        if (_burnTimer >= FireTickDelay)
        {
            FireTick();
        }
    }

    private void FireTick()
    {
        _burnTimer = 0;
        OwnerEntity.HealthController.Damage(DamageSource.Fire, FireDamage);
    }

    protected override void OnRemove()
    {
        _fireDisplay.Stop();
        QueueFree();
    }
}