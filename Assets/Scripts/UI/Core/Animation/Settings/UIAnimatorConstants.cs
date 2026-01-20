using DG.Tweening;
using UnityEngine;

public static partial class UIAnimator
{
    public static Vector3 DEFAULT_START_POSITION = Vector3.zero;
    public static Vector3 DEFAULT_START_ROTATION = Vector3.zero;
    public static Vector3 DEFAULT_START_SCALE = Vector3.one;
    public const float DEFAULT_START_ALPHA = 1f;
    public const bool DefaultAnimationEnabledState = false;
    public const Direction DefaultDirection = Direction.Left;
    public const RotateMode DefaultRotateMode = RotateMode.FastBeyond360;
    public const LoopType DefaultLoopType = LoopType.Yoyo;
    public const EaseType DefaultEaseType = EaseType.Ease;
    public const Ease DefaultEase = Ease.Linear;
    public const float DefaultDuration = 1f;
    public const float DefaultStartDelay = 0f;
    public const int DefaultNumberOfLoops = -1;
    public const float DefaultDurationOnComplete = 0.05f;
    public const int DefaultVibrato = 10;
    public const float DefaultElasticity = 1;
}