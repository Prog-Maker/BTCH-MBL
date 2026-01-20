using System;
using DG.Tweening;
using I2.Loc;
using NaughtyAttributes;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TopCore
{
    /// <summary>
    ///     ProgressBar v.1.0.0 | 01.01.2023
    ///     Универсальный прогресс бар для UI
    /// </summary>
    /// History
    /// v.1.1.0 - добавил тип отображения информации в текстовом поле
    public class ProgressBarUI : ProgressBarBase
    {
        #region Inner Classes

        public enum ProgressTextType
        {
            None = 0,
            MinMax = 1,
            Value = 2,
            Percent = 3
        }

        #endregion Inner Classes

        #region Public Variables

        public Image progressBack;
        public Image progressForward;
        public Image backgroundImage;
        public float backgroundLockedAlpha = 0.5f;
        public ProgressTextType progressTextType;
        [HideIf(nameof(progressTextType), ProgressTextType.None)] public TMP_Text progressText;
        [HideIf(nameof(progressTextType), ProgressTextType.None)] public LocalizedString progressTextPrefix;
        public TMP_Text nameText;

        public bool useGradient;
        [ShowIf("useGradient")] public Gradient gradient;

        public TweenSettings tweenSettings;

        #endregion Public Variables

        #region Private Variables

        private CanvasGroup _canvasGroup;

        #endregion Private Variables

        #region Unity Calls

        private void Awake()
        {
            _canvasGroup = GetComponent<CanvasGroup>();
        }

        private void OnDisable()
        {
            KillTweens();
        }

        private void OnDestroy()
        {
            KillTweens();
        }

        #endregion Unity Calls

        #region Public Methods

        public override ProgressBarBase Show()
        {
            gameObject.SetActive(true);
            if (nameText != null)
            {
                nameText.gameObject.SetActive(false);
            }

            return this;
        }

        public override ProgressBarBase Hide()
        {
            gameObject.SetActive(false);
            return this;
        }

        public override ProgressBarBase ResetBar()
        {
            progressBack.fillAmount = 1f;
            progressForward.fillAmount = 1f;
            UpdateVisibility();
            return this;
        }

        public override ProgressBarBase ShowProgressText(bool value)
        {
            if (progressTextType == ProgressTextType.None)
            {
                return this;
                ;
            }

            if (progressText != null)
            {
                progressText.gameObject.SetActive(value);
            }

            return this;
        }

        public override ProgressBarBase SetName(string text)
        {
            nameText.gameObject.SetActive(true);
            nameText.text = text;
            return this;
        }

        public override ProgressBarBase SetValue(float value, bool instant = false)
        {
            if (progressForward == null || progressBack == null)
            {
                return this;
            }

            KillTweens();

            if (instant)
            {
                progressBack.fillAmount = value;
                progressForward.fillAmount = value;
                if (useGradient)
                {
                    progressForward.color = gradient.Evaluate(value);
                }

                return this;
            }

            if (progressBack.fillAmount > value) //Increase
            {
                progressForward.fillAmount = value;
                progressBack.DOFillAmount(value, tweenSettings.duration).SetEase(tweenSettings.ease).SetUpdate(true);
                if (useGradient)
                {
                    progressForward.DOColor(gradient.Evaluate(value), tweenSettings.duration).SetEase(tweenSettings.ease).SetUpdate(true);
                }
            }

            if (progressBack.fillAmount < value) //Decrease
            {
                progressBack.fillAmount = value;
                progressForward.DOFillAmount(value, tweenSettings.duration).SetEase(tweenSettings.ease).SetUpdate(true);
                if (useGradient)
                {
                    progressForward.DOColor(gradient.Evaluate(value), tweenSettings.duration).SetEase(tweenSettings.ease).SetUpdate(true);
                }
            }

            UpdateVisibility(value);
            return this;
        }

        public override ProgressBarBase SetValue(int current, int max, bool instant = false)
        {
            if (progressText != null)
            {
                switch (progressTextType)
                {
                    case ProgressTextType.None:
                        break;

                    case ProgressTextType.MinMax:
                        progressText.text =  $"{progressTextPrefix} {current}/{max}";
                        break;

                    case ProgressTextType.Value:
                        progressText.text = $"{current}";
                        break;

                    case ProgressTextType.Percent:
                        float percent = (float)current / max * 100f;
                        progressText.text = $"{Mathf.RoundToInt(percent)}%";
                        break;

                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }

            SetValue((float)current / max, instant);
            return this;
        }



        public override ProgressBarBase SetColor(Color color)
        {
            progressForward.color = color;
            return this;
        }

        public void LockBar(bool value)
        {
            if (progressBack != null)
            {
                progressBack.gameObject.SetActive(!value);
            }

            if (progressForward != null)
            {
                progressForward.gameObject.SetActive(!value);
            }

            //if (progressText != null)
            //{
            //    progressText.gameObject.SetActive(!value);
            //}

            if (backgroundImage != null)
            {
                backgroundImage.SetAlpha(value ? backgroundLockedAlpha : 1f);
            }
        }

        #endregion Public Methods

        #region Private Methods

        private void UpdateVisibility(float value = 1f)
        {
            if (!hideWhenFull)
            {
                return;
            }

            bool progressFull = progressBack.fillAmount == 1f && progressForward.fillAmount == 1f && value == 1f;
            _canvasGroup.alpha = progressFull ? 0f : 1f;
        }

        protected override void KillTweens()
        {
            //Debug.Log($"ProgressBarDouble: KillTweens");
            if (progressBack != null)
            {
                progressBack.DOKill(true);
            }

            if (progressForward != null)
            {
                progressForward.DOKill(true);
            }
        }

        #endregion Private Methods


    }
}