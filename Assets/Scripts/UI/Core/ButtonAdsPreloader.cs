using Anthill.Inject;
using DG.Tweening;
using System;
using System.Collections;
using TMPro;
using TopCore.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace TopCore
{
    public class ButtonAdsPreloader : MonoBehaviour, IPointerClickHandler
    {
        private const float CHECK_INTERVAL = 0.1f;

        public ButtonBehaviourEnum buttonBehaviour;
#if USE_I2_LOCALIZATION
        public string labelTerm = "Labels/AdsNotReady";
#else
        public string label = "Labels/AdsNotReady";
#endif

        //public GameObject preloaderPrefab;
        public PreloaderView preloaderPrefab;

        public Transform preloaderPosition;
        public Image buttonImage;
        public TMP_Text buttonText;

        private Button _button;
        private bool _active;
        private PreloaderView _preloader;
        private bool _iconWasEnabled;

        private void Awake()
        {
            _button = GetComponent<Button>();
        }

        private void OnEnable()
        {
            _active = false;

            CheckState();
            if (!gameObject.activeSelf)
            {
                return;
            }
            if (!AdWrapper.isAdRemoved)
            {
                StartCoroutine(CheckStateCoroutine());
            }
        }

        private void OnDisable()
        {
            if (!_active)
            {
                return;
            }

            _button.interactable = true;
            HidePreloader();
        }

        private void CheckState()
        {
            if (AdWrapper.isAdRemoved)
            {
                //Debug.Log("Ad disabled");
                StopCoroutine(CheckStateCoroutine());
                HidePreloader();
                gameObject.SetActive(false);
                return;
            }

            if (!IsAdReady())
            {
                if (_active)
                {
                    return;
                }

                _active = true;
                _button.interactable = false;
                ShowPreloader();
            }
            else
            {
                if (!_active)
                {
                    return;
                }

                _active = false;
                _button.interactable = true;
                HidePreloader();
            }
        }

        private IEnumerator CheckStateCoroutine()
        {
            while (_active)
            {
                yield return new WaitForSeconds(CHECK_INTERVAL);
                CheckState();
            }
        }

        private bool IsAdReady()
        {
            return AdWrapper.IsReady() && AdWrapper.rewarded.IsReady;
        }

        private void ShowPreloader()
        {
            if (buttonImage != null)
            {
                _iconWasEnabled = buttonImage.gameObject.activeSelf;
                buttonImage.gameObject.SetActive(false);
            }

            buttonText.gameObject.SetActive(false);
            _preloader = Instantiate(preloaderPrefab, transform);
            _preloader.Show();
        }

        private void HidePreloader()
        {
            if (_preloader == null)
            {
                return;
            }

            _preloader.transform.DOKill();
            _preloader.transform.DOScale(Vector3.zero, 0.15f).SetEase(Ease.InBack).OnComplete(() =>
            {
                Destroy(_preloader.gameObject);
                if (buttonImage != null)
                {
                    buttonImage.gameObject.SetActive(_iconWasEnabled);
                }

                buttonText.gameObject.SetActive(true);
            });
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            Debug.Log("OnPointerClick");
            if (!_active)
            {
                return;
            }

            if (buttonBehaviour.HasFlag(ButtonBehaviourEnum.ShowHint))
            {
#if USE_I2_LOCALIZATION
                Menu.Get<FlyingLabelController>().Show(transform.position + Vector3.up * 0.5f, I2.Loc.LocalizationManager.GetTranslation(labelTerm), "over_all");
#else
                Menu.Get<FlyingLabelController>().Show(transform.position + Vector3.up * 0.5f, label, "over_all");
#endif
            }
        }
    }

    [Flags]
    public enum ButtonBehaviourEnum
    {
        Hide = 1,
        ShowPreloader = 2,
        ShowHint = 4
    }
}