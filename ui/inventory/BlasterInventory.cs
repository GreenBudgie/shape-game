public partial class BlasterInventory : ModuleInventory
{
    
    [Export] public bool IsLeft { get; private set; }
    
    public override bool Accepts(ModuleType moduleType)
    {
        return moduleType.Relation.RelatesToBlaster();
    }
    
    public override void _Ready()
    {
        base._Ready();
        
        var distanceFromCenter = ShapeGame.WindowCenter.X / 3;

        const float yDistance = 100;
        
        Vector2 centerSlotPosition;
        if (IsLeft)
        {
            centerSlotPosition = new Vector2(ShapeGame.WindowCenter.X - distanceFromCenter, ShapeGame.WindowCenter.Y + yDistance);
        }
        else
        {
            centerSlotPosition = new Vector2(ShapeGame.WindowCenter.X + distanceFromCenter, ShapeGame.WindowCenter.Y + yDistance);
        }

        CreateSlots(centerSlotPosition);
    }
    
    private void CreateSlots(Vector2 center)
    {
        const int radius = 3;

        var coordinates = HexCoordinates.Spiral(radius);
        foreach (var hex in coordinates)
        {
            var position = center + hex.ToPixel();
            
            var slot = InventorySlot.Create(this, hex);
            slot.GlobalPosition = position - slot.Size / 2;
            // if (hex.Length() == radius - 1)
            // {
            //     slot.SetDisabled(true);
            // }

            slot.Modulate = ColorScheme.LightBlue.AsTransparent();
            AddChild(slot);
            Slots.Add(hex, slot);
        }
        
        HideSlots();
    }
    
}