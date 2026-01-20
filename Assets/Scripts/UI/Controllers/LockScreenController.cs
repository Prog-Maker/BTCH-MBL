using Anthill.Inject;
using UnityEngine;

namespace TopCore.UI
{
    public class LockScreenController : IController
    {
        #region Prviate Variables

        private LockScreenView _view;

        #endregion Prviate Variables

        #region Getters / Setters

        public bool isInitialized { get; protected set; }

        public bool isVisible => _view.IsVisible || _view.IsShowing;
        [Inject] private Game _game;

        #endregion Getters / Setters

        #region IController Implementation

        public void Create()
        {
            AntInject.Inject(this);
            _view = ObjectFactory.Create<LockScreenView>("UI/LockScreenView/LockScreenView", _game.canvas.transform);
            _view.HideView(true);
        }

        public void Init()
        {
            isInitialized = true;
        }

        public void Show()
        {
            if (isVisible)
            {
                return;
            }

            Show(false);
        }

        public void Hide()
        {
            if (!isVisible)
            {
                return;
            }

            Hide(false);
        }

        public void Show(bool instant)
        {
            //Debug.Log("LockScreenController: Show");
            _view.Show();
        }

        public void Hide(bool instant)
        {
            //Debug.Log("LockScreenController: Hide");
            _view.Hide();
        }

        public void Destroy()
        {
            Object.Destroy(_view.gameObject);
            _view = null;
        }

        public async void Show(float duration)
        {
            _view.Show();
            await UniTaskEx.Delay(duration);
            _view.Hide();
        }

        public LockScreenController SetLockText(string text)
        {
            _view.SetLockText(text);
            return this;
        }

        public LockScreenController SetLockImageColor(Color color)
        {
            _view.SetLockImageColor(color);
            return this;
        }

        #endregion IController Implementation
    }
}