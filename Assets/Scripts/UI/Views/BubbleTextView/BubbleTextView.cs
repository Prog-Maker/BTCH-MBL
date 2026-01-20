using System;
using System.Linq;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TopCore.UI
{
    public class BubbleTextView : MonoBehaviour
    {
        [Serializable]
        public class BubbleSetting
        {
            public BubbleSideEnum side;
            public Sprite sprite;
            public Vector2 pivot;
        }

        public event Action OnHideComplete;

        #region Public Variables

        public BubbleSetting[] bubbleSettings;
        public float showHideDuration = 0.15f;
        public TMP_Text bubbleText;
        public Image bubbleImage;
        public CanvasGroup bubbleGroup;
        public bool isVisible { get; private set; }

        #endregion Public Variables

        #region Private Variables

        private Color _textColor;
        private FontStyles _fontStyles;
        private float _fontSize;
        private Transform _target;
        private Vector2 _offset;

        #endregion Private Variables

        #region Public Methods

        private void Awake()
        {
            _textColor = bubbleText.color;
            _fontStyles = bubbleText.fontStyle;
            _fontSize = bubbleText.fontSize;
        }

        private void Update()
        {
            if (_target != null)
            {
                bubbleGroup.transform.position = _target.position + (Vector3)_offset;
            }
        }

        public void Show(Vector3 position)
        {
            bubbleGroup.transform.position = position;
            Show();
        }

        
        public void Show(Vector2 position)
        {
            bubbleGroup.GetComponent<RectTransform>().anchoredPosition = position;
            Show();
        }

        public void Show(Transform target, Vector2 offset)
        {
            _target = target;
            _offset = offset;
            Show();
        }

        private void Show()
        {
            bubbleGroup.alpha = 0f;
            bubbleGroup.gameObject.SetActive(true);
            bubbleGroup.DOFade(1f, showHideDuration).SetEase(Ease.InSine).SetUpdate(true);
            isVisible = true;
        }

        public void Hide(bool instant)
        {
            isVisible = false;
            if (instant)
            {
                bubbleGroup.gameObject.SetActive(false);
                Reset();
                OnHideComplete?.Invoke();
            }
            else
            {
                bubbleGroup.DOFade(0f, showHideDuration).SetEase(Ease.InSine).SetUpdate(true).OnComplete(() =>
                {
                    bubbleGroup.gameObject.SetActive(false);
                    Reset();
                    OnHideComplete?.Invoke();
                });
            }
        }

        public void SetText(string text)
        {
            bubbleText.text = text;
        }

        public void SetFont(int fontSize, Color fontColor, FontStyles fontStyles)
        {
            bubbleText.fontSize = fontSize;
            bubbleText.color = fontColor;
            bubbleText.fontStyle = fontStyles;
        }

        public void SetFontSize(int fontSize)
        {
            bubbleText.fontSize = fontSize;
        }

        public void SetFontColor(Color fontColor)
        {
            bubbleText.color = fontColor;
        }

        public void SetFontStyles(FontStyles fontStyles)
        {
            bubbleText.fontStyle = fontStyles;
        }

        public void SetBubbleSide(BubbleSideEnum side)
        {
            var bubbleSetting = bubbleSettings.FirstOrDefault(b => b.side == side);
            if (bubbleSetting == null)
            {
                return;
            }

            bubbleImage.sprite = bubbleSetting.sprite;
            ((RectTransform)bubbleGroup.transform).pivot = bubbleSetting.pivot;
        }

        public void Reset()
        {
            bubbleText.color = _textColor;
            bubbleText.fontStyle = _fontStyles;
            bubbleText.fontSize = _fontSize;
            ;
            _target = null;
            _offset = Vector2.zero;
            SetBubbleSide(BubbleSideEnum.Bottom);
        }

        #endregion Public Methods
    }

    public enum BubbleSideEnum
    {
        Left = 0,
        Right = 1,
        Bottom = 2,
    }
}