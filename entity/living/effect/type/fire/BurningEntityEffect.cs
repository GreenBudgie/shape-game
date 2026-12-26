public partial class BurningEntityEffect(Entity owner, float duration) : EntityEffect(owner, duration)
{

    private static readonly AudioStream CatchFireSound = GD.Load<AudioStream>("uid://dhvrw7t1tiqij");

    private const float BurnDamage = 1f;
    private const float BurnDamageFrequencySec = 1f;
    
    public override EntityEffectType Type => EntityEffectTypeRegistry.Burning;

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
        if (_burnTimer >= BurnDamageFrequencySec)
        {
            FireTick();
        }
    }

    private void FireTick()
    {
        _burnTimer = 0;
        OwnerEntity.HealthController.Damage(DamageSource.Fire, BurnDamage);
    }

    protected override void OnRemove()
    {
        _fireDisplay.Stop();
        QueueFree();
    }
}