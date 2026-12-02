public partial class Environment : Node2D
{

    public static Environment Instance { get; private set; } = null!;

    public LevelBoundary Walls { get; private set; } = null!;
    public LevelBoundary Floor { get; private set; } = null!;
    public LevelBoundary Ceiling { get; private set; } = null!;

    public Environment()
    {
        Instance = this;
    }

    public override void _Ready()
    {
        Walls = GetNode<LevelBoundary>("LevelWalls");
        Floor = GetNode<LevelBoundary>("LevelFloor");
        Ceiling = GetNode<LevelBoundary>("LevelCeiling");

        GamePhaseManager.Instance.PhaseChanged += OnPhaseChange;
        LevelManager.Instance.EnemiesStoppedSpawning += OnEnemiesStoppedSpawning;
    }

    private void OnEnemiesStoppedSpawning()
    {
        Ceiling.SetGlow(ColorScheme.Orange);
    }

    private void OnPhaseChange(GamePhase phase)
    {
        if (phase == GamePhase.Shop)
        {
            Walls.SetGlow(ColorScheme.Yellow);
            Ceiling.SetGlow(ColorScheme.LightGreen);
            Ceiling.DisableCollisions();
            return;
        }
        
        if (phase == GamePhase.Level)
        {
            Walls.SetGlow(ColorScheme.LightBlue);
            Ceiling.SetGlow(ColorScheme.Red, LevelBoundary.GlowStrength.Low);
            Ceiling.EnableCollisions();
            Floor.EnableCollisions();
        }

        if (phase == GamePhase.LevelPreparation)
        {
            Walls.SetGlow(ColorScheme.LightBlue);
            Ceiling.DisableGlow();
            Ceiling.EnableCollisions();
            Floor.DisableCollisions();
        }
    }

    private void OnPlayerLeftFloor()
    {
        Floor.EnableCollisions();
    }
}
