public static class TimerUtils
{

    public static Timer StartTimer(this Node node, float time)
    {
        var timer = new Timer();
        timer.WaitTime = time;
        timer.Autostart = true;
        node.AddChild(timer);
        return timer;
    }
    
}