using System.Collections.Generic;

public class Level5 : Level
{
    public override int Number => 5;

    public override FloatRange PolysteroidTimeToSpawn => new(10f, 15f);

    public override List<LevelPhase> Phases =>
    [

        new()
        {
            Repetitions = 4,
            EnemySpawnDelay = 8,
            EnemyBatchSize = 3,
            EnemyTypeDistributions =
            [
                new EnemyTypeDistribution(EnemyTypeRegistry.Rectangle) { Weight = 2 },
                new EnemyTypeDistribution(EnemyTypeRegistry.Square),
                new EnemyTypeDistribution(EnemyTypeRegistry.Rhombus),
            ]
        },
        
    ];
}