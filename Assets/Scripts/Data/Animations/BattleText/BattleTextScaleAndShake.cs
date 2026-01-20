using DG.Tweening;
using System;
using TMPro;
using UnityEngine;

namespace TopCore
{
    [CreateAssetMenu(menuName = "Data/Animations/BattleText/BattleTextScaleAndShake")]
    public class BattleTextScaleAndShake : ScriptableObject, IBattleTextAnimation
    {
        [Header("Scale")]
        public float scaleDuration = 0.2f;
        public float scaleValue = 1.5f;
        public float scaleEndValue = 1f;
        public Ease scaleEase = Ease.OutCirc;
        [Header("Shake")]
        public float shakeDuration = 1f;
        public float shakeStrength = 1f;
        public Ease moveEase = Ease.OutCirc;
        [Header("Fade")]
        public float fadeDuration = 0.3f;
        public Ease fadeEase = Ease.InSine;

        public Sequence Show(TMP_Text item, Action callback)
        {
            item.DOKill();
            item.transform.DOKill();

            var sequence = DOTween.Sequence();
            item.color = item.color.GetChangedAlpha(1f);
            var originScale = item.transform.localScale;
            item.transform.localScale = Vector3.zero;
            sequence.Append(item.transform.DOScale(originScale * scaleValue, scaleDuration / 2f).SetEase(scaleEase));
            if (scaleValue != 1f)
            {
                sequence.Append(item.transform.DOScale(originScale * scaleEndValue, scaleDuration / 2f).SetEase(scaleEase));
            }
            sequence.Append(DOTween.Shake(()=> item.transform.localScale, x=> item.transform.localScale = new Vector3(x.x, x.x, 1f), shakeDuration, shakeStrength, 10, 45, false));
            sequence.Insert(0, item.DOFade(0f, fadeDuration).SetDelay(scaleDuration + shakeDuration - fadeDuration).SetEase(fadeEase));
            sequence.OnComplete(callback.Invoke);
            return sequence;
        }
    }
}