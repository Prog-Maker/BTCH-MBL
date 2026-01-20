// ReSharper disable UnusedMember.Global

using System;
using System.Globalization;
using DG.Tweening;
using TMPro;
using TopCore;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

/// <summary>
///     DoTweenExtensions v.1.0.1 | 18.01.2024
/// </summary>
/// History
/// v. 1.0.2 13.02.2024 - Добавил DoFillAmount, переформатировал некоторые методы
public static class TweenExtensions
{
    #region FADE

    public static Tween DoFade(this Image image, float value, TweenSettings settings)
    {
        return settings.useLoop
                   ? image.DOFade(value, settings.duration).SetEase(settings.ease).SetDelay(settings.delay).SetLoops(settings.loopsCount, settings.loopType)
                   : image.DOFade(value, settings.duration).SetEase(settings.ease).SetDelay(settings.delay);
    }

    public static Tween DoFade(this CanvasGroup canvasGroup, float value, TweenSettings settings)
    {
        return settings.useLoop
                   ? canvasGroup.DOFade(value, settings.duration).SetEase(settings.ease).SetDelay(settings.delay).SetLoops(settings.loopsCount, settings.loopType)
                   : canvasGroup.DOFade(value, settings.duration).SetEase(settings.ease).SetDelay(settings.delay);
    }

    public static Tween DoFade(this TMP_Text text, float value, TweenSettings settings)
    {
        return settings.useLoop
                   ? text.DOFade(value, settings.duration).SetEase(settings.ease).SetDelay(settings.delay).SetLoops(settings.loopsCount, settings.loopType)
                   : text.DOFade(value, settings.duration).SetEase(settings.ease).SetDelay(settings.delay);
    }

    public static Tween DoColor(this Image image, Color color, TweenSettings settings)
    {
        return settings.useLoop
                   ? image.DOColor(color, settings.duration).SetEase(settings.ease).SetDelay(settings.delay).SetLoops(settings.loopsCount, settings.loopType)
                   : image.DOColor(color, settings.duration).SetEase(settings.ease).SetDelay(settings.delay);
    }

    public static Tween DoFade(this SpriteRenderer spriteRenderer, float value, TweenSettings settings)
    {
        return settings.useLoop
                   ? spriteRenderer.DOFade(value, settings.duration).SetEase(settings.ease).SetDelay(settings.delay).SetLoops(settings.loopsCount, settings.loopType)
                   : spriteRenderer.DOFade(value, settings.duration).SetEase(settings.ease).SetDelay(settings.delay);
    }

    #endregion FADE

    #region SCALE

    public static Tween DoScale(this Transform transform, Vector3 value, TweenSettings settings)
    {
        CheckDuration(settings);
        return settings.useLoop
                   ? transform.DOScale(value, settings.duration).SetEase(settings.ease).SetDelay(settings.delay).SetLoops(settings.loopsCount, settings.loopType)
                   : transform.DOScale(value, settings.duration).SetEase(settings.ease).SetDelay(settings.delay);
    }



    public static Tween DoScale(this RectTransform transform, Vector3 value, TweenSettings settings)
    {
        CheckDuration(settings);
        return settings.useLoop
                   ? transform.DOScale(value, settings.duration).SetEase(settings.ease).SetDelay(settings.delay).SetLoops(settings.loopsCount, settings.loopType)
                   : transform.DOScale(value, settings.duration).SetEase(settings.ease).SetDelay(settings.delay);
    }

    #endregion SCALE

    #region MOVE

    public static Tween DoAnchorPos(this RectTransform rectTransform, Vector2 value, TweenSettings settings)
    {
        return settings.useLoop
                   ? rectTransform.DOAnchorPos(value, settings.duration).SetEase(settings.ease).SetDelay(settings.delay).SetLoops(settings.loopsCount, settings.loopType)
                   : rectTransform.DOAnchorPos(value, settings.duration).SetEase(settings.ease).SetDelay(settings.delay);
    }

    public static Tween DoLocalMove(this Transform transform, Vector3 value, TweenSettings settings)
    {
        return settings.useLoop
                   ? transform.DOLocalMove(value, settings.duration).SetEase(settings.ease).SetDelay(settings.delay).SetLoops(settings.loopsCount, settings.loopType)
                   : transform.DOLocalMove(value, settings.duration).SetEase(settings.ease).SetDelay(settings.delay);
    }

    public static Tween DoMove(this Transform transform, Vector3 value, TweenSettings settings)
    {
        return settings.useLoop
                   ? transform.DOMove(value, settings.duration).SetEase(settings.ease).SetDelay(settings.delay).SetLoops(settings.loopsCount, settings.loopType)
                   : transform.DOMove(value, settings.duration).SetEase(settings.ease).SetDelay(settings.delay);
    }

    public static Tween DoJump(this Transform transform, Vector3 value, TweenSettings settings)
    {
        return settings.useLoop
                   ? transform.DOJump(value, settings.jumpPower, settings.jumpsCount, settings.duration).SetEase(settings.ease).SetDelay(settings.delay).SetLoops(settings.loopsCount, settings.loopType)
                   : transform.DOJump(value, settings.jumpPower, settings.jumpsCount,  settings.duration).SetEase(settings.ease).SetDelay(settings.delay);
    }

    
    public static Tween DoJumpAnchorPos(this RectTransform transform, Vector3 value, TweenSettings settings)
    {
        if (settings.useAnimationCurve)
        {
            return settings.useLoop
                       ? transform.DOJumpAnchorPos(value, settings.jumpPower, settings.jumpsCount, settings.duration)
                                  .SetEase(settings.curve)
                                  .SetDelay(settings.delay).SetLoops(settings.loopsCount, settings.loopType)
                       : transform.DOJumpAnchorPos(value, settings.jumpPower, settings.jumpsCount, settings.duration)
                                  .SetEase(settings.curve)
                                  .SetDelay(settings.delay);
        }
        else
        {
            return settings.useLoop
                       ? transform.DOJumpAnchorPos(value, settings.jumpPower, settings.jumpsCount, settings.duration)
                                  .SetEase(settings.ease)
                                  .SetDelay(settings.delay).SetLoops(settings.loopsCount, settings.loopType)
                       : transform.DOJumpAnchorPos(value, settings.jumpPower, settings.jumpsCount, settings.duration)
                                  .SetEase(settings.ease)
                                  .SetDelay(settings.delay);
        }
    }

    #endregion MOVE

    #region ROTATE

    public static Tween DoRotate(this Transform transform, Vector3 value, TweenSettings settings)
    {
        return settings.useLoop
                   ? transform.DORotate(value, settings.duration).SetEase(settings.ease).SetDelay(settings.delay).SetLoops(settings.loopsCount, settings.loopType)
                   : transform.DORotate(value, settings.duration).SetEase(settings.ease).SetDelay(settings.delay);
    }

    public static Tween DoLocalRotate(this Transform transform, Vector3 value, TweenSettings settings)
    {
        return settings.useLoop
                   ? transform.DOLocalRotate(value, settings.duration).SetEase(settings.ease).SetDelay(settings.delay).SetLoops(settings.loopsCount, settings.loopType)
                   : transform.DOLocalRotate(value, settings.duration).SetEase(settings.ease).SetDelay(settings.delay);
    }

    #endregion ROTATE

    #region TMP Text

    public static Tweener DoTextInt(this TMP_Text text, int initialValue, int finalValue, float duration, Func<int, string> convertor)
    {
        return DOTween.To(() => initialValue, it => text.text = convertor(it), finalValue, duration);
    }

    public static Tweener DoTextInt(this TMP_Text text, int initialValue, int finalValue, float duration)
    {
        return DoTextInt(text, initialValue, finalValue, duration, it => it.ToString());
    }

    public static Tweener DoTextFloat(this TMP_Text text, float initialValue, float finalValue, float duration, Func<float, string> convertor)
    {
        return DOTween.To(() => initialValue, it => text.text = convertor(it), finalValue, duration);
    }

    public static Tweener DoTextFloat(this TMP_Text text, float initialValue, float finalValue, float duration)
    {
        return DoTextFloat(text, initialValue, finalValue, duration, it => it.ToString(CultureInfo.InvariantCulture));
    }

    public static Tweener DoTextLong(this TMP_Text text, long initialValue, long finalValue, float duration, Func<long, string> convertor)
    {
        return DOTween.To(() => initialValue, it => text.text = convertor(it), finalValue, duration);
    }

    public static Tweener DoTextLong(this TMP_Text text, long initialValue, long finalValue, float duration)
    {
        return DoTextLong(text, initialValue, finalValue, duration, it => it.ToString());
    }

    public static Tweener DoTextDouble(this TMP_Text text, double initialValue, double finalValue, float duration, Func<double, string> convertor)
    {
        return DOTween.To(() => initialValue, it => text.text = convertor(it), finalValue, duration);
    }

    public static Tweener DoTextDouble(this TMP_Text text, double initialValue, double finalValue, float duration)
    {
        return DoTextDouble(text, initialValue, finalValue, duration, it => it.ToString(CultureInfo.InvariantCulture));
    }

    #endregion TMP Text

    #region COLOR

    public static Tween DoColor(this SpriteRenderer spriteRenderer, Color color, TweenSettings settings)
    {
        return settings.useLoop
                   ? spriteRenderer.DOColor(color, settings.duration).SetEase(settings.ease).SetDelay(settings.delay).SetLoops(settings.loopsCount, settings.loopType)
                   : spriteRenderer.DOColor(color, settings.duration).SetEase(settings.ease).SetDelay(settings.delay);
    }

    #endregion COLOR
    #region SHAKE

    public static Tween DoShake(this Transform transform, float duration, float strength = 1f, int steps = 20)
    {
        float dummy = 0;
        Tween tween = DOTween.To(() => dummy, x => dummy = x, 666, duration); //.OnKill(() => transform.DOKill());
        const Ease ease = Ease.InOutBounce;
        const float rotateValue = 2f;
        var scaleBy = new Vector3(0.02f, 0.02f, 0.02f);

        int stepsLeft = steps;
        float stepDuration = duration / steps;

        Shake();
        return tween;

        void Shake()
        {
            stepsLeft--;
            if (stepsLeft < 0 || transform == null)
            {
                return;
            }

            var scaleByValue = scaleBy * (steps - stepsLeft) * strength;
            transform.DOBlendableScaleBy(scaleByValue, stepDuration / 2f).SetLoops(2, LoopType.Yoyo).SetEase(ease);
            //Debug.Log($"DOShake stepsLeft ={stepsLeft} steps = {steps} scaleByValue = {scaleByValue}");

            var rotateByValue = new Vector3(Random.Range(-rotateValue, rotateValue), Random.Range(-rotateValue, rotateValue), Random.Range(-rotateValue, rotateValue)) * (steps - stepsLeft) * strength;
            transform.DOBlendableLocalRotateBy(rotateByValue, stepDuration / 2f).SetLoops(2, LoopType.Yoyo).SetEase(ease).OnComplete(Shake);
            //Debug.Log($"DOShake rotateByValue = {rotateByValue} scaleByValue = {scaleByValue}");
        }
    }

    public static void DoShake(this Transform transform, float duration, Action callback, float strength = 1f, int steps = 20)
    {
        const Ease ease = Ease.InOutBounce;
        const float rotateValue = 2f;
        var scaleBy = new Vector3(0.02f, 0.02f, 0.02f);

        int stepsLeft = steps;
        float stepDuration = duration / steps;

        Shake();
        return;

        void Shake()
        {
            stepsLeft--;
            if (stepsLeft < 0 || transform == null)
            {
                callback?.Invoke();
                return;
            }

            var scaleByValue = scaleBy * (steps - stepsLeft) * strength;
            transform.DOBlendableScaleBy(scaleByValue, stepDuration / 2f).SetLoops(2, LoopType.Yoyo).SetEase(ease);
            //Debug.Log($"DOShake stepsLeft ={stepsLeft} steps = {steps} scaleByValue = {scaleByValue}");

            var rotateByValue = new Vector3(Random.Range(-rotateValue, rotateValue), Random.Range(-rotateValue, rotateValue), Random.Range(-rotateValue, rotateValue)) * (steps - stepsLeft) * strength;
            transform.DOBlendableLocalRotateBy(rotateByValue, stepDuration / 2f).SetLoops(2, LoopType.Yoyo).SetEase(ease).OnComplete(Shake);
            //Debug.Log($"DOShake rotateByValue = {rotateByValue} scaleByValue = {scaleByValue}");
        }
    }

    #endregion SHAKE

    #region FILL

    public static Tween DoFillAmount(this Image image, float value, TweenSettings settings)
    {
        return settings.useLoop
                   ? image.DOFillAmount(value, settings.duration).SetEase(settings.ease).SetDelay(settings.delay).SetLoops(settings.loopsCount, settings.loopType)
                   : image.DOFillAmount(value, settings.duration).SetEase(settings.ease).SetDelay(settings.delay);
    }

    #endregion FILL

    #region COMMON

    public static void CheckDuration(TweenSettings settings)
    {
        if (settings.duration == 0f)
        {
            throw new Exception($"Tween duration in TweenSettings is zero.");
        }
    }
    public static Ease Reverse(this Ease ease)
    {
        return ease switch
        {
            Ease.Unset => Ease.Unset,
            Ease.Linear => Ease.Linear,
            Ease.InSine => Ease.OutSine,
            Ease.OutSine => Ease.InSine,
            Ease.InOutSine => Ease.InOutSine,
            Ease.InQuad => Ease.OutQuad,
            Ease.OutQuad => Ease.InQuad,
            Ease.InOutQuad => Ease.InOutQuad,
            Ease.InCubic => Ease.OutCubic,
            Ease.OutCubic => Ease.InCubic,
            Ease.InOutCubic => Ease.InOutCubic,
            Ease.InQuart => Ease.OutQuart,
            Ease.OutQuart => Ease.InQuart,
            Ease.InOutQuart => Ease.InOutQuart,
            Ease.InQuint => Ease.OutQuint,
            Ease.OutQuint => Ease.InQuint,
            Ease.InOutQuint => Ease.InOutQuint,
            Ease.InExpo => Ease.OutExpo,
            Ease.OutExpo => Ease.InExpo,
            Ease.InOutExpo => Ease.InOutExpo,
            Ease.InCirc => Ease.OutCirc,
            Ease.OutCirc => Ease.InCirc,
            Ease.InOutCirc => Ease.InOutCirc,
            Ease.InElastic => Ease.OutElastic,
            Ease.OutElastic => Ease.InElastic,
            Ease.InOutElastic => Ease.InOutElastic,
            Ease.InBack => Ease.OutBack,
            Ease.OutBack => Ease.InBack,
            Ease.InOutBack => Ease.InOutBack,
            Ease.InBounce => Ease.OutBounce,
            Ease.OutBounce => Ease.InBounce,
            Ease.InOutBounce => Ease.InOutBounce,
            Ease.Flash => Ease.Flash,
            Ease.InFlash => Ease.OutFlash,
            Ease.OutFlash => Ease.InFlash,
            Ease.InOutFlash => Ease.InOutFlash,
            Ease.INTERNAL_Zero => Ease.INTERNAL_Zero,
            Ease.INTERNAL_Custom => Ease.INTERNAL_Custom,
            _ => throw new ArgumentOutOfRangeException(nameof(ease), ease, null)
        };
    }

    #endregion COMMON
}