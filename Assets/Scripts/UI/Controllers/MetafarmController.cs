using Anthill.Inject;
using StandaloneHumster;
using System;
using Object = UnityEngine.Object;

namespace TopCore.UI
{
    public class MetafarmController : IController
    {
        public event Action EventStartMining;

        #region Private Variables
        private MetafarmPrizeController _prizeController;
        private MetafarmPromoController _promoController;
        private NavigationController _navigationController;
        private LobbyController _lobbyController;
        private MetafarmData _metafarmData;
        private PlayerData _playerData;
        #endregion

        #region Getters / Setters
        public MetafarmView view { get; private set; }

        [Inject] private Game _game;
        [Inject] private ProgressionMetafarm _progressionMetafarm;
        public bool isVisible => view.IsShowing || view.IsVisible;

        #endregion Getters / Setters

        #region IController Implementation
        public void Create()
        {
            AntInject.Inject(this);
            view = ObjectFactory.Create<MetafarmView>("UI/MetafarmView/MetafarmView", _game.canvas.transform);
            view.HideView(true);
        }

        public void Init()
        {
            _prizeController = Menu.Get<MetafarmPrizeController>();
            _promoController = Menu.Get<MetafarmPromoController>();
            _navigationController = Menu.Get<NavigationController>();
            _lobbyController = Menu.Get<LobbyController>();
            _metafarmData = Settings.Get<MetafarmData>();
            _playerData = Settings.Get<PlayerData>();

            _promoController.EventRankReached += UpRankHandler;

            view.SetData(_metafarmData, _playerData);
            _progressionMetafarm.Init(_metafarmData, this, _navigationController);
        }

        public void Destroy()
        {
            Object.Destroy(view.gameObject);
            view = null;

            _promoController.EventRankReached -= UpRankHandler;
        }

        public void Show(bool instant = false)
        {
            AddHandlers();
            _lobbyController.ShowCommonResources(false);
            view.SetData(_metafarmData, _playerData).Show(instant);
            ShowPromoView();
        }

        public void Hide(bool instant = false)
        {
            RemoveHandlers();
            _lobbyController.ShowCommonResources(true);
            view.Hide(instant);
        }

        #endregion IController Implementation

        #region Public Methods
        public void UpdateViewState()
        {
            view.UpdateVisualState();
        }

        public void UpdateVisualState()
        {
            view.UpdateVisualState();
        }

        public void UpdateProgressBarTexts()
        {
            view.UpdateProgressBarTexts();
        }

        public void UpdateProgressBar()
        {
            view.UpdateProgressBar();
        }
        #endregion

        #region Private Methods

        private void AddHandlers()
        {
            view.EventStartMineClick += StartMiningHandler;
            view.EventClaimClick += ClaimHandler;
        }

        private void RemoveHandlers()
        {
            view.EventStartMineClick -= StartMiningHandler;
            view.EventClaimClick -= ClaimHandler;
        }



        private void ShowPromoView()
        {
            if (_metafarmData.isRankReached && !_metafarmData.isMining && !_metafarmData.isMiningDone)
            {
                _promoController.Show();
            }
        }

        #endregion Private Methods

        #region Event Handlers
        private void StartMiningHandler()
        {
            _metafarmData.StartMining();
            view.StartMining();

            EventStartMining?.Invoke();
        }

        private void ClaimHandler()
        {
            _prizeController.Show();

            view.StopMining();
        }

        private void UpRankHandler()
        {
            view.UpdateTexts();
        }

        #endregion
    }
}