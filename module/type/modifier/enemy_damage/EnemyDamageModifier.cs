using System.Collections.Generic;

public class EnemyDamageModifier(float additionalDamagePercent) : ISpawnableModifier
{
    public List<SpawnableStatType> GetStats()
    {
        if (additionalDamagePercent == 0)
        {
            return [];
        }

        return [new DamageStatType { ValuePercent = additionalDamagePercent }];
    }

    public void Modify(SpawnableContext context)
    {
    }
}