public partial class EndLevelButton : Button
{
    public override void _Pressed()
    {
        EnemyManager.Instance.EnemiesDropCrystals = false;
        
        LevelManager.Instance.ForceEndLevel();
        foreach (var enemy in EnemyManager.Instance.GetAliveEnemies())
        {
            enemy.HealthController.Destroy();
        }
        
        foreach (var spawnable in SpawnableManager.Instance.GetSpawnables())
        {
            spawnable.Remove();
        }
        
        EnemyManager.Instance.EnemiesDropCrystals = true;
    }
}