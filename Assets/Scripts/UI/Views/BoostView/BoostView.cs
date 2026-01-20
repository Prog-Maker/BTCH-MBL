using System;
using I2.Loc;
using TMPro;
using TopCore;
using UnityEngine;
using UnityEngine.UI;

namespace StandaloneHumster
{
    public class BoostView : UIView
    {
        #region Events
        public event Action EventClose;
        public event Action EventAddHours;
        #endregion Events

        #region Public Variables
        public SlidePanelElement slidePanel;
        public Button closeButton;
        public Button hideButton;
        public Button addHoursButton;

        public TextMeshProUGUI descriptionText;
        public TextMeshProUGUI descriptionVipText;
        public TextMeshProUGUI addButtonText;
        public TextMeshProUGUI progressText;

        public GameObject vipPanel;

        public Image progressBarFill;

        public CanvasGroup addButtonCanvasGroup;
        public float alphaActive = 1.0f;
        public float alphaInactive = 0.1f;

        public LocalizedString descriptionTerm;
        public string spriteKey = "<sprite index=20>";
        public string whiteColorKey = "<color=#FBFBFB>";
        public string greenColorKey = "<color=#5BD267>";
        public string descriptionkey = "boostDescription";
        #endregion Public Variables

        #region Private Variables
        private int _countTotal = 8;
        private int _countLeft = 0;
        private string _timeString = "";

        private BoostData _boostData;
        #endregion

        #region Public Methods
        public BoostView Show(bool instant = false)
        {
            AddHandlers();
            ShowView(instant);
            UpdateView();
            slidePanel.Show(instant);
            SetDecription();
            return this;
        }

        public BoostView Hide(bool instant = false)
        {
            RemoveHandlers();
            HideView(instant);
            slidePanel.Hide(instant);
            return this;
        }

        public void SetBoostData(BoostData boostData) 
        { 
            _boostData = boostData;
        }

        public void UpdateView()
        {
            UpdateButtonText();
            UpdateProgressText();
            UpdateProgressBar();
        }

        public void UpdateAddButtonInteractableState(bool adReady)
        {
            bool interactable = _boostData.CanAddTime() && adReady;

            addHoursButton.interactable = interactable;
            addButtonCanvasGroup.interactable = interactable;
            addButtonCanvasGroup.alpha = interactable ? alphaActive : alphaInactive;
        }

        public void UpdateProgressText()
        {
            if (_boostData.hasVip)
            {
                progressText.text = ScriptLocalization.Labels.UnlimitedTime;
                return;
            }

            if (_boostData.IsHasTime())
            {
                var label = ScriptLocalization.Labels.AccumulatedTime;
                _timeString = _boostData.GetLastTimeString();
                progressText.text = $"{label}: {_timeString}";
            }
            else
            {
                progressText.text = ScriptLocalization.Labels.AccumulatedTimeSoon;
            }
        } 

        public void UpdateProgressBar()
        {
            if (_boostData.hasVip)
            {
                progressBarFill.fillAmount = 1f;
                return;
            }
            
            int max = _boostData.totalHours;
            float current = (float) _boostData.GetHoursLeftDouble();
            progressBarFill.fillAmount = (current / max);
        }
        #endregion

        #region Private Methods
        private void AddHandlers()
        {
            closeButton.onClick.AddListener(CloseHandler);
            hideButton.onClick.AddListener(CloseHandler);
            addHoursButton.onClick.AddListener(AddHoursHandler);
        }

        private void RemoveHandlers()
        {
            closeButton.onClick.RemoveListener(CloseHandler);
            hideButton.onClick.RemoveListener(CloseHandler);
            addHoursButton.onClick.RemoveListener(AddHoursHandler);
        }

        private void UpdateButtonText()
        {
            if (_boostData.hasVip)
            {
                addHoursButton.gameObject.SetActive(false);
                vipPanel.gameObject.SetActive(true);   
                return;
            }

            _countLeft = _boostData.currentAttemps;
            _countTotal = _boostData.maxAttempts;
            var addString = LocWrapper.GetTranslation("Buttons/Add");
            var hoursString = LocWrapper.GetTranslation("Buttons/Hours");
            addButtonText.text = $"{addString} {_boostData.incremenHours} {hoursString} {spriteKey} ({_countLeft}/{_countTotal})";
        }

        private void SetDecription()
        {
            Debug.Log($"BoostView SetDecription: _boostData.hasVip = {_boostData.hasVip}");
            if (_boostData.hasVip)
            { 
                descriptionText.gameObject.SetActive(false);
                descriptionVipText.gameObject.SetActive(true);

                var textVip = descriptionVipText.text;
                textVip = textVip.Replace("{0}", greenColorKey);
                textVip = textVip.Replace("{1}", greenColorKey);
                descriptionVipText.text = textVip;

                return;
            }

            string text = string.Format(descriptionTerm, $"<b>{greenColorKey}x2</color></b>", $"<b>{greenColorKey}{_boostData.incremenHours} {ScriptLocalization.Labels.Hours}</color></b>");
            //text = text.Replace("{0}", greenColorKey);
            //text = text.Replace("{1}", whiteColorKey);
            //text = text.Replace("{2}", _boostData.incremenHours + greenColorKey);
            //text = text.Replace("{3}", whiteColorKey);
            descriptionText.text = text;
        }

        #endregion Private Methods

        #region Event Handlers

        private void CloseHandler()
        {
            EventClose?.Invoke();
        }

        private void AddHoursHandler()
        {
            EventAddHours?.Invoke();
        }

        #endregion Event Handlers
    }
}
