using DG.Tweening;
using System;
using TMPro;
using UnityEngine;

namespace TopCore
{
    [CreateAssetMenu(menuName = "Data/Animations/BattleText/BattleTextScaleAndMoveUp")]
    public class BattleTextScaleAndMoveUp : ScriptableObject, IBattleTextAnimation
    {
        [Header("Scale")]
        public float scaleDuration = 0.2f;
        public float scaleValue = 1.5f;
        public Ease scaleEase = Ease.OutCirc;
        [Header("Move")]
        public float moveDuration = 1f;
        public float moveHeight = 50f;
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
                sequence.Append(item.transform.DOScale(originScale, scaleDuration / 2f).SetEase(scaleEase));
            }

            sequence.Append(item.transform.DOBlendableLocalMoveBy(new Vector3(0f, moveHeight, 0f), moveDuration).SetEase(moveEase));
            sequence.Insert(0, item.DOFade(0f, fadeDuration).SetDelay(scaleDuration + moveDuration - fadeDuration).SetEase(fadeEase));
            sequence.OnComplete(callback.Invoke);
            return sequence;
        }
    }
}