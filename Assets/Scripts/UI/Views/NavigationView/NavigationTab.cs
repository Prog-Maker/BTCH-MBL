using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace TopCore.UI
{
    public class NavigationTab : MonoBehaviour
    {
        public event Action<int> EventClick;

        public Button button;
        public Image highlightImage;
        public Image buttonTopImage;
        public Image iconImage;
        public GameObject lockedPanel;
        public TMP_Text labelText;
        public TMP_Text lockedText;
        public bool canClickInactive;

        public RectTransform linePosition;
        public RectTransform indicatorPosition;

        public TweenSettings highlightTween;
        public TweenSettings clickScaleTween;
        public bool applyColorToIcon = true;
        public Color activeColor = Color.white;
        public Color inactiveColor = Color.white;

        public bool isLocked => lockedPanel.activeSelf;

        private int _index;
        private GameNotificationUi _gameNotificationUi;
        private bool _isActive;
        private void Awake()
        {
            _gameNotificationUi = GetComponentInChildren<GameNotificationUi>();
            highlightImage.SetAlpha(0f);
            SetLocked(false);
        }

        private void OnEnable()
        {
            button.onClick.AddListener(ClickHandler);
        }

        private void OnDisable()
        {
            button.onClick.RemoveListener(ClickHandler);
        }

        public void SetLabelText(string text)
        {
            labelText.text = text;
        }

        public void SetIndex(int index)
        {
            _index = index;
        }

        public void Activate(bool value, bool instant)
        {
            //Debug.Log($"NavigationTab: Activate value = {value} labelText = {labelText.text} gameobject ={gameObject.name}");
            _isActive = value;
            highlightImage.DOKill();
            labelText.DOKill();
            iconImage.DOKill();
            buttonTopImage.DOKill();
            if (instant)
            {
                labelText.color = value ? activeColor : inactiveColor;
                if (applyColorToIcon)
                {
                    iconImage.color = value ? activeColor : inactiveColor;
                }

                buttonTopImage.SetAlpha(value ? 0f : 1f);
                highlightImage.SetAlpha(value ? 1f : 0f);
            }
            else
            {
                labelText.DOColor(value ? activeColor : inactiveColor, highlightTween.duration).SetEase(highlightTween.ease);
                if (applyColorToIcon)
                {
                    iconImage.DOColor(value ? activeColor : inactiveColor, highlightTween.duration).SetEase(highlightTween.ease);
                }

                buttonTopImage.DOFade(value ? 0f : 1f, highlightTween.duration).SetEase(highlightTween.ease);
                if (value)
                {
                    highlightImage.DOFade(1f, highlightTween.duration).SetEase(highlightTween.ease);
                }
                else
                {
                    highlightImage.DOFade(0f, highlightTween.duration).SetEase(highlightTween.ease);
                }  
            }


            //labelText.color = value ? activeTextColor : inactiveTextColor;
            //highlightImage.SetAlpha(value ? 1f : 0f); 
            if (value && _gameNotificationUi != null)
            {
                _gameNotificationUi.Hide();
            }
        }

        public void SetLocked(bool value, int unlockLevel = -1)
        {
            SetLocked(value, $"Level {unlockLevel}");
        }

        public void SetLocked(bool value, string label)
        {
            labelText.gameObject.SetActive(!value);
            button.interactable = !value;

            lockedText.text = label;
            lockedPanel.SetActive(value);
        }

        private void ClickHandler()
        {
            if (!canClickInactive && _isActive)
            {
                return;
            }
            transform.DOKill();
            transform.localScale = Vector3.one;
            transform.DoScale(clickScaleTween.value, clickScaleTween).SetUpdate(true);
            EventClick?.Invoke(_index);
        }
    }
}