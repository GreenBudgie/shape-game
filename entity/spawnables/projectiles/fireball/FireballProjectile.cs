public partial class FireballProjectile : BasicRigidBodyProjectile
{

    private static readonly PackedScene Scene = GD.Load<PackedScene>("uid://x7ehhywvpr1t");

    [Export]
    private AudioStream _shotSound = null!;
    
    public static FireballProjectile Create()
    {
        return Scene.Instantiate<FireballProjectile>();
    }

    protected override void OnReady()
    {
        SoundManager.Instance.PlayPositionalSound(this, _shotSound).RandomizePitchOffset(0.1f);
        
        Effects.GlowEnabled = true;
        Effects.GlowColor = ColorScheme.Orange;
        Effects.GlowRadius = 16f;
        Effects.GlowStrength = 1f;
    }

}