using System;
using Anthill.Inject;
using UnityEngine;
using Object = UnityEngine.Object;

namespace TopCore.UI
{
    public class DialogController : IController
    {
        private DialogView _view;

        #region Events

        public event Action EventClose;

        #endregion Events

        public bool isVisible => _view.IsVisible || _view.IsShowing;

        #region Private Variables

        [Inject] private Game _game;
        private Action _onClose;
        #endregion Private Variables

        #region IController

        public void Create()
        {
            AntInject.Inject(this);
            _view = ObjectFactory.Create<DialogView>("UI/DialogView/DialogView", _game.canvas.transform);
            _view.HideView(true);
        }

        public void Init() { }

        public void Show(bool instant = false)
        {
            _view.Show(instant);
            AddHandlers();
        }

        public void Hide(bool instant = false)
        {
            if (!_view.IsVisible)
            {
                return;
            }

            _view.Hide(instant);
            RemoveHandlers();
        }

        public void Destroy()
        {
            Object.Destroy(_view.gameObject);
            _view = null;
        }

        #endregion IController

        #region Public Methods



        public DialogController SetLayout(DialogLayotName dialogLayot)
        {
            _view.SetLayout(dialogLayot);
            return this;
        }

        public DialogController ShowCloseButton(bool value)
        {
            _view.ShowCloseButton(value);
            _view.hideButton.interactable = value;
            return this;
        }

        public DialogController SetTitleText(string text)
        {
            _view.SetTitleText(text);
            return this;
        }

        public DialogController SetSelectOptions(string[] options, int selectedIndex, Action<int> callback)
        {
            _view.SetSelectOptions(options, selectedIndex, callback);
            return this;
        }

        public DialogController SetIcon(Sprite icon)
        {
            _view.SetIcon(icon);
            return this;
        }

        public DialogController SetDialogText(string text)
        {
            _view.SetDialogText(text);
            return this;
        }

        public DialogController SetDescription(string text)
        {
            _view.SetDescription(text);
            return this;
        }

        public DialogController SetButton(string text, Action callback = null, Sprite icon = null, string clickSound = "")
        {
            _view.SetButton(text, icon, clickSound, callback);
            return this;
        }

        public DialogController SetButtonAdPreloader(int buttonIndex, bool value)
        {
            _view.SetButtonAdPreloader(buttonIndex, value);
            return this;
        }

        public DialogController SetToggle(bool toggleValue, string text, Action<bool> callback)
        {
            _view.SetToggle(toggleValue, text, callback);
            return this;
        }

        public DialogController SetOnClose(Action callback)
        {
            _onClose = callback;
            return this;
        }

        #endregion Public Methods

        #region Private Methods

        private void AddHandlers()
        {
            _view.EventClose += CloseHandler;
        }

        private void RemoveHandlers()
        {
            _view.EventClose -= CloseHandler;
        }

        #endregion Private Methods

        #region Event Handlers

        private void CloseHandler()
        {
            EventClose?.Invoke();
            _onClose?.Invoke();
            _onClose = null;
            Hide();
        }

        #endregion Event Handlers


    }
}