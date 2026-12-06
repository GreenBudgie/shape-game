using System.Collections.Generic;

public partial class DoubleLinkModule : Module
{

    public override ModuleType Type => ModuleTypeRegistry.DoubleLink;

    public override List<SpawnableStat> GetStats() => [];

}
