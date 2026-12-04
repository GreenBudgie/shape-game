using System.Collections.Generic;

public partial class PlayerInteractableManager : Node
{

    public static PlayerInteractableManager Instance { get; private set; } = null!;

    public PlayerInteractableManager()
    {
        Instance = this;
    }
    
    private readonly List<PlayerInteractable> _orderedInteractables = [];
    private PlayerInteractable? _selectedInteractable;
    
    public void RegisterInteractable(PlayerInteractable interactable)
    {
        _orderedInteractables.Insert(0, interactable);
    }

    public void OnInteractableRemoved(PlayerInteractable interactable)
    {
        _orderedInteractables.Remove(interactable);
        
        if (_selectedInteractable != interactable)
        {
            return;
        }
        
        _selectedInteractable = null;
        ReselectInteractable();
    }

    public void InteractableHovered(PlayerInteractable interactable)
    {
        ReselectInteractable();
    }
    
    public void InteractableUnhovered(PlayerInteractable interactable)
    {
        ReselectInteractable();
    }

    private void SelectInteractable(PlayerInteractable interactable)
    {
        if (_selectedInteractable == interactable)
        {
            return;
        }
        
        DeselectInteractable();
        _selectedInteractable = interactable;
        _selectedInteractable.IsSelected = true;
        interactable.OnSelect();
    }

    private void DeselectInteractable()
    {
        if (_selectedInteractable == null)
        {
            return;
        }
        
        _selectedInteractable.IsSelected = false;
        _selectedInteractable.OnDeselect();
        _selectedInteractable = null;
    }

    private void ReselectInteractable()
    {
        foreach (var interactable in _orderedInteractables)
        {
            if (interactable.IsHovered)
            {
                SelectInteractable(interactable);
                return;
            }
        }

        DeselectInteractable();
    }
    
}