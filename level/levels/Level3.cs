using System.Collections.Generic;

public class Level3 : Level
{
    public override int Number => 3;

    public override FloatRange PolysteroidTimeToSpawn => new(10f, 15f);

    public override List<LevelPhase> Phases =>
    [

        new()
        {
            Repetitions = 4,
            EnemySpawnDelay = 5,
            EnemyBatchSize = 2,
            EnemyTypeDistributions =
            [
                new EnemyTypeDistribution(EnemyTypeRegistry.Square),
                new EnemyTypeDistribution(EnemyTypeRegistry.Rhombus)
            ]
        },
        
    ];
}