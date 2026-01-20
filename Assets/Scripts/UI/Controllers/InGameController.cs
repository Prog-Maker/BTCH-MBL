using Anthill.Inject;
using StandaloneHumster;
using UnityEngine;

namespace TopCore.UI
{
    public class InGameController : IController
    {
        #region Getters / Setters

        public InGameView view { get; private set; }

        [Inject] private Game _game;
        [Inject] private GameManagerMaster _gameManager;
        [Inject] private CameraController _cameraController;

        #endregion Getters / Setters

        #region IController Implementation

        public void Create()
        {
            AntInject.Inject(this);
            view = ObjectFactory.Create<InGameView>("UI/InGameView/InGameView", _game.canvas.transform);
            view.HideView(true);
        }

        public void Init() { }

        public void Destroy()
        {
            Object.Destroy(view.gameObject);
            view = null;
        }

        public void Show(bool instant = false)
        {
            AddHandlers();
            view.Show(instant);
        }

        public void Hide(bool instant = false)
        {
            RemoveHandlers();
            view.Hide(instant);
        }

        #endregion IController Implementation

        #region Private Methods

        private void AddHandlers()
        {
            view.EventSettings += SettingsHandler;
            view.EventLobby += LobbyHandler;
        }

        private void RemoveHandlers()
        {
            view.EventSettings -= SettingsHandler;
            view.EventLobby -= LobbyHandler;
        }

        #endregion Private Methods

        #region Event Handlers

        private void SettingsHandler()
        {
            Menu.Get<SettingsController>().Show();
        }

        private void LobbyHandler()
        {
            TimeScaleWrapper.StopTime();
            Menu.Get<DialogController>().SetLayout(DialogLayotName.Description).SetTitleText("Exit")
                .SetDescription("Exit level?\r\nBattle progress will be lost.")
                .SetButton("Exit", MoveToLobby)
                .SetButton("Stay", ReturnToBattle)
                .SetOnClose(ReturnToBattle)
                .ShowCloseButton(false)
                .Show();
            return;

            void MoveToLobby() { }

            void ReturnToBattle()
            {
                TimeScaleWrapper.ResumeTime();
            }
        }

        #endregion Event Handlers
    }
}