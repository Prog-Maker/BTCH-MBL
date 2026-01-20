using System.Collections;
using Anthill.Inject;
using DG.Tweening;
using NaughtyAttributes;
using TopCore.Audio;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace TopCore
{
    public class ButtonEffects : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        private const float PRESSED_SCALE = 0.9f;
        private const float PRESSED_SCALE_LIGHT = 0.95f;
        private const float TWEEN_DURATION = 0.2f;
        private const Ease BACK_EASE = Ease.OutElastic;
        private const Ease BACK_EASE_LIGHT = Ease.OutBack;

        public ButtonEffectTypeEnum effectType;
        public bool disableSound;

        [HideIf("disableSound")]
        public string overrideClickSound;
        public bool disableAnimation;

        public bool allowMultipleClicks = true;

        [HideIf("allowMultipleClicks")]
        public float disableButtonInterval = 0.2f;

        public bool useHaptic;

        [ShowIf("useHaptic")]
        public VibrateType vibrateType = VibrateType.Selection;

        private Button _button;
        private Toggle _toggle;
        private Coroutine _enableButtonCoroutine;

        [Inject]
        protected SoundManager _soundManager;

        private bool _isPointerDown;

        private float pressedScale => effectType == ButtonEffectTypeEnum.Default ? PRESSED_SCALE : PRESSED_SCALE_LIGHT;

        private Ease backEase => effectType == ButtonEffectTypeEnum.Default ? BACK_EASE : BACK_EASE_LIGHT;

        private void Awake()
        {
            AntInject.Inject(this);
            _button = GetComponent<Button>();
            _toggle = GetComponent<Toggle>();
        }

        private void OnEnable()
        {
            AddHandlers();
        }

        private void OnDisable()
        {
            RemoveHandlers();
            TransitionToNormalState(true);
            if (_button != null && _enableButtonCoroutine != null)
            {
                _button.interactable = false;
            }
        }

        public void SetDown(bool instant)
        {
            _isPointerDown = true;
            EvaluateAndTransitionToSelectionState(instant);
        }

        #region EventSystems

        public virtual void OnPointerDown(PointerEventData eventData)
        {
            if ((uint)eventData.button > 0U)
            {
                return;
            }

            if (_button == null || !_button.interactable)
            {
                return;
            }

            _isPointerDown = true;
            EvaluateAndTransitionToSelectionState();
        }

        public virtual void OnPointerUp(PointerEventData eventData)
        {
            if ((uint)eventData.button > 0U)
            {
                return;
            }

            if (_button == null || !_button.interactable)
            {
                return;
            }

            _isPointerDown = false;
            EvaluateAndTransitionToSelectionState();
        }

        private void EvaluateAndTransitionToSelectionState(bool instant = false)
        {
            if (disableAnimation)
            {
                return;
            }

            if (!_button.IsActive() || !_button.IsInteractable())
            {
                return;
            }

            if (_isPointerDown)
            {
                TransitionToPressState(instant);
            }
            else
            {
                TransitionToNormalState(instant);
            }
        }

        private void TransitionToPressState(bool instant)
        {
            transform.DOKill();
            if (instant)
            {
                transform.localScale = Vector3.one * pressedScale;
            }
            else
            {
                transform.DOScale(Vector3.one * pressedScale, TWEEN_DURATION / 2f).SetEase(Ease.InSine).SetUpdate(true);
            }
        }

        private void TransitionToNormalState(bool instant)
        {
            transform.DOKill();
            if (instant)
            {
                transform.localScale = Vector3.one;
            }
            else
            {
                transform.localScale = Vector3.one * pressedScale;
                transform.DOScale(Vector3.one, TWEEN_DURATION).SetEase(backEase).SetUpdate(true);
            }
        }

        #endregion EventSystems

        #region Private Methods

        private void OnToggleClick(bool value)
        {
            PlayAudio();
        }

        private void OnButtonClick()
        {
            PlayAudio();
            if (!allowMultipleClicks)
            {
                _button.interactable = false;
                if (isActiveAndEnabled)
                {
                    _enableButtonCoroutine = StartCoroutine(EnableButtonAfterDelay(disableButtonInterval));
                }
            }

            if (useHaptic)
            {
                SimpleHaptic.Vibrate(vibrateType);
            }
        }

        private IEnumerator EnableButtonAfterDelay(float delay)
        {
            yield return new WaitForSeconds(delay);
            _button.interactable = true;
        }

        private void PlayAudio()
        {
            if (disableSound)
            {
                return;
            }

            _soundManager.PlayAudioClip(string.IsNullOrEmpty(overrideClickSound) ? "button_click" : overrideClickSound);
        }

        private void AddHandlers()
        {
            if (_button != null)
            {
                _button.onClick.AddListener(OnButtonClick);
            }

            if (_toggle != null)
            {
                _toggle.onValueChanged.AddListener(OnToggleClick);
            }
        }

        private void RemoveHandlers()
        {
            if (_button != null)
            {
                _button.onClick.RemoveListener(OnButtonClick);
            }

            if (_toggle != null)
            {
                _toggle.onValueChanged.RemoveListener(OnToggleClick);
            }
        }

        #endregion Private Methods
    }

    public enum ButtonEffectTypeEnum
    {
        Default = 0,
        Light = 1,
        //Rotate = 2
    }
}