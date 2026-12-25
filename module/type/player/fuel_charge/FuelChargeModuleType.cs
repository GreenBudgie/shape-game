using System.Collections.Generic;

public class FuelChargeModuleType : PlayerModuleType
{

    public override Texture2D Texture => GD.Load<Texture2D>("uid://c7451govsavro");

    public override ModuleShape Shape => ModuleShapeRegistry.Single;

    public override string Name => "Fuel Charge";

    public override DynamicString Description => "Burning enemies explode when destroyed";

    public override int Price => 15;

    public override Module CreateModule()
    {
        return new FuelChargeModule();
    }

}
