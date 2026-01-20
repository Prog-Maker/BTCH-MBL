using System;
using Anthill.Inject;
using Object = UnityEngine.Object;

#if USE_I2_LOCALIZATION

#endif

namespace TopCore.UI
{
    public class NoInternetConnectionController : IController
    {
        private NoInternetConnectionView _view;
        [Inject] private Game _game;
        [Inject] private NetworkCheckingComponent _networkCheckingComponent;

        public bool isVisible => _view.IsVisible || _view.IsShowing;

        #region IController Implementation

        private Action _onClose;
        private Action _onRetry;

        public void Create()
        {
            AntInject.Inject(this);
            _view = ObjectFactory.Create<NoInternetConnectionView>("UI/NoInternetConnectionView/NoInternetConnectionView", _game.canvas.transform);
            _view.HideView(true);
        }

        public void Init() { }

        public void Destroy()
        {
            Object.Destroy(_view.gameObject);
            _view = null;
        }

        public void Show(bool instant = false)
        {
            _view.Show(instant);
            AddHandlers();
        }

        public void Hide(bool instant = false)
        {
            _view.Hide(instant);
            RemoveHandlers();
        }

        public void CheckConnection(Action<bool> callback)
        {
            _networkCheckingComponent.CheckInternet(callback.Invoke);
        }

        public NoInternetConnectionController SetOnClose(Action callback)
        {
            _onClose = callback;
            return this;
        }

        public NoInternetConnectionController SetOnRetry(Action callback)
        {
            _onRetry = callback;
            return this;
        }

        #endregion IController Implementation

        #region Private Methods

        private void AddHandlers()
        {
            _view.EventClose += CloseHandler;
            _view.EventRetry += RetryHandler;
            _view.EventBack += CloseHandler;
        }

        private void RemoveHandlers()
        {
            _view.EventClose -= CloseHandler;
            _view.EventRetry -= RetryHandler;

            _view.EventBack -= CloseHandler;
        }

        #endregion Private Methods

        #region Event Handlers

        private void CloseHandler()
        {
            Hide();
            _onClose?.Invoke();
            _onClose = null;
        }

        private void RetryHandler()
        {
            Hide();
            _onRetry?.Invoke();
            _onRetry = null;
        }

        #endregion Event Handlers
    }
}