using System;
using System.Linq;

/// <summary>
/// Represents an in-world interactable physics object that responds to player "use" input
/// </summary>
public abstract partial class PlayerInteractable : RigidBody2D
{

    public bool IsSelected { get; set; }
    public bool IsHovered { get; private set; }
    
    protected bool IsRemoving { get; set; }
    protected Area2D PlayerDetectionArea { get; private set; } = null!;

    /// <summary>
    /// Called when player presses "use" while hovering on top of interactable
    /// </summary>
    public abstract void OnUse();
    
    /// <summary>
    /// Called when player hovers over an interactable
    /// </summary>
    public abstract void OnSelect();
    
    /// <summary>
    /// Called when player moves away from an interactable after hovering over it
    /// </summary>
    public abstract void OnDeselect();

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

        PlayerDetectionArea = areas.Single();
        PlayerDetectionArea.BodyEntered += OnPlayerHovered;
        PlayerDetectionArea.BodyExited += OnPlayerUnhovered;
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
        
        if (!@event.IsActionPressed(InputConstants.Use))
        {
            return;
        }
        
        OnUse();
        GetViewport().SetInputAsHandled();
    }

    public void Remove()
    {
        if (IsRemoving)
        {
            return;
        }
        
        IsRemoving = true;
        PlayerInteractableManager.Instance.OnInteractableRemoved(this);
        OnRemove();
    }

    public virtual void OnRemove()
    {
        QueueFree();
    }

}
