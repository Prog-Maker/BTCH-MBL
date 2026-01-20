using System;
using DG.Tweening;
using I2.Loc;
using NaughtyAttributes;
using TMPro;
using TopCore.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace TopCore
{
    public class AdButton : MonoBehaviour, IPointerClickHandler
    {
        #region Inner Classes

        [Flags]
        public enum ButtonBehaviourEnum
        {
            Hide = 1,
            ShowPreloader = 2,
            ShowHint = 4
        }

        public enum ButtonMode
        {
            None = 0,
            Panel = 1,
            TextAndIcon = 2
        }

        #endregion Inner Classes

        private const float CHECK_INTERVAL = 0.1f;

        public ButtonBehaviourEnum buttonBehaviour;
#if USE_I2_LOCALIZATION
        public LocalizedString labelTerm = "Labels/AdsNotReady";
#else
        public string label = "Ads Not Ready";
#endif

        public Button button;
        public ButtonMode buttonMode;
        [ShowIf(nameof(buttonMode), ButtonMode.Panel)] public CanvasGroup adPanel;
        [ShowIf(nameof(buttonMode), ButtonMode.Panel)] public TweenSettings adPanelTween = new(0.25f, Vector3.zero, Ease.InSine);
        [ShowIf(nameof(buttonMode), ButtonMode.Panel)] public bool hideButtonIfActive;
        [ShowIf(nameof(buttonMode), ButtonMode.TextAndIcon)] public Image adImage;
        [ShowIf(nameof(buttonMode), ButtonMode.TextAndIcon)] public TweenSettings adImageShowTween = new(0.25f, Vector3.one, Ease.OutBack);
        [ShowIf(nameof(buttonMode), ButtonMode.TextAndIcon)] public TweenSettings adImageHideTween = new(0.25f, Vector3.zero, Ease.InBack);
        [ShowIf(nameof(buttonMode), ButtonMode.TextAndIcon)] public Image buttonImage;
        [ShowIf(nameof(buttonMode), ButtonMode.TextAndIcon)] public TMP_Text buttonText;

        private bool _active;

        private void OnDisable()
        {
            if (adPanel)
            {
                adPanel.DOKill();
            }

            if (adImage)
            {
                adImage.transform.DOKill();
            }
        }

        public void SetAdReady(bool value, bool instant)
        {
            //Debug.Log($"SetAdReady: value = {value}");
            if (value)
            {
                _active = false;
                button.enabled = true;
                HidePreloader(instant);
            }
            else
            {
                _active = true;
                button.enabled = false;
                ShowPreloader(instant);
            }
        }

        public void SetAdDisabled()
        {
            _active = false;
            HidePreloader(true);
        }

        private void ShowPreloader(bool instant)
        {
            switch (buttonMode)
            {
                case ButtonMode.None:
                    break;

                case ButtonMode.Panel:
                    ShowPanel(instant);
                    break;

                case ButtonMode.TextAndIcon:
                    ShowTextAndIcon(instant);
                    break;

                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        private void ShowPanel(bool instant)
        {
            adPanel.DOKill();
            if (hideButtonIfActive)
            {
                button.gameObject.SetActive(false);
            }

            if (instant)
            {
                adPanel.alpha = 1f;
            }
            else
            {
                adPanel.alpha = 0f;
                adPanel.gameObject.SetActive(true);
                adPanel.DoFade(1f, adPanelTween);
            }
        }

        private void ShowTextAndIcon(bool instant)
        {
            adImage.transform.DOKill();
            if (instant)
            {
                SetAdNotReadyMode();
            }
            else
            {
                SetAdNotReadyMode();

                adImage.transform.localScale = Vector3.zero;
                adImage.transform.DoScale(Vector3.one, adImageShowTween);
            }

            return;

            void SetAdNotReadyMode()
            {
                if (buttonImage != null)
                {
                    buttonImage.gameObject.SetActive(false);
                }

                if (buttonText != null)
                {
                    buttonText.gameObject.SetActive(false);
                }

                adImage.gameObject.SetActive(true);
                adImage.transform.localScale = Vector3.one;
            }
        }

        private void HidePreloader(bool instant)
        {
            switch (buttonMode)
            {
                case ButtonMode.None:
                    break;

                case ButtonMode.Panel:
                    HidePanel(instant);
                    break;

                case ButtonMode.TextAndIcon:
                    HideTextAndIcon(instant);
                    break;

                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        private void HidePanel(bool instant)
        {
            adPanel.DOKill();
            if (hideButtonIfActive)
            {
                button.gameObject.SetActive(true);
            }
            if (instant)
            {
                adPanel.alpha = 0f;
                //adPanel.gameObject.SetActive(false);
            }
            else
            {
                adPanel.alpha = 1f;
                adPanel.DoFade(0f, adPanelTween); //.OnComplete(() => adPanel.gameObject.SetActive(false));
            }
        }

        private void HideTextAndIcon(bool instant)
        {
            adImage.transform.DOKill();
            if (instant)
            {
                SetAdReadyMode();
            }
            else
            {
                adImage.transform.DoScale(Vector3.zero, adImageHideTween).OnComplete(SetAdReadyMode);
            }

            return;

            void SetAdReadyMode()
            {
                adImage.gameObject.SetActive(false);
                if (buttonImage)
                {
                    buttonImage.gameObject.SetActive(true);
                }

                if (buttonText)
                {
                    buttonText.gameObject.SetActive(true);
                }
            }
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (!_active)
            {
                return;
            }

            if (buttonBehaviour.HasFlag(ButtonBehaviourEnum.ShowHint))
            {
#if USE_I2_LOCALIZATION
                Menu.Get<FlyingLabelController>().Show(transform.position + Vector3.up * 0.5f, LocWrapper.GetTranslation(labelTerm), "over_all");
#else
                Menu.Get<FlyingLabelController>().Show(transform.position + Vector3.up * 0.5f, label, "over_all");
#endif
            }
        }
    }
}