using System.Collections.Generic;
using System.Linq;

public abstract partial class ModuleInventory : Control
{

    protected readonly Dictionary<HexCoordinates, InventorySlot> Slots = [];

    public abstract bool Accepts(ModuleType moduleType);
    
    public override void _Ready()
    {
        InventoryManager.Instance.InventoryOpened += ShowSlots;
        InventoryManager.Instance.InventoryClosed += HideSlots;
    }
    
    public List<InventoryModule> GetModules<T>() where T : ModuleType
    {
        return GetModules().Where(x => x.Module.Type is T).ToList();
    }

    public List<InventoryModule> GetModules()
    {
        return GetSlots().Select(x => x.Module).OfType<InventoryModule>().Distinct().ToList();
    }

    public bool TryInsertModule(InventoryModule inventoryModule)
    {
        foreach (var slot in GetSlots())
        {
            var inserted = inventoryModule.TryInsert(slot);
            if (inserted)
            {
                return true;
            }
        }

        return false;
    }

    public InventorySlot? TryGetSlot(HexCoordinates coordinates)
    {
        return Slots.GetValueOrDefault(coordinates);
    }

    public InventorySlot GetSlot(HexCoordinates coordinates)
    {
        return Slots[coordinates];
    }

    public List<InventorySlot> GetSlots()
    {
        return Slots.Values.ToList();
    }

    protected void ShowSlots()
    {
        foreach (var slot in GetSlots())
        {
            slot.ShowSlot();
        }
    }

    protected void HideSlots()
    {
        foreach (var slot in GetSlots())
        {
            slot.HideSlot();
        }
    }
}