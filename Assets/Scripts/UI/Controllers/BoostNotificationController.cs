using Anthill.Inject;
using StandaloneHumster;
using UnityEngine;
using Object = UnityEngine.Object;

namespace TopCore.UI
{
    public class BoostNotificationController : IController
    {
        #region Private Variables
        private BoostController _boostController;
        private MineController _mineController;
        private StoreController _storeController;
        private BoostData _boostData;

        private bool _tooltipIsShown = false;
        #endregion

        #region Getters / Setters
        public BoostNotificationView view { get; private set; }

        [Inject] private Game _game;
        public bool isVisible => view.IsShowing || view.IsVisible;

        #endregion Getters / Setters

        #region IController Implementation
        public void Create()
        {
            AntInject.Inject(this);

            view = ObjectFactory.Create<BoostNotificationView>("UI/BoostNotificationView/BoostNotificationView", _game.canvas.transform);
            AddHandlers();
            view.HideView();
        }

        public void Init()
        {
            _boostController = Menu.Get<BoostController>();
            _mineController = Menu.Get<MineController>();
            _storeController = Menu.Get<StoreController>();
            _boostData = Settings.Get<BoostData>();

            view.SetBoostData(_boostData);

            _mineController.EventOnShow += ShowHandler;
            _mineController.EventOnHide += HideHandler;

            _storeController.EventOnShow += ShowHandler;
            _storeController.EventOnHide += HideHandler;

            _boostController.EventAddTime += AddTimeHandler;
        }

        public void Destroy()
        {
            _mineController.EventOnShow -= ShowHandler;
            _mineController.EventOnHide -= HideHandler;
            _boostController.EventAddTime -= AddTimeHandler;

            _storeController.EventOnShow -= ShowHandler;
            _storeController.EventOnHide -= HideHandler;

            RemoveHandlers();
            Object.Destroy(view.gameObject);
            view = null;

            _mineController = null;
            _boostController = null;
            _storeController = null;
        }

        public void Show(bool instant = false)
        {
            view.Show(instant);
            UpdateState();
        }

        public void Hide(bool instant = false)
        {
            view.Hide(instant);
        }

        #endregion IController Implementation

        #region Public Methods

        public void UpdateState()
        {
            view.ShowTooltip(!_tooltipIsShown && !_boostData.boostEnabled && !_boostData.hasVip);
            view.ShowTimer(_boostData.boostEnabled && !_boostData.hasVip);
            //Debug.Log($"BoostNotificationController: _boostData.hasVip = {_boostData.hasVip}");
            view.ShowVipPanel(_boostData.hasVip);
        }
        public void UpdateTimerText()
        {
            view.UpdateTimerText();
        }
        #endregion

        #region Private Methods
        private void AddHandlers()
        {
            view.EventClick += OpenBoostPanelHandler;
        }

        private void RemoveHandlers()
        {
            view.EventClick -= OpenBoostPanelHandler;
        }
        #endregion Private Methods

        #region Event Handlers
        private void ShowHandler()
        {
            if (!isVisible)
            {
                Show();
            }
        }

        private void HideHandler()
        {
            if (isVisible)
            {
                Hide();
            }
        }

        private void OpenBoostPanelHandler()
        {
            _tooltipIsShown = true;
            view.ShowTooltip(!_tooltipIsShown);
            _boostController.Show();
        }

        private void AddTimeHandler()
        {
            view.ShowTimer(_boostData.boostEnabled);
            UpdateTimerText();
        }
        #endregion
    }
}