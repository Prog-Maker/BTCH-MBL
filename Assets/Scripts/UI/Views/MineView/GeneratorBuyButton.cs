using System;
using System.Collections;
using Anthill.Inject;
using DG.Tweening;
using TopCore;
using TopCore.Audio;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace StandaloneHumster
{
    public class GeneratorBuyButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        public event Action EventClick;
        public event Action EventClickInactive;

        public Image buttonImage;
        public Sprite lockedSprite;
        public Sprite defaultSprite;
        public Color defaultColor = Color.white;
        public Color pressedColor = Color.gray;
        public float startRepeatDelay = 0.5f;
        public float sendEventInterval = 0.1f;
        public string clickSoundName = "button_click";

        public int rankToHighlight;
        public TweenSettings scaleTween;

        private bool _isPressed;
        private bool? _interactable;
        [Inject] private SoundManager _soundManager;
        private PlayerData _playerData;

        private void Awake()
        {
            this.InjectMono();
            _playerData = Settings.Get<PlayerData>();
        }

        private void OnDisable()
        {
            transform.DOKill();
        }

        private void OnDestroy()
        {
            transform.DOKill();
        }

        public void SetInteractable(bool value)
        {
            if (_interactable != value)
            {
                TryAnimate(value);
            }

            _interactable = value;
            UpdateButtonState();
        }

        private void TryAnimate(bool value)
        {
            if (rankToHighlight <= 0 || rankToHighlight < _playerData.rank)
            {
                return;
            }

            if (!enabled)
            {
                return;
            }

            transform.DOKill();
            transform.localScale = Vector3.one;
            if (value)
            {
                transform.DoScale(scaleTween.value, scaleTween);
            }
        }

        #region IPointer Realisations

        public void OnPointerDown(PointerEventData eventData)
        {
            if (_interactable == false)
            {
                EventClickInactive?.Invoke();
                return;
            }

            _isPressed = true;
            UpdateButtonState();
            StartCoroutine(SendClickEvent());
            _soundManager.PlayAudioClip(clickSoundName);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            _isPressed = false;
            UpdateButtonState();
            StopCoroutine(SendClickEvent());
        }

        #endregion IPointer Realisations

        #region Private Methods

        private IEnumerator SendClickEvent()
        {
            EventClick?.Invoke();
            yield return new WaitForSeconds(startRepeatDelay);
            while (_isPressed)
            {
                yield return new WaitForSeconds(sendEventInterval);
                if (_interactable == false)
                {
                    yield break;
                }

                EventClick?.Invoke();
            }
        }

        private void UpdateButtonState()
        {
            if (_interactable == false)
            {
                buttonImage.sprite = lockedSprite;
            }
            else
            {
                buttonImage.sprite = defaultSprite;
                buttonImage.color = _isPressed ? pressedColor : defaultColor;
            }
        }

        #endregion Private Methods
    }
}