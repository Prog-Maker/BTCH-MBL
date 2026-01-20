using System;
using System.Linq;
using Anthill.Inject;
using MobileConsole;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace StandaloneHumster
{
    public class MissionElement : MonoBehaviour
    {
        #region Inner Classes

        [Serializable]
        public class MissionBackgroundSprite
        {
            public CurrencyNameEnum industryCyrrency;
            public Sprite sprite;
        }

        #endregion Inner Classes

        public event Action<MissionData> EventClaimReward;

        public Image backgroundImage;
        public Image resourceImage;
        public Image progressImage;
        public TMP_Text missionObjectiveText;
        public TMP_Text progressText;
        public Button claimRewardButton;
        public GameObject progressPanel;
        public GameObject rewardPanel;
        public MissionBackgroundSprite[] missionBackgroundSprites;
        public LongTapButton longTapButton;

        private MissionData _missionData;
        [Inject] private MissionMaster _missionMaster;
        private bool _isCompleted;

        private void Awake()
        {
            this.InjectMono();
        }

        private void OnEnable()
        {
            AddListeners();
            if (_missionData)
            {
                UpdateProgressUI();
            }
        }

        private void OnDisable()
        {
            RemoveListeners();
        }

        public void Init(MissionData missionData)
        {
            _missionData = missionData;
            resourceImage.sprite = missionData.GetObjectiveIcon();
            missionObjectiveText.text = missionData.GetObjectiveText();
            backgroundImage.sprite = GetMissionBackgroundSprites();
            progressPanel.SetActive(true);
            rewardPanel.SetActive(false);
            UpdateProgressUI();
        }

        private Sprite GetMissionBackgroundSprites()
        {
            var missionBackgroundSprite = missionBackgroundSprites.FirstOrDefault(s => s.industryCyrrency == _missionData.industryCurrency);
            if (missionBackgroundSprite == null)
            {
                throw new NullReferenceException($"missionBackgroundSprite not found for industryCurrency {_missionData.industryCurrency}.");
            }

            return missionBackgroundSprite.sprite;
        }

        public void UpdateProgressUI()
        {
            if (_isCompleted)
            {
                return;
            }

            progressText.text = _missionData.GetProgressText();
            float progress = _missionData.GetProgressValue();
            progressImage.fillAmount = progress;
            if (progress >= 1f)
            {
                _isCompleted = true;
                progressPanel.SetActive(false);
                rewardPanel.SetActive(true);
            }
        }

        #region Private Methods

        private void AddListeners()
        {
            claimRewardButton.onClick.AddListener(ClaimReweardHandler);
            _missionMaster.EventMissionDataChanged += MissionDataChangedHandler;
            if (GameSettings.IsLogConsoleActive())
            {
                longTapButton.EventClick += ClaimReweardHandler;
            }
        }

        private void RemoveListeners()
        {
            claimRewardButton.onClick.RemoveListener(ClaimReweardHandler);
            _missionMaster.EventMissionDataChanged -= MissionDataChangedHandler;
            if (GameSettings.IsLogConsoleActive())
            {
                longTapButton.EventClick -= ClaimReweardHandler;
            }
        }

        #endregion Private Methods

        #region EventHandlers

        private void ClaimReweardHandler()
        {
            EventClaimReward?.Invoke(_missionData);
        }

        private void MissionDataChangedHandler(string missionId)
        {
            if (_missionData.id != missionId)
            {
                return;
            }

            UpdateProgressUI();
        }

        #endregion EventHandlers
    }
}