using System;
using DG.Tweening;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.Serialization;

namespace TopCore
{
    /// <summary>
    ///     TweenSettings v.1.0.0 | 19.01.2024
    ///     Класс для хранения настроек Tween анимаций для последующего использования из кода
    /// </summary>
    /// History
    /// v. 1.0.1 01.03.2024 Добавил конструкторы
    [Serializable]
    public class TweenSettings
    {
        public float delay;
        public bool useFloatValue;

        [HideIf("useFloatValue")] [AllowNesting] public Vector3 value;
        [ShowIf("useFloatValue")] [AllowNesting] public float floatValue;
        public float duration;

        public bool useLoop;
        [ShowIf("useLoop")] [AllowNesting] public LoopType loopType = LoopType.Yoyo;
        [ShowIf("useLoop")] [AllowNesting] public int loopsCount = -1;

        public bool isJump;
        [ShowIf("isJump")] [AllowNesting] public int jumpsCount = 1;
        [FormerlySerializedAs("jumpHeight")] [ShowIf("isJump")] [AllowNesting] public float jumpPower = 5f;

        public bool useAnimationCurve;
        [HideIf("useAnimationCurve")] [AllowNesting] public Ease ease;
        [ShowIf("useAnimationCurve")] [AllowNesting] public AnimationCurve curve;

        public TweenSettings(float aDuration, Vector3 aValue, Ease aEase)
        {
            duration = aDuration;
            value = aValue;
            ease = aEase;
        }

        public TweenSettings(float aDuration, float aFloatValue, Ease aEase)
        {
            duration = aDuration;
            floatValue = aFloatValue;
            useFloatValue = true;
            ease = aEase;
        }

        public TweenSettings(float aDuration, Vector3 aValue, float aFloatValue, bool aUseLoop, LoopType aLoopType, int aLoopsCount, Ease aEase)
        {
            duration = aDuration;
            value = aValue;
            floatValue = aFloatValue;
            useFloatValue = aFloatValue > 0;
            useLoop = aUseLoop;
            loopType = aLoopType;
            loopsCount = aLoopsCount;
            ease = aEase;
        }
    }
}