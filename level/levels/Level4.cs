using System.Collections.Generic;

public class Level4 : Level
{
    public override int Number => 4;

    public override FloatRange PolysteroidTimeToSpawn => new(10f, 15f);

    public override List<LevelPhase> Phases =>
    [

        new()
        {
            EnemyTypeDistributions =
            [
                new EnemyTypeDistribution(EnemyTypeRegistry.Rectangle),
            ]
        },
        
        new()
        {
            Repetitions = 2,
            EnemySpawnDelay = 8,
            EnemyBatchSize = 2,
            EnemyTypeDistributions =
            [
                new EnemyTypeDistribution(EnemyTypeRegistry.Rectangle),
            ]
        },
        
        new()
        {
            Repetitions = 3,
            EnemySpawnDelay = 7,
            EnemyBatchSize = 2,
            EnemyTypeDistributions =
            [
                new EnemyTypeDistribution(EnemyTypeRegistry.Rectangle),
                new EnemyTypeDistribution(EnemyTypeRegistry.Square),
                new EnemyTypeDistribution(EnemyTypeRegistry.Rhombus),
            ]
        },
        
    ];
}