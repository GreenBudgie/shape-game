public partial class InfoLabel : Label
{

    private const float TweenDuration = 0.2f;
    
    public static InfoLabel Instance { get; private set; } = null!;

    public InfoLabel()
    {
        Instance = this;
    }

    private Tween? _tween;
    
    public override void _Ready()
    {
        OffsetTransformScale = new Vector2(0, 1);
        Modulate = Colors.Transparent;
    }
    
    public void ChangeText(string text)
    {
        if (text.Length == 0)
        {
            ClearText();
            return;
        }
        
        Text = text;
        
        _tween?.Kill();
        _tween = CreateTween().SetEase(Tween.EaseType.Out).SetTrans(Tween.TransitionType.Quad).SetParallel();
        _tween.TweenOffsetScaleReset(this, TweenDuration);
        _tween.FadeIn(this, TweenDuration);
    }
    
    public void ClearText()
    {
        _tween?.Kill();
        _tween = CreateTween().SetEase(Tween.EaseType.In).SetTrans(Tween.TransitionType.Quad).SetParallel();
        _tween.TweenOffsetScale(this, new Vector2(0, 1), TweenDuration);
        _tween.FadeOut(this, TweenDuration);
        _tween.Finished += DoClearText;
    }

    private void DoClearText()
    {
        Text = string.Empty;
    }

    // For the future - dynamic animated text
    
    // private string _textToWrite = string.Empty;
    // private bool _isWritten = true;
    //
    // public override void _Process(double delta)
    // {
    //     if (_isWritten)
    //     {
    //         return;
    //     }
    //     
    //     var text = Text;
    //     var textLength = text.Length;
    //     if (textLength == 0)
    //     {
    //         var textToWriteLength = _textToWrite.Length;
    //         
    //         return;
    //     }
    //     
    //     
    // }
    //
    // public void ChangeText(string text)
    // {
    //     _textToWrite = text;
    //     _isWritten = false;
    // }
    //
    // public void ClearText()
    // {
    //     ChangeText(string.Empty);
    //     _isWritten = false;
    // }

}
