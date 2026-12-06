using System.Collections.Generic;

public partial class SingleLinkModule : Module
{

    public override ModuleType Type => ModuleTypeRegistry.Link;

    public override List<SpawnableStat> GetStats() => [];
    
}
