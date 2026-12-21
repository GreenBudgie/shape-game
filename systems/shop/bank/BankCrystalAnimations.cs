public static class BankCrystalAnimations
{
    
    public const float TweenDuration = 0.25f;

    public static Tween AnimateAppear(Node2D node, Sprite2D sprite, bool animateToPlayer)
    {
        sprite.Scale = new Vector2(2, 2);
        
        node.Modulate = node.Modulate.AsTransparent();

        var tween = node.CreateTween().SetEase(Tween.EaseType.Out).SetTrans(Tween.TransitionType.Quad).SetParallel();
        tween.FadeIn(node, TweenDuration);
        tween.TweenScaleReset(sprite, TweenDuration);
                
        var player = Player.FindPlayer();
        if (!animateToPlayer || player == null)
        {
            return tween;
        }
        
        sprite.GlobalPosition = player.GlobalPosition;
        tween.TweenPosition(sprite, Vector2.Zero, TweenDuration);

        return tween;
    }

    public static Tween AnimateTake(Tween? tween, Node2D node, Sprite2D sprite, bool animateToPlayer)
    {
        tween?.Kill();
        tween = node.CreateTween().SetEase(Tween.EaseType.Out).SetTrans(Tween.TransitionType.Quad).SetParallel();
        tween.FadeOut(node, TweenDuration);
        tween.TweenScale(sprite, 2, TweenDuration);
        
        var player = Player.FindPlayer();
        if (animateToPlayer && player != null)
        {
            tween.TweenGlobalPosition(sprite, player.GlobalPosition, TweenDuration);
        }

        tween.Finished += node.QueueFree;
        
        return tween;
    }
    
}