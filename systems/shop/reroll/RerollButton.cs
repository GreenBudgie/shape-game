public partial class RerollButton : TextureButton
{
    public override void _UnhandledInput(InputEvent @event)
    {
        if (ScreenManager.Instance.IsAnyScreenOpen())
        {
            return;
        }

        if (!@event.IsActionPressed(InputConstants.Use))
        {
            return;
        }
        
        GetViewport().SetInputAsHandled();
    }
}
