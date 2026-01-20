using System;
using UnityEngine.UI;

namespace TopCore.UI
{
    public class InGameView : UIView
    {
        public event Action EventSettings;
        public event Action EventLobby;

        #region Public Variables

        public Button settingsButton;
        public Button lobbyButton;

        #endregion Public Variables

        public InGameView Show(bool instant = false)
        {
            AddHandlers();
            ShowView(instant);
            return this;
        }

        public InGameView Hide(bool instant = false)
        {
            RemoveHandlers();
            HideView(instant);
            return this;
        }

        #region Private Methods

        private void AddHandlers()
        {
            settingsButton.onClick.AddListener(SettingsHandler);
            lobbyButton.onClick.AddListener(LobbyHandler);
        }

        private void RemoveHandlers()
        {
            settingsButton.onClick.RemoveListener(SettingsHandler);
            lobbyButton.onClick.RemoveListener(LobbyHandler);
        }

        #endregion Private Methods

        #region Event Handlers

        private void SettingsHandler()
        {
            EventSettings?.Invoke();
        }

        private void LobbyHandler()
        {
            EventLobby?.Invoke();
        }

        #endregion Event Handlers
    }
}