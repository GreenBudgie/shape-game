using System;
using System.Collections.Generic;
using System.Linq;

public partial class InventoryManager : Control, IScreen
{

    public const float AnimationDuration = 0.15f;
    public const float SlotAnimationDuration = AnimationDuration;
    public const float SlotHideDelay = AnimationDuration / 2f;
    public const float ModuleShowDelay = AnimationDuration / 2f;
    public const float ModuleAnimationDuration = AnimationDuration;

    [Export] private AudioStream _openSound = null!;
    [Export] private AudioStream _closeSound = null!;
    
    [Signal]
    public delegate void InventoryOpenedEventHandler();

    [Signal]
    public delegate void InventoryClosedEventHandler();
    
    [Signal]
    public delegate void SlotsStateResetEventHandler();
    
    [Signal]
    public delegate void ModuleStartedFollowingCursorEventHandler(InventoryModule module);
    
    [Signal]
    public delegate void ModuleStoppedFollowingCursorEventHandler(InventoryModule module);
    
    [Signal]
    public delegate void ModuleRemovedEventHandler(InventoryModule module);

    public static InventoryManager Instance { get; private set; } = null!;

    public bool IsOpen { get; private set; } = true;
    public InventoryModule? DraggingModule { get; set; }

    public BlasterInventory LeftBlasterInventory { get; private set; } = null!;
    public BlasterInventory RightBlasterInventory { get; private set; } = null!;
    public PlayerInventory PlayerModuleInventory { get; private set; } = null!;

    private ColorRect _overlay = null!;
    
    private List<InventorySlot> _playerSlots = null!;
    private List<InventorySlot> _blasterSlots = null!;
    private List<ModuleInventory> _inventories = null!;
    private List<ModuleInventory> _blasterInventories = null!;
    
    private Tween? _alphaTween;

    public override void _EnterTree()
    {
        Instance = this;
    }

    public override void _Ready()
    {
        LeftBlasterInventory = GetNode<BlasterInventory>("LeftBlasterInventory");
        RightBlasterInventory = GetNode<BlasterInventory>("RightBlasterInventory");
        PlayerModuleInventory = GetNode<PlayerInventory>("PlayerModuleInventory");
        
        _blasterInventories =
        [
            LeftBlasterInventory,
            RightBlasterInventory
        ];
        _inventories =
        [
            LeftBlasterInventory,
            RightBlasterInventory,
            PlayerModuleInventory
        ];

        _playerSlots = PlayerModuleInventory.GetSlots();
        _blasterSlots = _blasterInventories.SelectMany(inventory => inventory.GetSlots()).ToList();

        _overlay = GetNode<ColorRect>("Overlay");
        
        Callable.From(PostSetup).CallDeferred();
        
        ScreenManager.Instance.RegisterScreen(this);
    }
    
    public List<InventoryModule> GetModules()
    {
        return _inventories.SelectMany(inventory => inventory.GetModules()).ToList();
    }

    public List<InventorySlot> GetPlayerSlots()
    {
        return _playerSlots;
    }
    
    public List<InventorySlot> GetBlasterSlots()
    {
        return _blasterSlots;
    }

    private void PostSetup()
    {
        AddModule(ModuleTypeRegistry.Fireball.CreateModule(), LeftBlasterInventory);
        AddModule(ModuleTypeRegistry.MiniSphere.CreateModule(), RightBlasterInventory);
        
        Close(playSound: false);
        Visible = false;
    }
    
    /// <summary>
    /// Adds module either directly to the inventory, if it has space, or opens the inventory while holding the module
    /// at cursor
    /// </summary>
    public void AddModuleDirectly(Module module)
    {
        var result = TryAddModule(module);
        if (result.Success)
        {
            return;
        }
        
        Open();
        result.InventoryModule.StartFollowingCursor(grabClosestHex: false);
    }
    
    /// <summary>
    /// Opens the inventory while holding the module at cursor
    /// </summary>
    public void PickUpModule(Module module)
    {
        AddModuleDirectly(module);
    }

    public InsertResult TryAddModule(Module module)
    {
        var inventoryModule = InventoryModule.Create(module);
        AddChild(inventoryModule);

        var acceptedInventories = _inventories.Where(inventory => inventory.Accepts(module.Type));
        foreach (var inventory in acceptedInventories)
        {
            var inserted = inventory.TryInsertModule(inventoryModule);
            if (inserted)
            {
                return new InsertResult(inventoryModule, true);
            }
        }

        return new InsertResult(inventoryModule, false);
    }

    public readonly record struct InsertResult(InventoryModule InventoryModule, bool Success);

    private void AddModule(Module module, ModuleInventory inventory)
    {
        var inventoryModule = InventoryModule.Create(module);
        AddChild(inventoryModule);
        var inserted = inventory.TryInsertModule(inventoryModule);
        if (!inserted)
        {
            throw new ArgumentException($"No space for module {module.Type.Name}");
        }
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (!@event.IsActionPressed("inventory"))
        {
            return;
        }
        
        if (IsOpen)
        {
            Close();
        }
        else
        {
            Open();
        }
    }

    public void Open()
    {
        if (IsOpen)
        {
            return;
        }

        Input.MouseMode = Input.MouseModeEnum.Visible;
        Visible = true;
        MouseFilter = MouseFilterEnum.Stop;
        IsOpen = true;

        _alphaTween?.Kill();
        _alphaTween = _overlay.CreateTween();
        _alphaTween.FadeIn(_overlay, AnimationDuration);

        SoundManager.Instance.PlaySound(_openSound).RandomizePitchOffset(0.05f);
        EmitSignalInventoryOpened();
    }

    private void Close(bool playSound = true)
    {
        if (!IsOpen)
        {
            return;
        }

        IsOpen = false;

        if (Visible)
        {
            _alphaTween?.Kill();
            _alphaTween = _overlay.CreateTween();
            _alphaTween.FadeOut(_overlay, duration: AnimationDuration);
            _alphaTween.Finished += FullyHide;
        }
        else
        {
            Modulate = Colors.Transparent;
        }

        if (playSound)
        {
            SoundManager.Instance.PlaySound(_closeSound).RandomizePitchOffset(0.05f);
        }

        EmitSignalInventoryClosed();
    }

    public void _OnInventorySlotInteraction(
        ModuleInventory inventory,
        InventorySlot slot,
        InputEventMouseButton inputEvent
    )
    {
    }

    private void FullyHide()
    {
        MouseFilter = MouseFilterEnum.Ignore;
    }

}