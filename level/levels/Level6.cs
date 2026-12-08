using System.Collections.Generic;

public class Level6 : Level
{
    public override int Number => 6;

    public override FloatRange PolysteroidTimeToSpawn => new(10f, 15f);

    public override List<LevelPhase> Phases =>
    [

        new()
        {
            EnemyTypeDistributions =
            [
                new EnemyTypeDistribution(EnemyTypeRegistry.Trapezoid),
            ]
        },
        
        new()
        {
            Repetitions = 3,
            EnemySpawnDelay = 8,
            EnemyBatchSize = 2,
            EnemyTypeDistributions =
            [
                new EnemyTypeDistribution(EnemyTypeRegistry.Trapezoid),
            ]
        },
        
    ];
}