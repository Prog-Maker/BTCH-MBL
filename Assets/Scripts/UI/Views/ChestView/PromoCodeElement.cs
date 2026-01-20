using DG.Tweening;
using TMPro;
using TopCore;
using TopCore.UI;
using UnityEngine;
using UnityEngine.UI;

namespace StandaloneHumster
{
    public class PromoCodeElement : MonoBehaviour
    {
        public TMP_Text promoCodeText;
        public Button infoButton;
        public Button copyButton;
        public GameObject promoCodePreloader;

        public TweenSettings copyButonScaleInTween;
        public TweenSettings copyButonScaleOutTween;

        private PromoCodesController _promoCodesController;
        private string _promoCode;

        private void Awake()
        {
            _promoCodesController = Menu.Get<PromoCodesController>();
        }

        private void OnEnable()
        {
            infoButton.onClick.AddListener(InfoHandler);
            copyButton.onClick.AddListener(CopyHandler);
        }

        private void OnDisable()
        {
            infoButton.onClick.RemoveListener(InfoHandler);
            copyButton.onClick.RemoveListener(CopyHandler);
        }

        public void Init()
        {
            promoCodePreloader.gameObject.SetActive(true);
            promoCodeText.gameObject.SetActive(false);
            copyButton.interactable = false;
        }

        public void SetCode(string code)
        {
            _promoCode = code;
            promoCodeText.text = code;

            copyButton.interactable = true;
            promoCodePreloader.gameObject.SetActive(false);
            promoCodeText.gameObject.SetActive(true);

            if (_promoCodesController != null && _promoCodesController.isVisible)
            {
                _promoCodesController.SetCode(_promoCode);
            }
        }


        private void InfoHandler()
        {
            if (string.IsNullOrEmpty(_promoCode))
            {
                _promoCodesController.SetWaitForCode().Show();
            }
            else
            {
                _promoCodesController.SetCode(_promoCode).Show();
            }
        }

        private void CopyHandler()
        {
            ClipboardUtility.CopyToClipboard(_promoCode);
            //copyButton.interactable = false;
        }


    }
}