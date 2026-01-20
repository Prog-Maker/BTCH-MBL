using System;
using StandaloneHumster;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TopCore.UI
{
    public class TutorialView : UIView
    {
        #region Events

        public event Action EventNextClick;
        public event Action EventPlayNowClick;
        public event Action EventSkip;

        #endregion Events

        #region Public Variables

        public SlidePanelElement slidePanel;

        public Button nextButton;
        public Button playNowButton;
        public Button skipButton;

        public Image icon;
        public Image background;

        public TextMeshProUGUI titleText;
        public TextMeshProUGUI descriptionText;

        public Transform selectedMarker;
        public GameObject selectBlock;
        public GameObject playNowBlock;

        #endregion Public Variables

        #region Private Variables

        private TutorialData _tutorialData;

        #endregion Private Variables

        public TutorialView Show(bool instant = false)
        {
            AddHandlers();
            ShowView(instant);

            playNowBlock.SetActive(false);
            nextButton.gameObject.SetActive(true);
            selectBlock.SetActive(true);

            UpdateView();

            slidePanel.Show(instant);
            return this;
        }

        public TutorialView Hide(bool instant = false)
        {
            RemoveHandlers();
            HideView(instant);
            slidePanel.Hide(instant);
            return this;
        }

        public TutorialView SetTutorialData(TutorialData tutorialData)
        {
            _tutorialData = tutorialData;
            return this;
        }

        public void UpdateView()
        {
            var stepData = _tutorialData.GetTutorialStepDataByIndex();
            icon.sprite = stepData.sprite;
            background.sprite = stepData.background;
            titleText.text = LocWrapper.GetTranslation("Tutorial/" + stepData.titleId);
            descriptionText.text = LocWrapper.GetTranslation("Tutorial/" + stepData.descriptionId);

            UpdateSelectedMarkerSiblingIndex(_tutorialData.currentIndex);
            bool isLastStep = _tutorialData.IsLastStep();
            playNowBlock.SetActive(isLastStep);
            nextButton.gameObject.SetActive(!isLastStep);
            selectBlock.SetActive(!isLastStep);
        }

        #region Private Methods

        private void AddHandlers()
        {
            nextButton.onClick.AddListener(NextClickHandler);
            playNowButton.onClick.AddListener(PlayNowClickHandler);
            skipButton.onClick.AddListener(SkipHandler);
        }

        private void RemoveHandlers()
        {
            nextButton.onClick.RemoveListener(NextClickHandler);
            playNowButton.onClick.RemoveListener(PlayNowClickHandler);
            skipButton.onClick.RemoveListener(SkipHandler);
        }

        private void UpdateSelectedMarkerSiblingIndex(int index)
        {
            if (selectedMarker != null)
            {
                selectedMarker.SetSiblingIndex(index);
            }
        }

        #endregion Private Methods

        #region Event Handlers

        private void NextClickHandler()
        {
            EventNextClick?.Invoke();
        }

        private void PlayNowClickHandler()
        {
            EventPlayNowClick?.Invoke();
        }

        private void SkipHandler()
        {
            EventSkip?.Invoke();
        }

        #endregion Event Handlers
    }
}