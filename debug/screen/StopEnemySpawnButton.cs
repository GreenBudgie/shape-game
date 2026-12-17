public partial class StopEnemySpawnButton : Button
{
    public override void _Ready()
    {
        UpdateText();
    }

    public override void _Pressed()
    {
        LevelManager.Instance.ToggleEnemySpawning();
        UpdateText();
    }

    private void UpdateText()
    {
        if (LevelManager.Instance.SpawnEnemies)
        {
            Text = "Stop Enemy\nSpawn";
        }
        else
        {
            Text = "Start Enemy\nSpawn";
        }
    }
    
}
