using DG.Tweening;
using TopCore;
using UnityEngine;

namespace StandaloneHumster
{
    public class SlidePanelElement : MonoBehaviour
    {
        public TweenSettings showMoveTween;
        public TweenSettings showFadeTween;

        public TweenSettings hideMoveTween;
        public TweenSettings hideFadeTween;

        public RectTransform innerContainer;
        public float heightMargin = 170;
        
        private CanvasGroup _canvasGroup;
        private Sequence _sequence;
        private RectTransform _rectTransform;
        private float _height;
        private bool _isInitialized;

        private void Awake()
        {
                Initialize();
        }

        public void Show(bool instant)
        {
            _sequence?.Kill();
            if (instant)
            {
                gameObject.SetActive(true);
                _rectTransform.anchoredPosition = Vector2.zero;
                _canvasGroup.alpha = 1f;
            }
            else
            {
                gameObject.SetActive(true);
                _rectTransform.anchoredPosition = new Vector2(0f, -_height);
                _canvasGroup.alpha = 0;
                _sequence = DOTween.Sequence();
                _sequence.Join(_rectTransform.DoAnchorPos(Vector2.zero, showMoveTween));
                _sequence.Join(_canvasGroup.DoFade(1f, showFadeTween));
            }
        }

        public void Hide(bool instant)
        {
            if (_rectTransform == null)
            {
                Initialize();
            }
            if (instant)
            {
                _rectTransform.anchoredPosition = new Vector2(0f, -_height);
                _canvasGroup.alpha = 0f;
                gameObject.SetActive(false);
            }
            else
            {
                gameObject.SetActive(true);
                _sequence?.Kill();
                _sequence = DOTween.Sequence();
                _sequence.Join(_rectTransform.DoAnchorPos(new Vector2(0f, -_height), hideMoveTween).SetRelative(true));
                _sequence.Join(_canvasGroup.DoFade(0f, hideFadeTween));
                _sequence.OnComplete(() => gameObject.SetActive(false));
            }
        }

        public void SetContentHeight(float height)
        {
            _rectTransform.SetHeight(height + heightMargin);
        }

        private void Initialize()
        {
            if (_isInitialized)
            {
                return;
            }
            _canvasGroup = GetComponent<CanvasGroup>();
            _rectTransform = GetComponent<RectTransform>();
            _height = _rectTransform.rect.height;
            _isInitialized = true;
        }
    }
}