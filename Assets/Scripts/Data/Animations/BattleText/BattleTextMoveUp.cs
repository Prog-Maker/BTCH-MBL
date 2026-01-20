using DG.Tweening;
using System;
using TMPro;
using UnityEngine;

namespace TopCore
{
    [CreateAssetMenu(menuName = "Data/Animations/BattleText/BattleTextMoveUp")]
    public class BattleTextMoveUp : ScriptableObject, IBattleTextAnimation
    {
        public float duration = 1f;
        public float moveHeight = 0.5f;
        public Ease moveEase = Ease.InCirc;
        public float fadeDuration = 0.3f;
        public Ease fadeEase = Ease.InSine;

        public Sequence Show(TMP_Text item, Action callback)
        {
            item.DOKill();
            item.color = item.color.GetChangedAlpha(1f);
            var sequence = DOTween.Sequence();
            sequence.Append(item.transform.DOBlendableLocalMoveBy(new Vector3(0f, moveHeight, 0f), duration).SetEase(moveEase));
            sequence.Insert(0, item.DOFade(0f, fadeDuration).SetDelay(duration - fadeDuration).SetEase(fadeEase));
            sequence.OnComplete(callback.Invoke);
            return sequence;
        }
    }
}