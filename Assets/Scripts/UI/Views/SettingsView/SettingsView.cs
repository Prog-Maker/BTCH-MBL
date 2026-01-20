using System;
using StandaloneHumster;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TopCore.UI
{
    public class SettingsView : UIView
    {
        #region Events

        public event Action EventClose;
        public event Action EventLanguageClick;
        public event Action EventResetProgress;
        public event Action EventDiscord;

        public event Action EventPolicy;
        public event Action EventRestorePurchases;
        public event Action<bool> EventSoundToggle;
        public event Action<bool> EventMusicToggle;
        public event Action<bool> EventHapticToggle;
        public event Action<bool> EventBattleToggle;
        public event Action<int> EventLanguageChanged;

        #endregion Events

        #region Public Variables

        public SlidePanelElement slidePanel;

        public Button hideButton;
        public Button closeButton;
        public Button languageButton;
        public Button resetProgressButton;
        public Button discordButton;

        public Button policyButton;
        public Button restorePurchasesButton;
        public Toggle soundToggle;
        public Toggle musicToggle;
        public Toggle hapticToggle;
        public Toggle battleTextToggle;
        public TMP_Text versionText;
        public TMP_Dropdown languageDropDown;
        public string discordUrl = "www.discord.com";

        public float slidePanelCollapsedHeight = 680;
        public float slidePanelExpandedHeight = 964;
        public GameObject[] expandableButtons;

        #endregion Public Variables

        public SettingsView Show(bool instant = false)
        {
            AddHandlers();
            ShowView(instant);
            slidePanel.Show(instant);
            ShowExpandableButtons(soundToggle.isOn);
            return this;
        }

        public SettingsView Hide(bool instant = false)
        {
            RemoveHandlers();
            HideView(instant);
            slidePanel.Hide(instant);
            return this;
        }

        #region Private Methods

        private void AddHandlers()
        {
            hideButton.onClick.AddListener(CloseHandler);
            closeButton.onClick.AddListener(CloseHandler);
            languageButton.onClick.AddListener(LanguageClickHandler);
            resetProgressButton.onClick.AddListener(ResetProgressHandler);
            discordButton.onClick.AddListener(DiscordHandler);

            policyButton.onClick.AddListener(PolicyHandler);
            if (restorePurchasesButton != null)
            {
                restorePurchasesButton.onClick.AddListener(RestorePurchasesHandler);
            }

            soundToggle.onValueChanged.AddListener(SoundHandler);
            musicToggle.onValueChanged.AddListener(MusicHandler);
            hapticToggle.onValueChanged.AddListener(HapticHandler);
            battleTextToggle.onValueChanged.AddListener(BattleTextHandler);
            languageDropDown.onValueChanged.AddListener(LanguageHandler);
        }

        private void RemoveHandlers()
        {
            hideButton.onClick.RemoveListener(CloseHandler);
            closeButton.onClick.RemoveListener(CloseHandler);
            languageButton.onClick.RemoveListener(LanguageClickHandler);
            resetProgressButton.onClick.RemoveListener(ResetProgressHandler);
            discordButton.onClick.RemoveListener(DiscordHandler);

            policyButton.onClick.RemoveListener(PolicyHandler);
            if (restorePurchasesButton != null)
            {
                restorePurchasesButton.onClick.RemoveListener(RestorePurchasesHandler);
            }

            soundToggle.onValueChanged.RemoveListener(SoundHandler);
            musicToggle.onValueChanged.RemoveListener(MusicHandler);
            hapticToggle.onValueChanged.RemoveListener(HapticHandler);
            battleTextToggle.onValueChanged.RemoveListener(BattleTextHandler);
            languageDropDown.onValueChanged.RemoveListener(LanguageHandler);
        }

        private void ShowExpandableButtons(bool value)
        {
            foreach (var expandableButton in expandableButtons)
            {
                expandableButton.SetActive(value);
            }

            slidePanel.SetContentHeight(value ? slidePanelExpandedHeight : slidePanelCollapsedHeight);
        }

        #endregion Private Methods

        #region Event Handlers

        private void CloseHandler()
        {
            EventClose?.Invoke();
        }

        private void LanguageClickHandler()
        {
            EventLanguageClick?.Invoke();
        }

        private void ResetProgressHandler()
        {
            EventResetProgress?.Invoke();
        }

        private void DiscordHandler()
        {
            EventDiscord?.Invoke();
        }

        private void PolicyHandler()
        {
            EventPolicy?.Invoke();
        }

        private void RestorePurchasesHandler()
        {
            EventRestorePurchases?.Invoke();
        }

        private void HapticHandler(bool value)
        {
            EventHapticToggle?.Invoke(value);
        }

        private void BattleTextHandler(bool value)
        {
            EventBattleToggle?.Invoke(value);
        }

        private void SoundHandler(bool value)
        {
            EventSoundToggle?.Invoke(value);
            ShowExpandableButtons(value);
        }

        private void MusicHandler(bool value)
        {
            EventMusicToggle?.Invoke(value);
        }

        private void LanguageHandler(int index)
        {
            EventLanguageChanged?.Invoke(index);
        }

        #endregion Event Handlers
    }
}