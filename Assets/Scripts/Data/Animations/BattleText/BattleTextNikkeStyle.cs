using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using Random = UnityEngine.Random;

namespace TopCore
{
    [CreateAssetMenu(fileName = "BattleTextNikkeStyle", menuName = "Data/Animations/BattleText/BattleTextNikkeStyle")]
    public class BattleTextNikkeStyle : ScriptableObject, IBattleTextAnimation
    {
        public int frontSortLayerIndex = 12;
        public int backSortLayerIndex = 11;
        public float spawnOffset = 30f;
        public float spawnAngle = 30f;
        public float alpha = 0.6f;
        public int vibrato = 5;
        public Vector3 smallScale = new(1.5f, 1.5f, 1.5f);
        public Vector3 bigScale = new(1.5f, 1.5f, 1.5f);

        public TweenSettings firstMove;
        public TweenSettings firstScale;
        public TweenSettings shake;
        public TweenSettings secondMove;

        public Sequence Show(TMP_Text item, Action callback)
        {
            item.DOKill();
            item.transform.DOKill();
            ((TextMeshPro)item).sortingOrder = frontSortLayerIndex;
            var sequence = DOTween.Sequence();
            item.color = item.color.GetChangedAlpha(1f);
            item.transform.localScale = bigScale;

            void ScaleAndFade()
            {
                item.transform.localScale = smallScale;
                item.alpha = alpha;
                ((TextMeshPro)item).sortingOrder = backSortLayerIndex;
            }

            item.rectTransform.anchoredPosition += new Vector2(0f, spawnOffset);
            var pos = item.rectTransform.anchoredPosition + InsideArc();

            sequence.Append(item.rectTransform.DoAnchorPos(pos, firstMove).OnComplete(ScaleAndFade));
            sequence.Append(item.rectTransform.DOShakeAnchorPos(shake.duration, shake.floatValue, vibrato, fadeOut: false));
            sequence.Append(item.rectTransform.DoAnchorPos(pos + new Vector2(0f, secondMove.floatValue), secondMove));

            float scaleHideTime = firstMove.duration + firstScale.duration + shake.duration;
            sequence.Insert(scaleHideTime, item.rectTransform.DOScale(new Vector3(0f, item.rectTransform.localScale.y, 1f), secondMove.duration).SetEase(secondMove.ease)); //.SetDelay(secondMove.duration / 3f)

            sequence.OnComplete(callback.Invoke);
            return sequence;
        }

        private Vector2 InsideArc()
        {
            var targetDir = Quaternion.AngleAxis(Random.Range(-spawnAngle, spawnAngle), Vector3.forward) * new Vector3(0f, firstMove.floatValue, 0f);
            //Debug.Log($"targetDir = {targetDir}");
            return targetDir;
        }
    }
}