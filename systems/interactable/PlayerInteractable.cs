using System;
using System.Linq;

/// <summary>
/// Represents an in-world interactable physics object that responds to player "use" input
/// </summary>
public abstract partial class PlayerInteractable : RigidBody2D
{
    
    protected const float AnimationDuration = 0.15f;
    protected const float AlphaTweenDuration = 0.15f;
    
    private static readonly AudioStream HoverSound = GD.Load<AudioStream>("uid://dwa5hifbjtvf5");

    public bool IsSelected { get; set; }
    public bool IsHovered { get; private set; }
    
    protected bool IsRemoving { get; set; }
    protected Area2D PlayerDetectionArea { get; private set; } = null!;
    protected VisualEffects Effects = null!;
    protected Tween? AnimationTween;
    protected Tween? AlphaTween;
    protected PositionRetainer PositionRetainer = null!;
    protected RotationRetainer RotationRetainer = null!;

    protected bool IsProcessingUse { get; private set; }    
    protected bool IsProcessingAltUse { get; private set; }    

    /// <summary>
    /// Called when player presses "use" while hovering on top of interactable
    /// </summary>
    public abstract void OnUse();

    /// <summary>
    /// Continuously called while player is holding the "use" button on top of the interactable
    /// </summary>
    public virtual void ProcessUse(double delta)
    {
    }

    /// <summary>
    /// Called when player releases "use" while hovering on top of interactable, or flies away while holding use
    /// </summary>
    public virtual void OnStopUse()
    {
    }
    
    /// <summary>
    /// Called when player presses "alt use" while hovering on top of interactable
    /// </summary>
    public virtual void OnAltUse()
    {
    }
    
    /// <summary>
    /// Continuously called while player is holding the "alt use" button on top of the interactable
    /// </summary>
    public virtual void ProcessAltUse(double delta)
    {
    }
    
    /// <summary>
    /// Called when player releases "alt use" while hovering on top of interactable, or flies away while holding alt use
    /// </summary>
    public virtual void OnStopAltUse()
    {
    }
    
    /// <summary>
    /// Called when player hovers over an interactable
    /// </summary>
    public abstract void OnSelect();
    
    /// <summary>
    /// Called when player moves away from an interactable after hovering over it
    /// </summary>
    public abstract void OnDeselect();

    protected abstract Sprite2D GetMainSprite();
    
    protected abstract Node2D GetMainVisualNode();

    public override void _Ready()
    {
        var areas = GetChildren().OfType<Area2D>().ToList();
        if (areas.Count == 0)
        {
            throw new Exception("Interactable expects one player detection area as a child, but none present");
        }
        if (areas.Count > 1)
        {
            throw new Exception("Interactable expects exactly one player detection area as a child, but multiple present");
        }
        
        Effects = VisualEffects.Attach(GetMainSprite());
        Effects.GlowEnabled = true;
        Effects.GlowStrength = 1f;
        Effects.GlowRadius = 0f;

        PlayerDetectionArea = areas.Single();
        PlayerDetectionArea.BodyEntered += OnPlayerHovered;
        PlayerDetectionArea.BodyExited += OnPlayerUnhovered;
        
        PositionRetainer = PositionRetainer.Attach(this);
        PositionRetainer.IsEnabled = false;
        PositionRetainer.Force = 0.1f;
        PositionRetainer.RetainStrength = PositionRetainer.Strength.Square;
        
        RotationRetainer = RotationRetainer.Attach(this);
        RotationRetainer.IsEnabled = false;
        RotationRetainer.Force = 10000f;
        RotationRetainer.Threshold = 0;
    }

    public sealed override void _Process(double delta)
    {
        if (IsRemoving || !IsSelected)
        {
            return;
        } 
        
        if (IsProcessingUse)
        {
            ProcessUse(delta);
        }

        if (IsProcessingAltUse)
        {
            ProcessAltUse(delta);
        }
    }

    public sealed override void _PhysicsProcess(double delta)
    {
        if (IsRemoving || IsSelected)
        {
            return;
        }
        
        HandleMovement(delta);
    }

    private double _forceTime;
    private double _torqueTime;
    private Vector2 _force;
    private float _torque;
    private Vector2 _currentForce;
    private float _currentTorque;

    private void HandleMovement(double delta)
    {
        _forceTime -= delta;
        
        if (_forceTime <= 0)
        {
            ChangeForceMovement();
        }
        
        _torqueTime -= delta;
        
        if (_torqueTime <= 0)
        {
            ChangeTorqueMovement();
        }
        
        var weight = 1f - Exp(-4f * (float)delta);
        _currentForce = _currentForce.Lerp(_force, weight);
        _currentTorque = Lerp(_currentTorque, _torque, weight);

        ApplyForce(_currentForce);
        ApplyTorque(_currentTorque);
    }

    private void ChangeTorqueMovement()
    {
        _torqueTime = RandomUtils.Range(0.6f, 1.5f);
        _torque = RandomUtils.RandomSignedDeltaRange(5000, 1000);
    }
    
    private void ChangeForceMovement()
    {
        _forceTime = RandomUtils.Range(0.6f, 1.2f);
        _force = RandomUtils.RandomNormalizedVector() * RandomUtils.Range(40, 80);
    }

    public void Select()
    {
        IsSelected = true;
        SoundManager.Instance.PlaySound(HoverSound).RandomizePitchOffset(0.1f);
        OnSelect();
    }

    public void Deselect()
    {
        if (IsSelected)
        {
            if (IsProcessingUse)
            {
                OnStopUse();
            }

            if (IsProcessingAltUse)
            {
                OnStopAltUse();
            }
        }
        
        IsSelected = false;
        IsProcessingUse = false;
        IsProcessingAltUse = false;
        OnDeselect();
    }

    protected virtual bool AnimateScale => true;

    protected void PlaySelectAnimation()
    {
        AnimationTween?.Kill();
        AnimationTween = CreateTween().SetParallel().SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.Out);
        if (AnimateScale)
        {
            AnimationTween.TweenScale(GetMainVisualNode(), 1.1f, AnimationDuration);
        }

        AnimationTween.TweenGlowRadius(Effects, 60, AnimationDuration);
        
        var glowFadeInTweener = AnimationTween.TweenGlowFadeIn(Effects, AnimationDuration);
        if (AlphaTween != null && AlphaTween.IsRunning())
        {
            glowFadeInTweener.SetDelay(AlphaTweenDuration - AlphaTween.GetTotalElapsedTime());
        }
        
        Shake(true);
    }
    
    protected void PlayDeselectAnimation()
    {
        AnimationTween?.Kill();
        AnimationTween = CreateTween().SetParallel().SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.In);
        if (AnimateScale)
        {
            AnimationTween.TweenScaleReset(GetMainVisualNode(), AnimationDuration);
        }

        AnimationTween.TweenGlowRadius(Effects, 0, AnimationDuration);
        AnimationTween.TweenGlowFadeOut(Effects, AnimationDuration);
        
        Shake(false);
    }

    protected void PlayRemoveAnimationAndRemove()
    {
        AnimationTween?.Kill();
        AnimationTween = CreateTween().SetParallel().SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.Out);
        AnimationTween.TweenScale(GetMainVisualNode(), 1.2f, AnimationDuration);
        AnimationTween.TweenGlowRadius(Effects, 0, AnimationDuration / 4);
        AnimationTween.TweenGlowFadeOut(Effects, AnimationDuration / 4);
        
        AlphaTween?.Kill();
        AlphaTween = CreateTween().SetParallel().SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.Out);
        AlphaTween.FadeOut(this, AlphaTweenDuration);

        AlphaTween.Finished += QueueFree;
    }

    protected void PlayAppearAnimation()
    {
        if (IsRemoving)
        {
            return;
        }

        GetMainVisualNode().Scale = new Vector2(1.2f, 1.2f);
        Modulate = Modulate.AsTransparent();
    
        AnimationTween?.Kill();
        AnimationTween = CreateTween().SetParallel().SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.In);
        AnimationTween.TweenScaleReset(GetMainVisualNode(), AnimationDuration);
    
        AlphaTween?.Kill();
        AlphaTween = CreateTween().SetParallel().SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.In);
        AlphaTween.FadeIn(this, AlphaTweenDuration);
    }

    private void OnPlayerHovered(Node2D _)
    {
        if (IsRemoving)
        {
            return;
        }

        IsHovered = true;
        PlayerInteractableManager.Instance.InteractableHovered(this);
    }
    
    private void OnPlayerUnhovered(Node2D _)
    {
        if (IsRemoving)
        {
            return;
        }
        
        IsHovered = false;
        PlayerInteractableManager.Instance.InteractableUnhovered(this);
    }
    
    public override void _UnhandledInput(InputEvent @event)
    {
        if (IsRemoving)
        {
            return;
        }
        
        if (ScreenManager.Instance.IsAnyScreenOpen())
        {
            return;
        }
        
        if (!IsSelected)
        {
            return;
        }

        if (!IsProcessingAltUse && @event.IsActionPressed(InputConstants.Use))
        {
            IsProcessingUse = true;
            OnUse();
            GetViewport().SetInputAsHandled();
            return;
        }
        
        if (IsProcessingUse && @event.IsActionReleased(InputConstants.Use))
        {
            IsProcessingUse = false;
            OnStopUse();
            return;
        }
        
        if (!IsProcessingUse && @event.IsActionPressed(InputConstants.AltUse))
        {
            IsProcessingAltUse = true;
            OnAltUse();
            GetViewport().SetInputAsHandled();
            return;
        }
        
        if (IsProcessingAltUse && @event.IsActionReleased(InputConstants.AltUse))
        {
            IsProcessingAltUse = false;
            OnStopAltUse();
        }
    }

    public void Remove()
    {
        if (IsRemoving)
        {
            return;
        }

        IsProcessingUse = false;
        IsProcessingAltUse = false;
        
        IsRemoving = true;
        PlayerInteractableManager.Instance.OnInteractableRemoved(this);
        OnRemove();
    }

    public virtual void OnRemove()
    {
        QueueFree();
    }
    
    protected virtual void Shake(bool inwards)
    {
        ApplyTorqueImpulse(RandomUtils.RandomSignedDeltaRange(5000, 1000));
        
        var player = Player.FindPlayer();
        if (player == null)
        {
            ApplyCentralImpulse(RandomUtils.RandomNormalizedVector() * RandomUtils.Range(100, 200));
            return;
        }
        
        var sign = inwards ? 1 : -1;
        var vectorToPlayer = GlobalPosition.DirectionTo(player.GlobalPosition);
        ApplyCentralImpulse(sign * vectorToPlayer * RandomUtils.Range(100, 200));
    }

}
