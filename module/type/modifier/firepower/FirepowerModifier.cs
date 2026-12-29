using System.Collections.Generic;

public class FirepowerModifier(float additionalDamagePercent) : ISpawnableModifier
{
    public List<SpawnableStat> GetStats()
    {
        if (additionalDamagePercent == 0)
        {
            return [];
        }

        return [new(StatTypeRegistry.Damage) { ValuePercent = additionalDamagePercent }];
    }

    public void Modify(SpawnableContext context)
    {
    }
}