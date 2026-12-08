using System.Collections.Generic;

public class Level7 : Level
{
    public override int Number => 7;

    public override FloatRange PolysteroidTimeToSpawn => new(10f, 15f);

    public override List<LevelPhase> Phases =>
    [

        new()
        {
            Repetitions = 4,
            EnemySpawnDelay = 8,
            EnemyBatchSize = 2,
            EnemyTypeDistributions =
            [
                new EnemyTypeDistribution(EnemyTypeRegistry.Trapezoid),
                new EnemyTypeDistribution(EnemyTypeRegistry.Rectangle),
            ]
        },
        
    ];
}