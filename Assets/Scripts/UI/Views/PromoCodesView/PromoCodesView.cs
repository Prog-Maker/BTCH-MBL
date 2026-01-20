using System;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace StandaloneHumster
{
    public class PromoCodesView : UIView
    {
        #region Events

        public event Action EventClose;
        public event Action EventCopy;

        #endregion Events

        #region Public Variables

        public SlidePanelElement slidePanel;

        public TMP_Text promoCodeText;
        public TMP_Text descriptionText;

        public Button copyButton;
        public TMP_Text copyButtonText;
        public GameObject copyButtonFlexibleText;
        public Button closeButton;
        public Button backButton;

        public GameObject promoCodePanel;
        public GameObject promoCodePreloader;
        public GameObject imagePanel;

        #endregion Public Variables

        #region Private Variables

        //

        #endregion Private Variables

        #region Public Methods

        public PromoCodesView Show(bool instant = false)
        {
            AddHandlers();
            ShowView(instant);
            slidePanel.Show(instant);
            return this;
        }

        public PromoCodesView Hide(bool instant = false)
        {
            RemoveHandlers();
            HideView(instant);
            slidePanel.Hide(instant);
            return this;
        }

        public PromoCodesView SetCode(string code)
        {
            promoCodeText.text = code;
            promoCodeText.gameObject.SetActive(true);
            copyButtonText.gameObject.SetActive(false);
            copyButton.interactable = true;
            copyButtonFlexibleText.SetActive(true);
            imagePanel.SetActive(false);
            promoCodePanel.SetActive(true);
            promoCodePreloader.SetActive(false);
            return this;
        }

        public PromoCodesView SetWaitForCode()
        {
            promoCodeText.gameObject.SetActive(false);
            copyButton.interactable = false;
            copyButtonText.text = ScriptLocalization.Labels.Loading;
            copyButtonText.gameObject.SetActive(true);
            copyButtonFlexibleText.SetActive(false);
            imagePanel.SetActive(false);
            promoCodePanel.SetActive(true);
            promoCodePreloader.SetActive(true);
            return this;
        }

        public void SetLocked()
        {
            copyButton.interactable = true;
            copyButtonText.gameObject.SetActive(true);
            copyButtonFlexibleText.SetActive(false);
            imagePanel.SetActive(true);
            promoCodePanel.SetActive(false);
        }

        #endregion Public Methods

        #region Private Methods

        private void AddHandlers()
        {
            closeButton.onClick.AddListener(CloseHandler);
            backButton.onClick.AddListener(CloseHandler);
            copyButton.onClick.AddListener(CopyHandler);
        }

        private void RemoveHandlers()
        {
            closeButton.onClick.RemoveListener(CloseHandler);
            backButton.onClick.RemoveListener(CloseHandler);
            copyButton.onClick.RemoveListener(CopyHandler);
        }

        #endregion Private Methods

        #region Event Handlers

        private void CloseHandler()
        {
            EventClose?.Invoke();
        }

        private void CopyHandler()
        {
            EventCopy?.Invoke();
        }

        #endregion Event Handlers
    }
}