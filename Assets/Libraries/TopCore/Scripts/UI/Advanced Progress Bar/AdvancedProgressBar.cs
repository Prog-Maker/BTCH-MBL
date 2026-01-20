using System;
using System.Collections.Generic;
using I2.Loc;
using NaughtyAttributes;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace StandaloneHumster
{
    public class AdvancedProgressBar : MonoBehaviour
    {
        public bool constantWidth;
        [ShowIf(nameof(constantWidth))] public float partLength;
        public Mask progress;
        public RectTransform fillImage;

        [Tooltip("First, middle, last parts")]
        public bool fillNextPartWithGreen;
        [ShowIf(nameof(fillNextPartWithGreen))] public Image greenPartImage;
        [ShowIf(nameof(fillNextPartWithGreen))] public float greenPartSideOffset = 4f;
        [ShowIf(nameof(fillNextPartWithGreen))] public Sprite[] greenParts;
        public RectTransform dividerImage;
        public RectTransform dividersContainer;
        public TMP_Text progressText;
        public LocalizedString progressTextPrefixTerm;

        private RectTransform _rectTransform;
        private int _maxValue;
        private float _halfDividerWidth;
        private float _partLength;
        private readonly List<Image> _greenParts = new();
        private void Awake()
        {
            _rectTransform = GetComponent<RectTransform>();
            dividerImage.gameObject.SetActive(false);
            _halfDividerWidth = dividerImage.sizeDelta.x / 2f;
            greenPartImage.gameObject.SetActive(false);
        }

        public AdvancedProgressBar Prepare(int maxValue)
        {
            if (_maxValue == maxValue)
            {
                return this;
            }

            if (!_rectTransform)
            {
                return this;
            }
            _partLength = constantWidth ? partLength : _rectTransform.sizeDelta.x / maxValue;
            _maxValue = maxValue;
            float progressWidth = _partLength * maxValue;
            _rectTransform.SetWidth(progressWidth);
            progress.rectTransform.SetWidth(progressWidth);
            fillImage.SetWidth(progressWidth);
            greenPartImage.rectTransform.SetWidth(_partLength);

            dividersContainer.DestroyChildren();

            for (int i = 1; i <= maxValue; i++)
            {
                var divider = Instantiate(dividerImage, dividersContainer);
                divider.anchoredPosition = new Vector2(i * _partLength - _halfDividerWidth, dividerImage.anchoredPosition.y);
                divider.gameObject.SetActive(true);
            }

            //SetValue(0, 0);
            return this;
        }

        public void SetValue(int value, int value2)
        {
             float width = _partLength * value;
            progress.rectTransform.SetWidth(width);
            if (fillNextPartWithGreen)
            {
                UpdateGreenPart(value, value + value2);
            }

            progressText.text = $"{progressTextPrefixTerm} {value}/{_maxValue}";
        }

        private void UpdateGreenPart(int value, int value2)
        {
            DestroyGreenParts();
            if (value == _maxValue)
            {
                return;
            }

            if (value2 > _maxValue)
            {
                value2 = _maxValue;
            }
            for (int i = value; i < value2; i++)
            {
                int partIndex = UpdateGreenPartIndex(i);
                var greenPart = Instantiate(greenPartImage, greenPartImage.transform.parent);
                _greenParts.Add(greenPart);
                greenPart.gameObject.SetActive(true);
                greenPart.sprite = greenParts[partIndex];
                switch (partIndex)
                {
                    case 0:
                        greenPart.rectTransform.SetWidth(_partLength - greenPartSideOffset);
                        greenPart.rectTransform.anchoredPosition = new Vector2(i * _partLength + greenPartSideOffset, greenPart.rectTransform.anchoredPosition.y);
                        break;

                    case 1:
                        greenPart.rectTransform.SetWidth(_partLength);
                        greenPart.rectTransform.anchoredPosition = new Vector2(i * _partLength, greenPart.rectTransform.anchoredPosition.y);
                        break;

                    case 2:
                        greenPart.rectTransform.SetWidth(_partLength - greenPartSideOffset);
                        greenPart.rectTransform.anchoredPosition = new Vector2(i * _partLength, greenPart.rectTransform.anchoredPosition.y);
                        break;
                } 
            }
            return;
            void DestroyGreenParts()
            {
                foreach (var greenPart in _greenParts)
                {
                    Destroy(greenPart.gameObject);
                }
                _greenParts.Clear();
            }
        }

        private int UpdateGreenPartIndex(int value)
        {
            if (greenParts.Length != 3)
            {
                throw new Exception("Nedd fill greenParts");
            }

            if (value == 0)
            {
                return 0;
            }

            if (value == _maxValue - 1)
            {
                return 2;
            }

            return 1;
        }
    }
}