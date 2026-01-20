using Anthill.Inject;
using StandaloneHumster;
using UnityEngine;

namespace TopCore.UI
{
    public class MetafarmPrizeController : IController
    {
        #region Private Variables
        private MetafarmData _metaFarmData;
        private MetafarmController _metafarmController;
        private MetafarmPromoController _promoController;
        #endregion

        #region Getters / Setters
        public MetafarmPrizeView view { get; private set; }

        [Inject] private Game _game;
        public bool isVisible => view.IsShowing || view.IsVisible;

        #endregion Getters / Setters

        #region IController Implementation
        public void Create()
        {
            AntInject.Inject(this);
            view = ObjectFactory.Create<MetafarmPrizeView>("UI/MetafarmPrizeView/MetafarmPrizeView", _game.canvas.transform);
            view.HideView(true);
        }

        public void Init()
        {
            _promoController = Menu.Get<MetafarmPromoController>();
            _metafarmController = Menu.Get<MetafarmController>();
            _metaFarmData = Settings.Get<MetafarmData>();
        }

        public void Destroy()
        {
            Object.Destroy(view.gameObject);
            view = null;
        }

        public void Show(bool instant = false)
        {
            AddHandlers();
            view.SetData(_metaFarmData).Show(instant);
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
            view.EventTakePrizeClick += TakePrizeHandler;
        }

        private void RemoveHandlers() 
        {
            view.EventTakePrizeClick -= TakePrizeHandler;
        }

        #endregion Private Methods

        #region Event Handlers

        private void TakePrizeHandler()
        {
            _metaFarmData.ResetMining();

            _metafarmController.UpdateViewState();

            GameWallet.ChangeBalance(CurrencyNameEnum.Hks, _metaFarmData.currentHksCount);

            Hide();

            if (_metaFarmData.isRankReached)
            {
                _promoController.Show();
            }
        }

        #endregion Private Methods
    }
}