using System.Collections.Generic;

public partial class PlayerInventory : ModuleInventory
{
    private static readonly List<HexCoordinates> SlotCoordinates =
    [
        HexCoordinates.Zero,
        HexCoordinates.TopLeft,
        HexCoordinates.TopRight,
        HexCoordinates.TopLeft + HexCoordinates.TopLeft,
        HexCoordinates.TopRight + HexCoordinates.TopRight,
        HexCoordinates.TopRight + HexCoordinates.TopLeft,
        HexCoordinates.TopLeft + HexCoordinates.TopLeft + HexCoordinates.TopRight,
        HexCoordinates.TopRight + HexCoordinates.TopRight + HexCoordinates.TopLeft,
        HexCoordinates.Top + HexCoordinates.Top,
    ];

    private static readonly Vector2 FirstSlotPosition = ShapeGame.WindowCenter - new Vector2(0, 300);

    public override void _Ready()
    {
        base._Ready();

        CreateSlots();
    }

    public override bool Accepts(ModuleType moduleType)
    {
        return moduleType.Relation.RelatesToPlayer();
    }

    private void CreateSlots()
    {
        foreach (var hex in SlotCoordinates)
        {
            var position = FirstSlotPosition + hex.ToPixel();

            var slot = InventorySlot.Create(this, hex);
            slot.GlobalPosition = position - slot.Size / 2;
            slot.Modulate = ColorScheme.LightBlueGreen.AsTransparent();
            AddChild(slot);
            Slots.Add(hex, slot);
        }

        HideSlots();
    }
}