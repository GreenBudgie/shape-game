using System.Collections.Generic;

public class Level8 : Level
{
    public override int Number => 8;

    public override FloatRange PolysteroidTimeToSpawn => new(10f, 15f);

    public override List<LevelPhase> Phases =>
    [

        new()
        {
            Repetitions = 4,
            EnemySpawnDelay = 7,
            EnemyBatchSize = 3,
            EnemyTypeDistributions =
            [
                new EnemyTypeDistribution(EnemyTypeRegistry.Trapezoid) { Weight = 2 },
                new EnemyTypeDistribution(EnemyTypeRegistry.Rectangle) { Weight = 2 },
                new EnemyTypeDistribution(EnemyTypeRegistry.Rhombus),
                new EnemyTypeDistribution(EnemyTypeRegistry.Square),
            ]
        },
        
    ];
}