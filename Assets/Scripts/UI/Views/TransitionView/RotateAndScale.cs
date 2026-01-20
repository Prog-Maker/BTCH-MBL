using DG.Tweening;
using UnityEngine;

namespace TopCore.UI
{
    public class RotateAndScale : MonoBehaviour
    {
        public float rotateAngle = -90f;
        public float rotateDuration = 1f;
        public Ease rotateEase = Ease.InCirc;
        public float scaleValue = 1.2f;
        public float scaleDuration = 1.0f;
        public Ease scaleEase = Ease.InCirc;

        private void OnEnable()
        {
            StartMove();
        }

        private void OnDisable()
        {
            StopMove();
        }

        private void StartMove()
        {
            transform.DOBlendableLocalRotateBy(new Vector3(0f, 0f, rotateAngle), rotateDuration).SetEase(rotateEase).SetLoops(-1, LoopType.Incremental).SetUpdate(true);
            transform.DOScale(Vector3.one * scaleValue, scaleDuration).SetEase(scaleEase).SetLoops(-1, LoopType.Yoyo).SetUpdate(true);
        }

        private void StopMove()
        {
            transform.DOKill();
        }
    }
}