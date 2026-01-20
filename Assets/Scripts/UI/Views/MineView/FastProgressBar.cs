using DG.Tweening;
using TopCore;
using UnityEngine;
using UnityEngine.UI;

namespace StandaloneHumster
{
    public class FastProgressBar : MonoBehaviour
    {
        public RawImage image;
        public TweenSettings moveTextoreTween;

        private Tween _tween;

        private void OnEnable()
        {
            StartAminate();
        }

        private void OnDisable()
        {
            _tween.Kill();
        }

        private void StartAminate()
        {
            _tween.Kill();
            var uvRect = image.uvRect;
            uvRect.position = Vector3.zero;
            image.uvRect = uvRect;
            float offset = 1f;
            _tween = DOTween.To(() => offset, x => offset = x, 0f, moveTextoreTween.duration)
                            .SetEase(moveTextoreTween.ease)
                            .SetLoops(moveTextoreTween.loopsCount, moveTextoreTween.loopType)
                            .OnUpdate(() =>
                            {
                                uvRect.position = new Vector2(offset, 0f);
                                image.uvRect = uvRect;
                            });
        }
    }
}