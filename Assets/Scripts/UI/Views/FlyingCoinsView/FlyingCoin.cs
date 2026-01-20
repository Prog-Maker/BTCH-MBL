using System;
using DG.Tweening;
using UnityEngine;
using Random = UnityEngine.Random;

namespace TopCore.UI
{
    public class FlyingCoin : MonoBehaviour
    {
        public RectTransform model;
        public TweenSettings spawnScaleTween;
        public TweenSettings spawnMoveTween;
        public TweenSettings spawnRotateTween;
        public Vector2 spawnRadiusRange;
        public TweenSettings shakeTween;
        public TweenSettings jumpToTargetTween;
        public TweenSettings modelMoveTween;

        public bool isFree { get; private set; }

        #region Unity Calls

        private RectTransform _transform;

        protected void Awake()
        {
            _transform = (RectTransform)transform;
        }

        #endregion Unity Calls

        public void Spawn(Vector2 spawnPosition, Vector2 targetPosition, Action coinMoveCompleted)
        {
            isFree = false;
            gameObject.SetActive(true);
            _transform.rotation = Quaternion.identity;
            _transform.anchoredPosition = spawnPosition;
            var rotateValue = new Vector3(Random.Range(-spawnRotateTween.value.x, spawnRotateTween.value.x),
                                          Random.Range(-spawnRotateTween.value.y, spawnRotateTween.value.y),
                                          Random.Range(-spawnRotateTween.value.z, spawnRotateTween.value.z));
            _transform.localScale = Vector3.zero;
            _transform.DoScale(Vector3.one, spawnScaleTween).SetUpdate(true);
            var spawnPos = spawnPosition + RandomPointOnUnitCircle(spawnRadiusRange);
            _transform.DoAnchorPos(spawnPos, spawnMoveTween).SetUpdate(true).OnComplete(MoveToTarget);

            return;

            void MoveToTarget()
            {
                _transform.DOShakeAnchorPos(shakeTween.duration, shakeTween.floatValue).SetEase(shakeTween.ease).SetUpdate(true);
                _transform.DoAnchorPos(targetPosition, jumpToTargetTween).SetUpdate(true).OnComplete(MoveCompleted);
                _transform.DoLocalRotate(rotateValue, spawnRotateTween).SetUpdate(true);
                var modelMoveTarget = new Vector2(Random.Range(-modelMoveTween.value.x, modelMoveTween.value.x), Random.Range(-modelMoveTween.value.y, modelMoveTween.value.y));
                model.DoAnchorPos(modelMoveTarget, modelMoveTween).SetUpdate(true);
            }

            void MoveCompleted()
            {
                coinMoveCompleted?.Invoke();
                _transform.DOKill();
                gameObject.SetActive(false);
                isFree = true;
            }
        }

        public static Vector2 RandomPointOnUnitCircle(Vector2 radiusRamge)
        {
            float angle = Random.Range(0f, Mathf.PI * 2);
            float x = Mathf.Sin(angle) * radiusRamge.GetRandom();
            float y = Mathf.Cos(angle) * radiusRamge.GetRandom();

            return new Vector2(x, y);
        }
    }
}