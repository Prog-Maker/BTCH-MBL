using Anthill.Inject;
using DG.Tweening;
using NaughtyAttributes;
using TMPro;
using TopCore.Audio;
using UnityEngine;
using UnityEngine.UI;

namespace TopCore
{
    /// <summary>
    /// IntVariableElement v.1.0.0 | 23.01.2024
    /// Скрипт для визуального отображения сохраняемой переменной
    /// </summary>
    public class IntVariableElement : MonoBehaviour
    {
        public CurrencyNameEnum currencyName;
        public IntVariable intVariable;

        [Header("Base")]
        public bool rounded;
        public Image icon;
        public TMP_Text countText;

        public bool animateOnChange;
        [ShowIf("animateOnChange")] public ParticleSystem effect;
        [ShowIf("animateOnChange")] public TweenSettings iconScaleTween;

        public bool animateTextOnChange;
        [ShowIf("animateTextOnChange")] public TweenSettings textAnimateTween;    
        
        public bool showProgress;
        [ShowIf("showProgress")] public Image progressImage;
        [ShowIf("showProgress")] public TweenSettings progressTween;   


        #region Private Variables
        [Inject] private SoundManager _soundManager;
        private long _lastValue = -1;
        private Tween _textAnimateTween;
        #endregion Private Variables


        #region Unity Calls

        private void Awake()
        {
            this.InjectMono();
        }

        private void OnEnable()
        {
            intVariable.EventDataChanged += UpdateUI;
            UpdateUI();
        }

        private void OnDisable()
        {
            intVariable.EventDataChanged -= UpdateUI;
        }

        #endregion Unity Calls

        /// <summary>
        /// Проиграть анимацию 
        /// </summary>
        /// <param name="playCollectSound">Проигрыват звук</param>
        public void Animate(bool playCollectSound = true)
        {
            if (!animateOnChange)
            {
                return;
            }
            icon.transform.DOKill();
            icon.transform.localScale = Vector3.one;
            icon.transform.DoScale(iconScaleTween.value, iconScaleTween);
            if (effect != null)
            {
                effect.Play();
            }

            if (!playCollectSound)
            {
                return;
            }

            if (_soundManager == null)
            {
                AntInject.Inject(this);
            }

            if (_soundManager != null)
            {
                _soundManager.PlayAudioClip(GameWallet.GetCurrencySound(currencyName), 0.5f);
            }
        }

        /// <summary>
        /// Изменить значение переменной с анимацией текста (даже если animateTextOnChange выключен)
        /// </summary>
        /// <param name="value"></param>
        /// <param name="tweenDuration"></param>
        public void AddValue(int value, float tweenDuration = 0f)
        {
            if (tweenDuration == 0f)
            {
                intVariable.value += value;
            }
            else
            {
                long curValue = intVariable.value;
                long toValue = intVariable.value + value;

                void UpdateText()
                {
                    countText.text = curValue.ToString();
                }

                void Save()
                {
                    intVariable.value += value;
                }

                DOTween.To(() => curValue, x => curValue = x, toValue, tweenDuration).OnUpdate(UpdateText).OnComplete(Save);
            }
        }

        #region Events Handlers

        protected void UpdateUI()
        {
            if (showProgress)
            {
                //TODO добавить DOFillAmount для TweenSettings
                //TODO удалить IntVariable, а оставтиь только LongVariable 
                //float fillAmount = (float)intVariable.value / maxValue;
                //progressImage.DOFillAmount(fillAmount, CHANGE_DURATION).SetEase(Ease.InSine);
            }

            if (!animateTextOnChange || _lastValue == -1)
            {
                countText.text = rounded ? intVariable.value.Round() : intVariable.value.ToString();
            }
            else
            {
                if (_textAnimateTween != null)
                {
                    _textAnimateTween.Kill(true);
                    _textAnimateTween = null;
                }

                long curValue = _lastValue;
                long toValue = intVariable.value;

                void UpdateText()
                {
                    countText.text = rounded ? curValue.Round() : curValue.ToString();
                }

                _textAnimateTween = DOTween.To(() => curValue, x => curValue = x, toValue, textAnimateTween.duration).SetEase(textAnimateTween.ease).OnUpdate(UpdateText);
            }

            _lastValue = intVariable.value;
        }

        #endregion Events Handlers
    }
}