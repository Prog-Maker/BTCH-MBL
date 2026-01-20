using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;

public static partial class UIAnimator
{
    #region Tweens

    #region MoveTween, MoveLoopTween, MovePunchTween, MoveStateTween

    public static Tween MoveTween(RectTransform target, UIAnimation animation, Vector3 startValue, Vector3 endValue)
    {
        target.anchoredPosition3D = startValue;
        Tweener tween = target.DOAnchorPos3D(endValue, animation.Move.Duration)
                              .SetDelay(animation.Move.StartDelay)
                              .SetUpdate(UISettings.IGNORE_UNITY_TIMESCALE)
                              .SetSpeedBased(UISettings.SPEED_BASED_ANIMATIONS);
        tween.SetEase(animation.Move);
        return tween;
    }

    public static Vector3 MoveLoopPositionA(UIAnimation animation, Vector3 startValue)
    {
        return startValue - animation.Move.By;
    }

    public static Vector3 MoveLoopPositionB(UIAnimation animation, Vector3 startValue)
    {
        return startValue + animation.Move.By;
    }

    public static Tween MoveLoopTween(RectTransform target, UIAnimation animation, Vector3 startValue)
    {
        Tween loopTween = target.DOAnchorPos(MoveLoopPositionB(animation, startValue), animation.Move.Duration)
                                .SetUpdate(UISettings.IGNORE_UNITY_TIMESCALE)
                                .SetSpeedBased(UISettings.SPEED_BASED_ANIMATIONS)
                                .SetLoops(animation.Move.NumberOfLoops, animation.Move.LoopType);
        loopTween.SetEase(animation.Move);
        return loopTween;
    }

    public static Tween MovePunchTween(RectTransform target, UIAnimation animation)
    {
        return target.DOPunchAnchorPos(animation.Move.By, animation.Move.Duration, animation.Move.Vibrato, animation.Move.Elasticity)
                     .SetDelay(animation.Move.StartDelay)
                     .SetUpdate(UISettings.IGNORE_UNITY_TIMESCALE)
                     .SetSpeedBased(UISettings.SPEED_BASED_ANIMATIONS);
    }

    public static Tween MoveStateTween(RectTransform target, UIAnimation animation, Vector3 startValue)
    {
        Tween tween = target.DOAnchorPos(startValue + animation.Move.By, animation.Move.Duration)
                            .SetDelay(animation.Move.StartDelay)
                            .SetUpdate(UISettings.IGNORE_UNITY_TIMESCALE)
                            .SetSpeedBased(UISettings.SPEED_BASED_ANIMATIONS);
        tween.SetEase(animation.Move);
        return tween;
    }

    #endregion MoveTween, MoveLoopTween, MovePunchTween, MoveStateTween

    #region RotateTween, RotateLoopTween, RotatePunchTween, RotateStateTween

    public static Tween RotateTween(RectTransform target, UIAnimation animation, Vector3 startValue, Vector3 endValue)
    {
        target.localRotation = Quaternion.Euler(startValue);
        Tweener tween = target.DOLocalRotate(endValue, animation.Rotate.Duration, animation.Rotate.RotateMode)
                              .SetDelay(animation.Rotate.StartDelay)
                              .SetUpdate(UISettings.IGNORE_UNITY_TIMESCALE)
                              .SetSpeedBased(UISettings.SPEED_BASED_ANIMATIONS);
        tween.SetEase(animation.Rotate);
        return tween;
    }

    public static Vector3 RotateLoopRotationA(UIAnimation animation, Vector3 startValue)
    {
        return startValue - animation.Rotate.By;
    }

    public static Vector3 RotateLoopRotationB(UIAnimation animation, Vector3 startValue)
    {
        return startValue + animation.Rotate.By;
    }

    public static Tween RotateLoopTween(RectTransform target, UIAnimation animation, Vector3 startValue)
    {
        Tween loopTween = target.DOLocalRotate(RotateLoopRotationB(animation, startValue), animation.Rotate.Duration, animation.Rotate.RotateMode)
                                .SetUpdate(UISettings.IGNORE_UNITY_TIMESCALE)
                                .SetSpeedBased(UISettings.SPEED_BASED_ANIMATIONS)
                                .SetLoops(animation.Rotate.NumberOfLoops, animation.Rotate.LoopType);
        loopTween.SetEase(animation.Rotate);
        return loopTween;
    }

    public static Tween RotatePunchTween(RectTransform target, UIAnimation animation)
    {
        return target.DOPunchRotation(animation.Rotate.By, animation.Rotate.Duration, animation.Rotate.Vibrato, animation.Rotate.Elasticity)
                     .SetDelay(animation.Rotate.StartDelay)
                     .SetUpdate(UISettings.IGNORE_UNITY_TIMESCALE)
                     .SetSpeedBased(UISettings.SPEED_BASED_ANIMATIONS);
    }

    public static Tween RotateStateTween(RectTransform target, UIAnimation animation, Vector3 startValue)
    {
        Tween tween = target.DOLocalRotate(startValue + animation.Rotate.By, animation.Rotate.Duration, animation.Rotate.RotateMode)
                            .SetDelay(animation.Rotate.StartDelay)
                            .SetUpdate(UISettings.IGNORE_UNITY_TIMESCALE)
                            .SetSpeedBased(UISettings.SPEED_BASED_ANIMATIONS);
        tween.SetEase(animation.Rotate);
        return tween;
    }

    #endregion RotateTween, RotateLoopTween, RotatePunchTween, RotateStateTween

    #region ScaleTween, ScaleLoopTween, ScalePunchTween, ScaleStateTween

    public static Tween ScaleTween(RectTransform target, UIAnimation animation, Vector3 startValue, Vector3 endValue)
    {
        startValue.z = 1f;
        endValue.z = 1f;
        target.localScale = startValue;
        Tweener tween = target.DOScale(endValue, animation.Scale.Duration)
                              .SetDelay(animation.Scale.StartDelay)
                              .SetUpdate(UISettings.IGNORE_UNITY_TIMESCALE)
                              .SetSpeedBased(UISettings.SPEED_BASED_ANIMATIONS);

        tween.SetEase(animation.Scale);

        return tween;
    }

    public static Tween ScaleLoopTween(RectTransform target, UIAnimation animation)
    {
        animation.Scale.From.z = 1f;
        animation.Scale.To.z = 1f;
        Tweener loopTween = target.DOScale(animation.Scale.To, animation.Scale.Duration)
                                  .SetUpdate(UISettings.IGNORE_UNITY_TIMESCALE)
                                  .SetSpeedBased(UISettings.SPEED_BASED_ANIMATIONS)
                                  .SetLoops(animation.Scale.NumberOfLoops, animation.Scale.LoopType);
        loopTween.SetEase(animation.Scale);
        return loopTween;
    }

    public static Tween ScalePunchTween(RectTransform target, UIAnimation animation)
    {
        animation.Scale.By.z = 0f;
        return target.DOPunchScale(animation.Scale.By, animation.Scale.Duration, animation.Scale.Vibrato, animation.Scale.Elasticity)
                     .SetDelay(animation.Scale.StartDelay)
                     .SetUpdate(UISettings.IGNORE_UNITY_TIMESCALE)
                     .SetSpeedBased(UISettings.SPEED_BASED_ANIMATIONS);
    }

    public static Tween ScaleStateTween(RectTransform target, UIAnimation animation, Vector3 startValue)
    {
        animation.Scale.By.z = 0f;
        Tween tween = target.DOScale(startValue + animation.Scale.By, animation.Scale.Duration)
                            .SetDelay(animation.Scale.StartDelay)
                            .SetUpdate(UISettings.IGNORE_UNITY_TIMESCALE)
                            .SetSpeedBased(UISettings.SPEED_BASED_ANIMATIONS);
        tween.SetEase(animation.Scale);
        return tween;
    }

    #endregion ScaleTween, ScaleLoopTween, ScalePunchTween, ScaleStateTween

    #region FadeTween, FadeLoopTween, FadeStateTween

    public static Tween FadeTween(RectTransform target, UIAnimation animation, float startValue, float endValue)
    {
        startValue = Mathf.Clamp01(startValue);
        endValue = Mathf.Clamp01(endValue);
        var canvasGroup = target.GetComponent<CanvasGroup>() ?? target.gameObject.AddComponent<CanvasGroup>();
        canvasGroup.alpha = startValue;
        Tweener tween = canvasGroup.DOFade(endValue, animation.Fade.Duration)
                                   .SetDelay(animation.Fade.StartDelay)
                                   .SetUpdate(UISettings.IGNORE_UNITY_TIMESCALE)
                                   .SetSpeedBased(UISettings.SPEED_BASED_ANIMATIONS);

        tween.SetEase(animation.Fade);
        return tween;
    }

    public static Tween FadeLoopTween(RectTransform target, UIAnimation animation)
    {
        animation.Fade.From = Mathf.Clamp01(animation.Fade.From);
        animation.Fade.To = Mathf.Clamp01(animation.Fade.To);
        var canvasGroup = target.GetComponent<CanvasGroup>() != null ? target.GetComponent<CanvasGroup>() : target.gameObject.AddComponent<CanvasGroup>();
        Tweener loopTween = canvasGroup.DOFade(animation.Fade.To, animation.Fade.Duration)
                                       .SetUpdate(UISettings.IGNORE_UNITY_TIMESCALE)
                                       .SetSpeedBased(UISettings.SPEED_BASED_ANIMATIONS)
                                       .SetLoops(animation.Fade.NumberOfLoops, animation.Fade.LoopType);
        loopTween.SetEase(animation.Fade);
        return loopTween;
    }

    public static Tween FadeStateTween(RectTransform target, UIAnimation animation, float startValue)
    {
        var canvasGroup = target.GetComponent<CanvasGroup>() != null ? target.GetComponent<CanvasGroup>() : target.gameObject.AddComponent<CanvasGroup>();
        float targetAlpha = startValue + animation.Fade.By;
        targetAlpha = Mathf.Clamp01(targetAlpha);
        Tween tween = canvasGroup.DOFade(targetAlpha, animation.Fade.Duration)
                                 .SetDelay(animation.Fade.StartDelay)
                                 .SetUpdate(UISettings.IGNORE_UNITY_TIMESCALE)
                                 .SetSpeedBased(UISettings.SPEED_BASED_ANIMATIONS);
        tween.SetEase(animation.Fade);
        return tween;
    }

    #endregion FadeTween, FadeLoopTween, FadeStateTween

    #endregion Tweens

    #region Animations

    #region Move, Rotate, Scale, Fade

    public static void Move(RectTransform target, UIAnimation animation, Vector3 startValue, Vector3 endValue, bool instantAction = false, UnityAction onStartCallback = null, UnityAction onCompleteCallback = null)
    {
        if (!animation.Move.Enabled) // && !instantAction
        {
            return;
        }

        if (instantAction)
        {
            target.anchoredPosition3D = endValue;
            onStartCallback?.Invoke();
            onCompleteCallback?.Invoke();

            return;
        }

        DOTween.Sequence()
               .SetId(GetTweenId(target, animation.AnimationType, AnimationAction.Move))
               .SetUpdate(UISettings.IGNORE_UNITY_TIMESCALE)
               .SetSpeedBased(UISettings.SPEED_BASED_ANIMATIONS)
               .OnStart(() =>
               {
                   onStartCallback?.Invoke();
               })
               .OnComplete(() =>
               {
                   onCompleteCallback?.Invoke();
               })
               .Append(MoveTween(target, animation, startValue, endValue))
               .Play();
    }

    public static void Rotate(RectTransform target, UIAnimation animation, Vector3 startValue, Vector3 endValue, bool instantAction = false, UnityAction onStartCallback = null, UnityAction onCompleteCallback = null)
    {
        if (!animation.Rotate.Enabled)
        {
            return;
        }

        if (instantAction)
        {
            target.localRotation = Quaternion.Euler(endValue);
            onStartCallback?.Invoke();
            onCompleteCallback?.Invoke();
            return;
        }

        DOTween.Sequence()
               .SetId(GetTweenId(target, animation.AnimationType, AnimationAction.Rotate))
               .SetUpdate(UISettings.IGNORE_UNITY_TIMESCALE)
               .SetSpeedBased(UISettings.SPEED_BASED_ANIMATIONS)
               .OnStart(() =>
               {
                   onStartCallback?.Invoke();
               })
               .OnComplete(() =>
               {
                   onCompleteCallback?.Invoke();
               })
               .Append(RotateTween(target, animation, startValue, endValue))
               .Play();
    }

    public static void Scale(RectTransform target, UIAnimation animation, Vector3 startValue, Vector3 endValue, bool instantAction = false, UnityAction onStartCallback = null, UnityAction onCompleteCallback = null)
    {
        if (!animation.Scale.Enabled) // && !instantAction
        {
            return;
        }

        startValue.z = 1;
        endValue.z = 1;
        if (instantAction)
        {
            target.localScale = endValue;
            onStartCallback?.Invoke();
            onCompleteCallback?.Invoke();
            return;
        }

        DOTween.Sequence()
               .SetId(GetTweenId(target, animation.AnimationType, AnimationAction.Scale))
               .SetUpdate(UISettings.IGNORE_UNITY_TIMESCALE)
               .SetSpeedBased(UISettings.SPEED_BASED_ANIMATIONS)
               .OnStart(() =>
               {
                   onStartCallback?.Invoke();
               })
               .OnComplete(() =>
               {
                   onCompleteCallback?.Invoke();
               })
               .Append(ScaleTween(target, animation, startValue, endValue))
               .Play();
    }

    public static void Fade(RectTransform target, UIAnimation animation, float startValue, float endValue, bool instantAction = false, UnityAction onStartCallback = null, UnityAction onCompleteCallback = null)
    {
        if (!animation.Fade.Enabled) // && !instantAction //Gemini
        {
            return;
        }

        var canvasGroup = target.GetComponent<CanvasGroup>() ?? target.gameObject.AddComponent<CanvasGroup>();
        if (instantAction)
        {
            canvasGroup.alpha = endValue;
            onStartCallback?.Invoke();
            onCompleteCallback?.Invoke();
            return;
        }

        DOTween.Sequence()
               .SetId(GetTweenId(target, animation.AnimationType, AnimationAction.Fade))
               .SetUpdate(UISettings.IGNORE_UNITY_TIMESCALE)
               .SetSpeedBased(UISettings.SPEED_BASED_ANIMATIONS)
               .OnStart(() =>
               {
                   onStartCallback?.Invoke();
               })
               .OnComplete(() =>
               {
                   onCompleteCallback?.Invoke();
               })
               .Append(FadeTween(target, animation, startValue, endValue))
               .Play();
    }

    #endregion Move, Rotate, Scale, Fade

    #region MoveLoop, RotateLoop, ScaleLoop, FadeLoop

    public static void MoveLoop(RectTransform target, UIAnimation animation, Vector3 startValue, UnityAction onStartCallback = null, UnityAction onCompleteCallback = null)
    {
        if (!animation.Move.Enabled)
        {
            return;
        }

        if (animation.AnimationType != AnimationType.Loop)
        {
            return;
        }

        var positionA = MoveLoopPositionA(animation, startValue);

        var loopSequence = DOTween.Sequence()
                                  .SetId(GetTweenId(target, animation.AnimationType, AnimationAction.Move))
                                  .SetUpdate(UISettings.IGNORE_UNITY_TIMESCALE)
                                  .SetSpeedBased(UISettings.SPEED_BASED_ANIMATIONS)
                                  .Append(MoveLoopTween(target, animation, startValue))
                                  .SetLoops(animation.Move.NumberOfLoops, animation.Move.LoopType)
                                  .OnComplete(() =>
                                  {
                                      onCompleteCallback?.Invoke();
                                  })
                                  .OnKill(() =>
                                  {
                                      onCompleteCallback?.Invoke();
                                  })
                                  .Pause();

        Tween startTween = target.DOAnchorPos(positionA, animation.Move.Duration / 2f)
                                 .SetDelay(animation.Move.StartDelay)
                                 .SetUpdate(UISettings.IGNORE_UNITY_TIMESCALE)
                                 .SetSpeedBased(UISettings.SPEED_BASED_ANIMATIONS)
                                 .Pause();

        DOTween.Sequence()
               .SetId(GetTweenId(target, animation.AnimationType, AnimationAction.Move))
               .SetUpdate(UISettings.IGNORE_UNITY_TIMESCALE)
               .SetSpeedBased(UISettings.SPEED_BASED_ANIMATIONS)
               .Append(startTween)
               .OnStart(() =>
               {
                   onStartCallback?.Invoke();
               })
               .OnComplete(() =>
                           {
                               loopSequence.Play();
                           });
    }

    public static void RotateLoop(RectTransform target, UIAnimation animation, Vector3 startValue, UnityAction onStartCallback = null, UnityAction onCompleteCallback = null)
    {
        if (!animation.Rotate.Enabled)
        {
            return;
        }

        if (animation.AnimationType != AnimationType.Loop)
        {
            return;
        }

        var rotationA = RotateLoopRotationA(animation, startValue);

        var loopSequence = DOTween.Sequence()
                                  .SetId(GetTweenId(target, animation.AnimationType, AnimationAction.Rotate))
                                  .SetUpdate(UISettings.IGNORE_UNITY_TIMESCALE)
                                  .SetSpeedBased(UISettings.SPEED_BASED_ANIMATIONS)
                                  .Append(RotateLoopTween(target, animation, startValue))
                                  .SetLoops(animation.Rotate.NumberOfLoops, animation.Rotate.LoopType)
                                  .OnComplete(() =>
                                  {
                                      onCompleteCallback?.Invoke();
                                  })
                                  .OnKill(() =>
                                  {
                                      onCompleteCallback?.Invoke();
                                  })
                                  .Pause();

        Tween startTween = target.DOLocalRotate(rotationA, animation.Rotate.Duration / 2f, animation.Rotate.RotateMode)
                                 .SetDelay(animation.Rotate.StartDelay)
                                 .SetUpdate(UISettings.IGNORE_UNITY_TIMESCALE)
                                 .SetSpeedBased(UISettings.SPEED_BASED_ANIMATIONS)
                                 .Pause();

        DOTween.Sequence()
               .SetId(GetTweenId(target, animation.AnimationType, AnimationAction.Rotate))
               .SetUpdate(UISettings.IGNORE_UNITY_TIMESCALE)
               .SetSpeedBased(UISettings.SPEED_BASED_ANIMATIONS)
               .Append(startTween)
               .OnStart(() =>
               {
                   onStartCallback?.Invoke();
               })
               .OnComplete(() =>
                           {
                               loopSequence.Play();
                           });
    }

    public static void ScaleLoop(RectTransform target, UIAnimation animation, UnityAction onStartCallback = null, UnityAction onCompleteCallback = null)
    {
        if (!animation.Scale.Enabled)
        {
            return;
        }

        if (animation.AnimationType != AnimationType.Loop)
        {
            return;
        }

        var loopSequence = DOTween.Sequence()
                                  .SetId(GetTweenId(target, animation.AnimationType, AnimationAction.Scale))
                                  .SetUpdate(UISettings.IGNORE_UNITY_TIMESCALE)
                                  .SetSpeedBased(UISettings.SPEED_BASED_ANIMATIONS)
                                  .Append(ScaleLoopTween(target, animation))
                                  .SetLoops(animation.Scale.NumberOfLoops, animation.Scale.LoopType)
                                  .OnComplete(() =>
                                  {
                                      onCompleteCallback?.Invoke();
                                  })
                                  .OnKill(() =>
                                  {
                                      onCompleteCallback?.Invoke();
                                  })
                                  .Pause();

        Tween startTween = target.DOScale(animation.Scale.From, animation.Scale.Duration / 2f)
                                 .SetDelay(animation.Scale.StartDelay)
                                 .SetUpdate(UISettings.IGNORE_UNITY_TIMESCALE)
                                 .SetSpeedBased(UISettings.SPEED_BASED_ANIMATIONS)
                                 .Pause();

        DOTween.Sequence()
               .SetId(GetTweenId(target, animation.AnimationType, AnimationAction.Scale))
               .SetUpdate(UISettings.IGNORE_UNITY_TIMESCALE)
               .SetSpeedBased(UISettings.SPEED_BASED_ANIMATIONS)
               .Append(startTween)
               .OnStart(() =>
               {
                   onStartCallback?.Invoke();
               })
               .OnComplete(() =>
                           {
                               loopSequence.Play();
                           });
    }

    public static void FadeLoop(RectTransform target, UIAnimation animation, UnityAction onStartCallback = null, UnityAction onCompleteCallback = null)
    {
        if (!animation.Fade.Enabled)
        {
            return;
        }

        if (animation.AnimationType != AnimationType.Loop)
        {
            return;
        }

        var canvasGroup = target.GetComponent<CanvasGroup>() != null ? target.GetComponent<CanvasGroup>() : target.gameObject.AddComponent<CanvasGroup>();

        var loopSequence = DOTween.Sequence()
                                  .SetId(GetTweenId(target, animation.AnimationType, AnimationAction.Fade))
                                  .SetUpdate(UISettings.IGNORE_UNITY_TIMESCALE)
                                  .SetSpeedBased(UISettings.SPEED_BASED_ANIMATIONS)
                                  .Append(FadeLoopTween(target, animation))
                                  .SetLoops(animation.Fade.NumberOfLoops, animation.Fade.LoopType)
                                  .OnComplete(() =>
                                  {
                                      onCompleteCallback?.Invoke();
                                  })
                                  .OnKill(() =>
                                  {
                                      onCompleteCallback?.Invoke();
                                  })
                                  .Pause();

        Tween startTween = canvasGroup.DOFade(animation.Fade.From, animation.Fade.Duration / 2f)
                                      .SetDelay(animation.Fade.StartDelay)
                                      .SetUpdate(UISettings.IGNORE_UNITY_TIMESCALE)
                                      .SetSpeedBased(UISettings.SPEED_BASED_ANIMATIONS)
                                      .Pause();

        DOTween.Sequence()
               .SetId(GetTweenId(target, animation.AnimationType, AnimationAction.Fade))
               .SetUpdate(UISettings.IGNORE_UNITY_TIMESCALE)
               .SetSpeedBased(UISettings.SPEED_BASED_ANIMATIONS)
               .Append(startTween)
               .OnStart(() =>
               {
                   onStartCallback?.Invoke();
               })
               .OnComplete(() =>
                           {
                               loopSequence.Play();
                           });
    }

    #endregion MoveLoop, RotateLoop, ScaleLoop, FadeLoop

    #region MovePunch, RotatePunch, ScalePunch

    public static void MovePunch(RectTransform target, UIAnimation animation, Vector3 startValue, UnityAction onStartCallback = null, UnityAction onCompleteCallback = null)
    {
        if (!animation.Move.Enabled)
        {
            return;
        }

        if (animation.AnimationType != AnimationType.Punch)
        {
            return;
        }

        DOTween.Sequence()
               .SetId(GetTweenId(target, animation.AnimationType, AnimationAction.Move))
               .SetUpdate(UISettings.IGNORE_UNITY_TIMESCALE)
               .SetSpeedBased(UISettings.SPEED_BASED_ANIMATIONS)
               .OnStart(() =>
               {
                   onStartCallback?.Invoke();
               })
               .OnComplete(() =>
               {
                   target.DOAnchorPos(startValue, DefaultDurationOnComplete)
                         .OnComplete(() =>
                         {
                             onCompleteCallback?.Invoke();
                         }).Play();
               })
               .Append(MovePunchTween(target, animation))
               .Play();
    }

    public static void RotatePunch(RectTransform target, UIAnimation animation, Vector3 startValue, UnityAction onStartCallback = null, UnityAction onCompleteCallback = null)
    {
        if (!animation.Rotate.Enabled)
        {
            return;
        }

        if (animation.AnimationType != AnimationType.Punch)
        {
            return;
        }

        DOTween.Sequence()
               .SetId(GetTweenId(target, animation.AnimationType, AnimationAction.Rotate))
               .SetUpdate(UISettings.IGNORE_UNITY_TIMESCALE)
               .SetSpeedBased(UISettings.SPEED_BASED_ANIMATIONS)
               .OnStart(() =>
               {
                   onStartCallback?.Invoke();
               })
               .OnComplete(() =>
               {
                   target.DOLocalRotate(startValue, DefaultDurationOnComplete).OnComplete(() =>
                   {
                       onCompleteCallback?.Invoke();
                   }).Play();
               })
               .Append(RotatePunchTween(target, animation))
               .Play();
    }

    public static void ScalePunch(RectTransform target, UIAnimation animation, Vector3 startValue, UnityAction onStartCallback = null, UnityAction onCompleteCallback = null)
    {
        if (!animation.Scale.Enabled)
        {
            return;
        }

        if (animation.AnimationType != AnimationType.Punch)
        {
            return;
        }

        DOTween.Sequence()
               .SetId(GetTweenId(target, animation.AnimationType, AnimationAction.Scale))
               .SetUpdate(UISettings.IGNORE_UNITY_TIMESCALE)
               .SetSpeedBased(UISettings.SPEED_BASED_ANIMATIONS)
               .OnStart(() =>
               {
                   onStartCallback?.Invoke();
               })
               .OnComplete(() =>
               {
                   target.DOScale(startValue, DefaultDurationOnComplete).OnComplete(() =>
                   {
                       onCompleteCallback?.Invoke();
                   }).Play();
               })
               .Append(ScalePunchTween(target, animation))
               .Play();
    }

    #endregion MovePunch, RotatePunch, ScalePunch

    #region MoveState, RotateState, ScaleState, FadeState

    public static void MoveState(RectTransform target, UIAnimation animation, Vector3 startValue, UnityAction onStartCallback = null, UnityAction onCompleteCallback = null)
    {
        if (!animation.Move.Enabled)
        {
            return;
        }

        if (animation.AnimationType != AnimationType.State)
        {
            return;
        }

        DOTween.Sequence()
               .SetId(GetTweenId(target, animation.AnimationType, AnimationAction.Move))
               .SetUpdate(UISettings.IGNORE_UNITY_TIMESCALE)
               .SetSpeedBased(UISettings.SPEED_BASED_ANIMATIONS)
               .OnStart(() =>
               {
                   onStartCallback?.Invoke();
               })
               .OnComplete(() =>
               {
                   onCompleteCallback?.Invoke();
               })
               .Append(MoveStateTween(target, animation, startValue))
               .Play();
    }

    public static void RotateState(RectTransform target, UIAnimation animation, Vector3 startValue, UnityAction onStartCallback = null, UnityAction onCompleteCallback = null)
    {
        if (!animation.Rotate.Enabled)
        {
            return;
        }

        if (animation.AnimationType != AnimationType.State)
        {
            return;
        }

        DOTween.Sequence()
               .SetId(GetTweenId(target, animation.AnimationType, AnimationAction.Rotate))
               .SetUpdate(UISettings.IGNORE_UNITY_TIMESCALE)
               .SetSpeedBased(UISettings.SPEED_BASED_ANIMATIONS)
               .OnStart(() =>
               {
                   onStartCallback?.Invoke();
               })
               .OnComplete(() =>
               {
                   onCompleteCallback?.Invoke();
               })
               .Append(RotateStateTween(target, animation, startValue))
               .Play();
    }

    public static void ScaleState(RectTransform target, UIAnimation animation, Vector3 startValue, UnityAction onStartCallback = null, UnityAction onCompleteCallback = null)
    {
        if (!animation.Scale.Enabled)
        {
            return;
        }

        if (animation.AnimationType != AnimationType.State)
        {
            return;
        }

        DOTween.Sequence()
               .SetId(GetTweenId(target, animation.AnimationType, AnimationAction.Scale))
               .SetUpdate(UISettings.IGNORE_UNITY_TIMESCALE)
               .SetSpeedBased(UISettings.SPEED_BASED_ANIMATIONS)
               .OnStart(() =>
               {
                   onStartCallback?.Invoke();
               })
               .OnComplete(() =>
               {
                   onCompleteCallback?.Invoke();
               })
               .Append(ScaleStateTween(target, animation, startValue))
               .Play();
    }

    /// <summary> Fades the specified target by animating an alpha value from its current value to a target value </summary>
    /// <param name="target"> Target RectTransform </param>
    /// <param name="animation"> Animation UISettings </param>
    /// <param name="startValue"> Start alpha </param>
    /// <param name="onStartCallback"> Callback executed when the animation starts playing </param>
    /// <param name="onCompleteCallback"> Callback executed when the animation completed playing </param>
    public static void FadeState(RectTransform target, UIAnimation animation, float startValue, UnityAction onStartCallback = null, UnityAction onCompleteCallback = null)
    {
        if (!animation.Fade.Enabled)
        {
            return;
        }

        if (animation.AnimationType != AnimationType.State)
        {
            return;
        }

        DOTween.Sequence()
               .SetId(GetTweenId(target, animation.AnimationType, AnimationAction.Fade))
               .SetUpdate(UISettings.IGNORE_UNITY_TIMESCALE)
               .SetSpeedBased(UISettings.SPEED_BASED_ANIMATIONS)
               .OnStart(() =>
               {
                   onStartCallback?.Invoke();
               })
               .OnComplete(() =>
               {
                   onCompleteCallback?.Invoke();
               })
               .Append(FadeStateTween(target, animation, startValue))
               .Play();
    }

    #endregion MoveState, RotateState, ScaleState, FadeState

    #endregion Animations

    #region Helper Methods

    public static Vector3 GetAnimationMoveFrom(RectTransform target, UIAnimation animation, Vector3 startValue)
    {
        switch (animation.AnimationType)
        {
            case AnimationType.Show: return animation.Move.UseCustomFromAndTo ? animation.Move.From : GetToPositionByDirection(target, animation, animation.Move.UseCustomFromAndTo ? animation.Move.CustomPosition : startValue);
            case AnimationType.Hide: return animation.Move.UseCustomFromAndTo ? animation.Move.From : startValue;
            default: return DEFAULT_START_POSITION;
        }
    }

    public static Vector3 GetAnimationMoveTo(RectTransform target, UIAnimation animation, Vector3 startValue)
    {
        switch (animation.AnimationType)
        {
            case AnimationType.Show: return animation.Move.UseCustomFromAndTo ? animation.Move.To : startValue;
            case AnimationType.Hide: return animation.Move.UseCustomFromAndTo ? animation.Move.To : GetToPositionByDirection(target, animation, animation.Move.UseCustomFromAndTo ? animation.Move.CustomPosition : startValue);
            default: return DEFAULT_START_POSITION;
        }
    }

    public static Vector3 GetAnimationRotateFrom(UIAnimation animation, Vector3 startValue)
    {
        switch (animation.AnimationType)
        {
            case AnimationType.Show: return animation.Rotate.From;
            case AnimationType.Hide: return animation.Rotate.UseCustomFromAndTo ? animation.Rotate.From : startValue;
            default: return DEFAULT_START_ROTATION;
        }
    }

    public static Vector3 GetAnimationRotateTo(UIAnimation animation, Vector3 startValue)
    {
        switch (animation.AnimationType)
        {
            case AnimationType.Show: return animation.Rotate.UseCustomFromAndTo ? animation.Rotate.To : startValue;
            case AnimationType.Hide: return animation.Rotate.To;
            default: return DEFAULT_START_ROTATION;
        }
    }

    public static Vector3 GetAnimationScaleFrom(UIAnimation animation, Vector3 startValue)
    {
        Vector3 value;

        switch (animation.AnimationType)
        {
            case AnimationType.Show: value = animation.Scale.From; break;
            case AnimationType.Hide: value = animation.Scale.UseCustomFromAndTo ? animation.Scale.From : startValue; break;
            default: value = DEFAULT_START_SCALE; break;
        }

        return new Vector3(value.x, value.y, 1f);
    }

    public static Vector3 GetAnimationScaleTo(UIAnimation animation, Vector3 startValue)
    {
        Vector3 value;

        switch (animation.AnimationType)
        {
            case AnimationType.Show: value = animation.Scale.UseCustomFromAndTo ? animation.Scale.To : startValue; break;
            case AnimationType.Hide: value = animation.Scale.To; break;
            default: value = DEFAULT_START_SCALE; break;
        }

        return new Vector3(value.x, value.y, 1f);
    }

    public static float GetAnimationFadeFrom(UIAnimation animation, float startValue)
    {
        switch (animation.AnimationType)
        {
            case AnimationType.Show: return animation.Fade.From;
            case AnimationType.Hide: return animation.Fade.UseCustomFromAndTo ? animation.Fade.From : startValue;
            default: return DEFAULT_START_ALPHA;
        }
    }

    public static float GetAnimationFadeTo(UIAnimation animation, float startValue)
    {
        switch (animation.AnimationType)
        {
            case AnimationType.Show: return animation.Fade.UseCustomFromAndTo ? animation.Fade.To : startValue;
            case AnimationType.Hide: return animation.Fade.To;
            default: return DEFAULT_START_ALPHA;
        }
    }

    public static Direction ReverseDirection(Direction direction)
    {
        switch (direction)
        {
            case Direction.Left: return Direction.Right;
            case Direction.Right: return Direction.Left;
            case Direction.Top: return Direction.Bottom;
            case Direction.Bottom: return Direction.Top;
            case Direction.TopLeft: return Direction.BottomRight;
            case Direction.TopCenter: return Direction.BottomCenter;
            case Direction.TopRight: return Direction.BottomLeft;
            case Direction.MiddleLeft: return Direction.MiddleRight;
            case Direction.MiddleCenter: return Direction.MiddleCenter;
            case Direction.MiddleRight: return Direction.MiddleLeft;
            case Direction.BottomLeft: return Direction.TopRight;
            case Direction.BottomCenter: return Direction.TopCenter;
            case Direction.BottomRight: return Direction.TopLeft;
            case Direction.CustomPosition: return Direction.CustomPosition;
            default: return Direction.Left;
        }
    }

    public static Vector3 GetToPositionByDirection(RectTransform target, UIAnimation animation, Vector3 startValue)
    {
        var rootCanvas = target.GetComponent<Canvas>().rootCanvas;
        var rootCanvasRect = rootCanvas.GetComponent<RectTransform>().rect;
        float xOffset = rootCanvasRect.width / 2 + target.rect.width * target.pivot.x;
        float yOffset = rootCanvasRect.height / 2 + target.rect.height * target.pivot.y;

        switch (animation.Move.Direction)
        {
            case Direction.Left: return new Vector3(-xOffset, startValue.y, startValue.z);
            case Direction.Right: return new Vector3(xOffset, startValue.y, startValue.z);
            case Direction.Top: return new Vector3(startValue.x, yOffset, startValue.z);
            case Direction.Bottom: return new Vector3(startValue.x, -yOffset, startValue.z);
            case Direction.TopLeft: return new Vector3(-xOffset, yOffset, startValue.z);
            case Direction.TopCenter: return new Vector3(0, yOffset, startValue.z);
            case Direction.TopRight: return new Vector3(xOffset, yOffset, startValue.z);
            case Direction.MiddleLeft: return new Vector3(-xOffset, 0, startValue.z);
            case Direction.MiddleCenter: return new Vector3(0, 0, startValue.z);
            case Direction.MiddleRight: return new Vector3(xOffset, 0, startValue.z);
            case Direction.BottomLeft: return new Vector3(-xOffset, -yOffset, startValue.z);
            case Direction.BottomCenter: return new Vector3(0, -yOffset, startValue.z);
            case Direction.BottomRight: return new Vector3(xOffset, -yOffset, startValue.z);
            case Direction.CustomPosition: return animation.Move.CustomPosition;
            default: return Vector3.zero;
        }
    }

    public static string GetTweenId(RectTransform target, AnimationType animationType, AnimationAction animationAction)
    {
        return target.GetInstanceID() + "-" + animationType + "-" + animationAction;
    }

    public static void ResetCanvasGroup(RectTransform target, bool interactable = true, bool blocksRaycasts = true)
    {
        if (target == null)
        {
            return;
        }

        var canvasGroup = target.GetComponent<CanvasGroup>();
        if (canvasGroup == null)
        {
            return;
        }

        canvasGroup.interactable = interactable;
        canvasGroup.blocksRaycasts = blocksRaycasts;
    }

    public static void StopAnimations(RectTransform target, AnimationType animationType, bool complete = true)
    {
        if (target == null)
        {
            return;
        }

        DOTween.Kill(GetTweenId(target, animationType, AnimationAction.Move), complete);
        DOTween.Kill(GetTweenId(target, animationType, AnimationAction.Rotate), complete);
        DOTween.Kill(GetTweenId(target, animationType, AnimationAction.Scale), complete);
        DOTween.Kill(GetTweenId(target, animationType, AnimationAction.Fade), complete);
    }

    #endregion Helper Methods

    #region Extension Methods - Tween - SetEase

    private static void SetEase(this Tween tween, Move move)
    {
        switch (move.EaseType)
        {
            case EaseType.Ease:
                tween.SetEase(move.Ease);
                break;

            case EaseType.AnimationCurve:
                tween.SetEase(move.AnimationCurve);
                break;
        }
    }

    private static void SetEase(this Tween tween, Rotate rotate)
    {
        switch (rotate.EaseType)
        {
            case EaseType.Ease:
                tween.SetEase(rotate.Ease);
                break;

            case EaseType.AnimationCurve:
                tween.SetEase(rotate.AnimationCurve);
                break;
        }
    }

    private static void SetEase(this Tween tween, Scale scale)
    {
        switch (scale.EaseType)
        {
            case EaseType.Ease:
                tween.SetEase(scale.Ease);
                break;

            case EaseType.AnimationCurve:
                tween.SetEase(scale.AnimationCurve);
                break;
        }
    }

    private static void SetEase(this Tween tween, Fade fade)
    {
        switch (fade.EaseType)
        {
            case EaseType.Ease:
                tween.SetEase(fade.Ease);
                break;

            case EaseType.AnimationCurve:
                tween.SetEase(fade.AnimationCurve);
                break;
        }
    }

    #endregion Extension Methods - Tween - SetEase
}