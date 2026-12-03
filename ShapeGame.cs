global using Godot;
global using static Godot.Mathf;
global using static GodotConstants;

public partial class ShapeGame : Node2D
{
    
    [Signal]
    public delegate void PostSetupEventHandler();
    
    public static readonly Vector2 WindowSize = new(3840, 2160);
    public static readonly Vector2 WindowCenter = WindowSize / 2;
    public static readonly Rect2 PlayableArea = new(0, 0, WindowSize.X, WindowSize.Y);
    public static readonly Vector2 Center = PlayableArea.GetCenter();
    public const float DistanceToOutsideBorder = 1024;
    
    public static ShapeGame Instance { get; private set; } = null!;

    public static long Frame = 0;

    public override void _EnterTree()
    {
        Instance = this;
        ResourcePreloader.PreloadStaticResources();
    }

    public override void _Ready()
    {
        // Engine.MaxFps = 60; 

        if (Debug.Enabled)
        {
            AddChild(new Debug());
        }

        EmitSignalPostSetup();
    }

    public override void _Process(double delta)
    {
        Frame++;
        ProcessFullscreenToggle();
    }

    public void Restart()
    {
        GetTree().ReloadCurrentScene();
    }
    
    private void ProcessFullscreenToggle()
    {
        if (!Input.IsActionJustPressed("fullscreen"))
        {
            return;
        }

        if (DisplayServer.WindowGetMode() != DisplayServer.WindowMode.ExclusiveFullscreen)
        {
            DisplayServer.WindowSetMode(DisplayServer.WindowMode.ExclusiveFullscreen);
        }
        else
        {
            DisplayServer.WindowSetMode(DisplayServer.WindowMode.Windowed);
        }
    }

}