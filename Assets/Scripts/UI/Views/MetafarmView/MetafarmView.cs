using DG.Tweening;
using StandaloneHumster;
using System;
using Anthill.Inject;
using TMPro;
using TopCore.Audio;
using UnityEngine;
using UnityEngine.UI;

namespace TopCore.UI
{
    public class MetafarmView : UIView
    {
        #region Events
        public event Action EventStartMineClick;
        public event Action EventClaimClick;
        #endregion

        #region Public Variables

        public TextMeshProUGUI descriptionText;
        public TextMeshProUGUI rankValueText;
        public TextMeshProUGUI earmsCountText;
        public TextMeshProUGUI miningText;

        public Button mineButton;
        public Button claimButton;

        public CanvasGroup mineButtonCanvasGroup;
        public float alphaNormal = 1.0f;
        public float alphaDisable = 0.1f;

        public Image progressBarFill;

        public GameObject progressBarPanel;
        public GameObject miningDoneText;

        public string iconSpriteTag = "<sprite index=16>";
        public string miningDoneSound = "";
        #endregion Public Variables

        #region Private Variables
        [Inject] private SoundManager _soundManager;
        private MetafarmData _metafarmData;
        private PlayerData _playerData;
        private float _elapsedTime;
        private float _duration;
        private bool _doneSoundPlayed;
        #endregion

        protected override void Awake()
        {
            base.Awake();
            this.InjectMono();
        }

        #region Public Methods
        public void Show(bool instant = false)
        {
            AddHandlers();
            ShowView(instant);

            UpdateVisualState();

            _elapsedTime = _metafarmData.totalSeconds - _metafarmData.secondsLeft;
            _duration = _metafarmData.totalSeconds;

            DOVirtual.DelayedCall(0.05f, UpdateTexts, false);

            DOVirtual.DelayedCall(0.1f, UpdateTexts, false);

            if (_metafarmData.isMiningDone && !_doneSoundPlayed)
            {
                _soundManager.PlayAudioClip(miningDoneSound);
                _doneSoundPlayed = true;
            }
        }

        public void Hide(bool instant = false)
        {
            RemoveHandlers();
            HideView(instant);
        }

        public MetafarmView SetData(MetafarmData metafarmData, PlayerData playerData)
        {
            _metafarmData = metafarmData;
            _playerData = playerData;
            return this;
        }

        public void UpdateVisualState()
        {
            miningText.gameObject.SetActive(!_metafarmData.isMiningDone);
            progressBarPanel.SetActive(_metafarmData.isStartedMining || _metafarmData.isMiningDone);
            miningDoneText.SetActive(_metafarmData.isMiningDone);
            ShowClaimButton(_metafarmData.isMiningDone);
            SetMineButtonInteractable(!_metafarmData.isMining);

            if (_metafarmData.isMiningDone)
            {
                progressBarFill.fillAmount = 1.0f;
            }
        }

        public void StartMining()
        {
            _doneSoundPlayed = false;
            ResetProgressBar();
            SetMineButtonInteractable(false);
            ShowClaimButton(false);
            _elapsedTime = 0.0f;
            _duration = _metafarmData.totalSeconds;
        }

        public void StopMining()
        {
            ShowClaimButton(false);
            SetMineButtonInteractable(true);
        }

        public void UpdateProgressBarTexts()
        {
            string text = LocWrapper.GetTranslation("Metafarm/Mining").ToUpper();
            miningText.SetText($"{text}: {_metafarmData.GetTimeLeftString()}");
        }

        public void UpdateProgressBar()
        {
            if (_elapsedTime < _duration)
            {
                // Увеличиваем прошедшее время
                _elapsedTime += Time.deltaTime;

                // Вычисляем текущий fillAmount
                float fillAmount = Mathf.Lerp(0f, 1f, _elapsedTime / _duration);

                // Устанавливаем fillAmount у Image
                progressBarFill.fillAmount =  fillAmount;
            }
        }

        public void UpdateTexts()
        {
            rankValueText.SetText($"{_playerData.rank}");
            earmsCountText.SetText($"{iconSpriteTag}{_metafarmData.currentHksCount}");
        }
        #endregion

        #region Private Methods

        private void AddHandlers()
        {
            mineButton.onClick.AddListener(StartMineHandler);
            claimButton.onClick.AddListener(ClaimHandler);
        }

        private void RemoveHandlers()
        {
            mineButton.onClick.RemoveListener(StartMineHandler);
            claimButton.onClick.RemoveListener(ClaimHandler);
        }

        private void SetMineButtonInteractable(bool value)
        {
            mineButton.interactable = value;
            mineButtonCanvasGroup.interactable = value;
            mineButtonCanvasGroup.alpha = value ? alphaNormal : alphaDisable;
        }

        private void ShowClaimButton(bool value)
        {
            claimButton.gameObject.SetActive(value);
        }

        private void ResetProgressBar()
        {
            progressBarFill.fillAmount = 0f;
        }

        #endregion Private Methods

        #region Event Handlers
        private void StartMineHandler()
        {
            EventStartMineClick?.Invoke();
            UpdateVisualState();
        }

        private void ClaimHandler()
        {
            EventClaimClick?.Invoke();
        }
        #endregion
    }
}