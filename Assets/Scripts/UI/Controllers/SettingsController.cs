using System;
using System.Linq;
using Anthill.Inject;
using StandaloneHumster;
using TMPro;
using UnityEngine;
using Object = UnityEngine.Object;
#if UNITY_WEBGL && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif

#if USE_I2_LOCALIZATION
using I2.Loc;

#endif

namespace TopCore.UI
{
    public class SettingsController : IController
    {
        public event Action EventSettingsChanged;
        public event Action EventResetAccount;

        private SettingsView _view;
        [Inject] private Game _game;

        private DialogController _dialogController;
        public bool isVisible => _view.IsVisible || _view.IsShowing;
        public bool isResetInProgress { get; private set; }

        private Action _onClose;
        #region IController Implementation

        public void Create()
        {
            AntInject.Inject(this);
            _view = ObjectFactory.Create<SettingsView>("UI/SettingsView/SettingsView", _game.canvas.transform);
#if USE_I2_LOCALIZATION
            FillLanguages();
#endif
            _view.HideView(true);
        }

        public void Init()
        {
            _dialogController = Menu.Get<DialogController>();
        }

        public void Destroy()
        {
            Object.Destroy(_view.gameObject);
            _view = null;
        }

        public void Show(bool instant = false)
        {
            _view.Show(instant);
            if (_view.restorePurchasesButton != null)
            {
                _view.restorePurchasesButton.gameObject.SetActive(Application.platform == RuntimePlatform.IPhonePlayer);
            }

            var buildVersion = Resources.Load<BuildVersion>("TopCore/BuildVersion");
            _view.versionText.text = $"Ver {Application.version} (build {buildVersion.value})";

            var saveBox = SaveBoxLoader.Load();
            _view.hapticToggle.isOn = saveBox.enableVibro;
            _view.battleTextToggle.isOn = saveBox.isShowBattleText;

            AddHandlers();
        }

        public void Hide(bool instant = false)
        {
            _view.Hide(instant);
            RemoveHandlers();
            _onClose?.Invoke();
            _onClose = null;
        }

        
        public SettingsController OnClose(Action callback)
        {
            _onClose = callback;
            return this;
        }

        #endregion IController Implementation

        #region Private Methods

        private void AddHandlers()
        {
            _view.EventClose += CloseHandler;
            _view.EventLanguageClick += LanguageClickHandler;
            _view.EventResetProgress += ResetProgressHandler;
            _view.EventDiscord += DiscordHandler;

            _view.EventRestorePurchases += RestorePurchasesHandler;
            _view.EventPolicy += PolicyHandler;
            _view.EventSoundToggle += SoundHandler;
            _view.EventMusicToggle += MusicHandler;
            _view.EventHapticToggle += HapticHandler;
            _view.EventBattleToggle += BattleTextHandler;
#if USE_I2_LOCALIZATION
            _view.EventLanguageChanged += LanguageHandler;
#endif
            _view.EventBack += CloseHandler;
        }

        private void RemoveHandlers()
        {
            _view.EventClose -= CloseHandler;
            _view.EventLanguageClick -= LanguageClickHandler;
            _view.EventResetProgress -= ResetProgressHandler;
            _view.EventDiscord -= DiscordHandler;

            _view.EventRestorePurchases -= RestorePurchasesHandler;
            _view.EventPolicy -= PolicyHandler;
            _view.EventSoundToggle -= SoundHandler;
            _view.EventMusicToggle -= MusicHandler;
            _view.EventHapticToggle -= HapticHandler;
            _view.EventBattleToggle -= BattleTextHandler;
#if USE_I2_LOCALIZATION
            _view.EventLanguageChanged -= LanguageHandler;
#endif
            _view.EventBack -= CloseHandler;
        }

#if USE_I2_LOCALIZATION

        private void FillLanguages()
        {
            _view.languageDropDown.options.Clear();
            var languages = LocalizationManager.GetAllLanguages(false);
            var termData = LocalizationManager.GetTermData("Buttons/Language");
            var options = termData.Languages.Where(l => LocalizationManager.IsLanguageEnabled(languages[Array.IndexOf(termData.Languages, l)])).Select(language => new TMP_Dropdown.OptionData(language)).ToList();
            _view.languageDropDown.AddOptions(options);
            _view.languageDropDown.value = languages.IndexOf(LocalizationManager.CurrentLanguage);
        }

#endif

        #endregion Private Methods

        #region Event Handlers

        private void CloseHandler()
        {
            EventSettingsChanged?.Invoke();
            Hide();
        }

        private void LanguageClickHandler()
        {
            var languages = LocalizationManager.GetAllLanguages(false);
            var termData = LocalizationManager.GetTermData("Buttons/Language");
            string[] options = termData.Languages.Where(l => LocalizationManager.IsLanguageEnabled(languages[Array.IndexOf(termData.Languages, l)])).ToArray();
            int selectedLanguageIndex = LocalizationManager.GetAllLanguagesCode().IndexOf(LocalizationManager.CurrentLanguageCode);
            _view.Hide();
            _dialogController.SetSelectOptions(options, selectedLanguageIndex, LanguageChanged).SetOnClose(() => _view.Show()).Show(); //.SetOnClose(() => _view.Show())

            return;

            void LanguageChanged(int index)
            {
                string languageCode = LocalizationManager.GetAllLanguagesCode()[index];
                LocalizationManager.CurrentLanguageCode = languageCode;
                //Debug.Log($"LanguageChanged: index = {index} languageCode = {languageCode} LocalizationManager.CurrentLanguageCode = {LocalizationManager.CurrentLanguageCode}");
                _view.Show();
                _dialogController.Hide();
            }
        }

        private void ResetProgressHandler()
        {
            _view.Hide();
            _dialogController.SetLayout(DialogLayotName.Description)
                             .SetTitleText(string.Empty)
                             .SetDialogText(ScriptLocalization.Dialogs.ResetProgressTitle)
                             .SetDescription(ScriptLocalization.Dialogs.ResetProgressText)
                             .SetButton(ScriptLocalization.Buttons.ResetAccount, ResetAccountHandler)
                             .SetButton(ScriptLocalization.Buttons.Cancel)
                             .SetOnClose(() => _view.Show())
                             .Show();
        }

        private void DiscordHandler()
        {
            Application.OpenURL(_view.discordUrl);
        }

        private void ResetAccountHandler()
        {
            isResetInProgress = true;
            EventResetAccount?.Invoke();
            Settings.Get<PlayerData>().resetInProgress = true;
            PlayerPrefs.DeleteAll();
#if UNITY_WEBGL && !UNITY_EDITOR
            ReloadPageJS();
#else
            Application.Quit();
#endif
        }

#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")]
        private static extern void ReloadPageJS();
#endif

        private void RestorePurchasesHandler()
        {
            void OnPurchasesRestored(bool value)
            {
                Debug.Log($"OnPurchasesRestored value = {value}");
            }

            IAPWrapper.RestorePurchases(OnPurchasesRestored);
            Hide();
        }

        private void PolicyHandler()
        {
            //Menu.Get<GDPRController>().HideAcceptButton().Show();
            Application.OpenURL("https://dats.games/privacy-policy/");
        }

        private void SoundHandler(bool value)
        {
            var saveData = SaveBoxLoader.Load();
            saveData.enableSounds = value;
            SaveBoxLoader.Write(saveData);
        }

        private void MusicHandler(bool value)
        {
            var saveData = SaveBoxLoader.Load();
            saveData.enableMusic = value;
            SaveBoxLoader.Write(saveData);
        }

        private void HapticHandler(bool value)
        {
            var saveData = SaveBoxLoader.Load();
            saveData.enableVibro = value;
            SaveBoxLoader.Write(saveData);
        }

        private void BattleTextHandler(bool value)
        {
            var saveData = SaveBoxLoader.Load();
            saveData.isShowBattleText = value;
            SaveBoxLoader.Write(saveData);
        }

#if USE_I2_LOCALIZATION

        private void LanguageHandler(int index)
        {
            LocalizationManager.CurrentLanguageCode = LocalizationManager.GetAllLanguagesCode()[index];
            StatsWrapper.Track(TrackId.language_changed, "language_code", LocalizationManager.CurrentLanguageCode);
        }

#endif

        #endregion Event Handlers

    }
}