public partial class PlayerManager : Node
{

    public static PlayerManager Instance { get; private set; } = null!;
    
    [Signal]
    public delegate void RespawnedEventHandler();

    public PlayerManager()
    {
        Instance = this;
    }
    
}