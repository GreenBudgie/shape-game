using System;
using System.Collections.Generic;
using System.Linq;

public abstract partial class BasicRigidBodyProjectile : RigidBody2D, ISpawnable, IAreaAware
{
    [Export] private AudioStream _wallHitSound = null!;

    public event Action<EntityDamagedEvent>? EntityDamaged;
    public event Action? Removed;
    public SpawnableContext Context { get; set; } = null!;

    public CollisionAreaSampler Area { get; private set; } = null!;
    public VisualEffects Effects { get; private set; } = null!;

    public bool IsRemoving { get; private set; }

    protected int ObstaclesToPierce;

    private Area2D? _piercingDetectionArea;

    public virtual void Setup(SpawnableContext context)
    {
        Area = new CollisionAreaSampler(this);
    }

    public virtual void Prepare(SpawnableContext context)
    {
    }

    public virtual bool SupportsComponentType(ComponentType type)
    {
        return true;
    }

    public sealed override void _Ready()
    {
        SetupPiercing();
        BodyEntered += HandleBodyEntered;
        BodyExited += HandleBodyExited;

        AttachVisualEffects();
        
        if (Context.OriginalSource is not Player)
        {
            var pointer = new PointerArea(this)
            {
                PointerColor = ColorScheme.Red,
                ShowOnlyWhenMovingIn = true,
                ShowBelow = false
            };
            AddChild(pointer);

            Effects.GlowEnabled = true;
            Effects.GlowColor = ColorScheme.Red;
            Effects.GlowRadius = 24;
            Effects.GlowStrength = 1f;
        }
        
        OnReady();
    }

    protected virtual void AttachVisualEffects()
    {
        var canvasGroup = GetChildren().OfType<CanvasGroup>().SingleOrDefault();
        if (canvasGroup != null)
        {
            Effects = VisualEffects.Attach(canvasGroup);
            return;
        }
        
        var sprite = GetChildren().OfType<Sprite2D>().Single();
        Effects = VisualEffects.Attach(sprite);
    }

    /// <summary>
    /// Called after the projectile is set up. Use it instead of _Ready.
    /// </summary>
    protected virtual void OnReady()
    {
    }

    public sealed override void _Process(double delta)
    {
        OnProcess(delta);
    }

    /// <summary>
    /// Called every frame. Use it instead of _Process. Not called on the frame the projectile leaves
    /// the playable area and gets removed.
    /// </summary>
    protected virtual void OnProcess(double delta)
    {
    }

    public void Remove()
    {
        if (IsRemoving)
        {
            return;
        }
        
        IsRemoving = true;
        Removed?.Invoke();
        OnRemove();
    }

    public virtual void OnRemove()
    {
        QueueFree();   
    }

    protected void DissolveAndRemove(Sprite2D sprite, float duration = 0.5f)
    {
        Effects.DissolveEnabled = true;
        var tween = CreateTween();
        tween.TweenDissolveValue(Effects, 0f, duration);
        tween.Finished += QueueFree;
    }

    public virtual void PlayerShapeEntered(Player player)
    {
        HandleBodyEntered(player);
    }

    public void PlayerShapeExited(Player player)
    {
        HandleBodyExited(player);
    }

    private void OnLeavePierceableObject(CollisionObject2D collisionObject)
    {
        RemoveCollisionExceptionWith(collisionObject);
    }

    private void HandleBodyExited(Node body)
    {
        if (body is not CollisionObject2D collisionObject2D)
        {
            return;
        }

        if (!collisionObject2D.HasCollisionLayer(CollisionObjectUtils.PierceableLayers))
        {
            return;
        }

        OnLeavePierceableObject(collisionObject2D);
    }

    private void HandleBodyEntered(Node body)
    {
        if (body is not CollisionObject2D collisionObject2D)
        {
            return;
        }

        if (collisionObject2D.HasCollisionLayer(CollisionLayers.LevelOutsideBoundary))
        {
            QueueFree();
            return;
        }

        var isWall = collisionObject2D.HasCollisionLayer(CollisionLayers.LevelWalls, CollisionLayers.SemiSolids);
        if (isWall)
        {
            OnWallHit(collisionObject2D);
            return;
        }

        if (collisionObject2D is Entity entity)
        {
            var damage = Context.GetStat(StatTypeRegistry.Damage);
            entity.HealthController.Damage(DamageSource.Projectile, damage);
            var entityDamagedEvent = new EntityDamagedEvent(entity, damage);
            EntityDamaged?.Invoke(entityDamagedEvent);
        }

        if (ObstaclesToPierce <= 0)
        {
            Remove();
        }
    }

    /// <summary>
    /// What happens when a projectile hits a wall. By default, it just makes a sound
    /// </summary>
    protected virtual void OnWallHit(CollisionObject2D collisionObject)
    {
        const float minVelocityToMakeSound = 100f;
        if (LinearVelocity.Length() > minVelocityToMakeSound)
        {
            SoundManager.Instance.PlayPositionalSound(this, _wallHitSound).RandomizePitchOffset(0.1f);
        }
    }

    private readonly List<CollisionLayers> _initialPierceableLayerMasks = [];

    private void SetupPiercing()
    {
        ObstaclesToPierce = RoundToInt(Context.GetStat(StatTypeRegistry.Piercing));
        
        if (ObstaclesToPierce <= 0)
        {
            return;
        }

        if (this.HasCollisionLayer(CollisionLayers.PlayerProjectiles))
        {
            this.DisableCollisionLayer(CollisionLayers.PlayerProjectiles);
            this.EnableCollisionLayer(CollisionLayers.PiercingPlayerProjectiles);
        }
        
        if (this.HasCollisionLayer(CollisionLayers.EnemyProjectiles))
        {
            this.DisableCollisionLayer(CollisionLayers.EnemyProjectiles);
            this.EnableCollisionLayer(CollisionLayers.PiercingEnemyProjectiles);
        }

        foreach (var pierceableLayer in CollisionObjectUtils.PierceableLayers)
        {
            if (this.HasCollisionMask(pierceableLayer))
            {
                _initialPierceableLayerMasks.Add(pierceableLayer);
                this.DisableCollisionMask(pierceableLayer);
            }
        }
        
        _piercingDetectionArea = new Area2D();
        
        _piercingDetectionArea.CollisionLayer = 0;
        if (this.HasCollisionLayer(CollisionLayers.PlayerCollider))
        {
            _piercingDetectionArea.EnableCollisionLayer(CollisionLayers.PlayerCollider);
        }
        
        _piercingDetectionArea.CollisionMask = 0;
        var collisionPolygons = GetChildren().OfType<CollisionPolygon2D>();
        var collisionShapes = GetChildren().OfType<CollisionShape2D>();
        foreach (var collisionPolygon in collisionPolygons)
        {
            _piercingDetectionArea.AddChild(collisionPolygon.Duplicate());
        }

        foreach (var collisionShape in collisionShapes)
        {
            _piercingDetectionArea.AddChild(collisionShape.Duplicate());
        }

        _piercingDetectionArea.EnableCollisionMasks(_initialPierceableLayerMasks);
        _piercingDetectionArea.BodyEntered += HandlePiercingDetectionAreaCollision;
        _piercingDetectionArea.BodyExited += HandlePiercingDetectionAreaBodyExited;

        AddChild(_piercingDetectionArea);
    }

    private void StopPiercing()
    {
        if (this.HasCollisionLayer(CollisionLayers.PiercingPlayerProjectiles))
        {
            this.DisableCollisionLayer(CollisionLayers.PiercingPlayerProjectiles);
            this.EnableCollisionLayer(CollisionLayers.PlayerProjectiles);
        }
        
        if (this.HasCollisionLayer(CollisionLayers.PiercingEnemyProjectiles))
        {
            this.DisableCollisionLayer(CollisionLayers.PiercingEnemyProjectiles);
            this.EnableCollisionLayer(CollisionLayers.EnemyProjectiles);
        }

        this.EnableCollisionMasks(_initialPierceableLayerMasks);
    }

    private void HandlePiercingDetectionAreaCollision(Node body)
    {
        if (ObstaclesToPierce <= 0)
        {
            return;
        }

        if (body is not CollisionObject2D collisionObject2D || !IsInstanceValid(collisionObject2D))
        {
            return;
        }

        if (!collisionObject2D.HasCollisionLayer(CollisionObjectUtils.PierceableLayers))
        {
            return;
        }

        if (collisionObject2D is Entity entity)
        {
            entity.HealthController.Damage(DamageSource.Projectile, Context.GetStat(StatTypeRegistry.Damage));
        }

        OnWallHit(collisionObject2D);
        AddCollisionExceptionWith(collisionObject2D);

        var callable = Callable.From(() => HandlePiercingDetectionAreaBodyExited(collisionObject2D));
        collisionObject2D.Connect(Godot.Node.SignalName.TreeExiting, callable);
        Connect(
            Godot.Node.SignalName.TreeExiting,
            Callable.From(() =>
            {
                if (!IsInstanceValid(collisionObject2D))
                {
                    return;
                }

                collisionObject2D.Disconnect(Godot.Node.SignalName.TreeExiting, callable);
            })
        );

        ObstaclesToPierce--;
        if (ObstaclesToPierce == 0)
        {
            StopPiercing();
        }
    }

    private void HandlePiercingDetectionAreaBodyExited(Node body)
    {
        if (body is not CollisionObject2D collisionObject2D || !IsInstanceValid(collisionObject2D))
        {
            return;
        }

        if (!collisionObject2D.HasCollisionLayer(CollisionObjectUtils.PierceableLayers))
        {
            return;
        }

        if (!GetCollisionExceptions().Contains(collisionObject2D))
        {
            return;
        }

        RemoveCollisionExceptionWith(collisionObject2D);
        if (GetCollisionExceptions().Count != 0 || ObstaclesToPierce > 0)
        {
            return;
        }

        _piercingDetectionArea?.QueueFree();
        _piercingDetectionArea = null;
    }
}