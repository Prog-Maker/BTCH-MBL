using System;
using Anthill.Inject;
using StandaloneHumster;
using Object = UnityEngine.Object;

namespace TopCore.UI
{
    public class PromoCodesController : IController
    {
        #region Prviate Variables

        //private PromoCodesData _promoCodeData;
        private HamsterController _hamsterController;
        private bool _hasCode;

        #endregion Prviate Variables

        #region Getters / Setters

        public PromoCodesView view { get; private set; }

        [Inject] public Game game { get; set; }
        public bool isVisible => view.IsShowing || view.IsVisible;
        private string _code;
        private Action _onClose;

        #endregion Getters / Setters

        #region IController Implementation

        public void Create()
        {
            AntInject.Inject(this);
            view = ObjectFactory.Create<PromoCodesView>("UI/PromoCodesView/PromoCodesView", game.canvas.transform);
            view.Hide();
        }

        public void Init()
        {
            //_promoCodeData = Settings.Get<PromoCodesData>();
            _hamsterController = Menu.Get<HamsterController>();
        }

        public void Destroy()
        {
            Object.Destroy(view.gameObject);
            view = null;
        }

        public void Show(bool instant = false)
        {
            view.Show();
            AddHandlers();
        }

        public void Hide(bool instant = false)
        {
            RemoveHandlers();
            view.Hide();
            _code = null;
        }

        #endregion IController Implementation

        public PromoCodesController SetCode(string code)
        {
            _code = code;
            view.SetCode(code);
            return this;
        }

        public PromoCodesController SetLocked()
        {
            view.SetLocked();
            return this;
        }

        public PromoCodesController SetWaitForCode()
        {
            view.SetWaitForCode();
            return this;
        }

        public void SetOnClose(Action action)
        {
            _onClose = action;
        }

        #region Private Methods

        private void AddHandlers()
        {
            view.EventCopy += CopyCodeHandler;
            view.EventClose += CloseHandler;
        }

        private void RemoveHandlers()
        {
            view.EventCopy -= CopyCodeHandler;
            view.EventClose -= CloseHandler;
        }

        #endregion Private Methods

        #region Event Handlers

        private void CopyCodeHandler()
        {
            if (!string.IsNullOrEmpty(_code))
            {
                ClipboardUtility.CopyToClipboard(_code);
            }
            else
            {
                Hide();
                Menu.Get<NavigationController>().SwitchTab(2);
            }
        }

        private void CloseHandler()
        {
            Hide();
            _onClose?.Invoke();
            _onClose = null;
        }

        #endregion Event Handlers
    }
}