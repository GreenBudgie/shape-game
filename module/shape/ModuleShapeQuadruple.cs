using System.Collections.Generic;

public class ModuleShapeQuadruple : ModuleShape
{
    private const string OutlineTexturePath = "uid://cex1sm7f8vbbt";
    private const string FillTexturePath = "uid://jrwixgsyv8mi";

    public override Texture2D OutlineTexture => GD.Load<Texture2D>(OutlineTexturePath);
    public override Texture2D FillTexture => GD.Load<Texture2D>(FillTexturePath);

    public override List<HexCoordinates> Hexes => [
        HexCoordinates.Zero,
        HexCoordinates.Top,
        HexCoordinates.TopRight,
        HexCoordinates.Top + HexCoordinates.TopRight,
    ];
}