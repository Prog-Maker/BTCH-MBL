using Anthill.Inject;
using StandaloneHumster;
using Object = UnityEngine.Object;

namespace TopCore.UI
{
    public class LobbyController : IController
    {
        #region Getters / Setters

        public LobbyView view { get; private set; }
        public bool isVisible => view.IsShowing || view.IsVisible;

        [Inject] private Game _game;
        [Inject] private GameManagerMaster _gameManagerMaster;
        private PlayerData _playerData;

        #endregion Getters / Setters

        #region IController Implementation

        public void Create()
        {
            AntInject.Inject(this);
            view = ObjectFactory.Create<LobbyView>("UI/LobbyView/LobbyView", _game.canvas.transform);
            view.HideView(true);
        }

        public void Init()
        {
            _playerData = Settings.Get<PlayerData>();
        }

        public void Destroy()
        {
            Object.Destroy(view.gameObject);
            view = null;
        }

        public void Show(bool instant = false)
        {
            AddHandlers();
            view.Show(instant);
            UpdateView();
            UpdateRank();
        }

        public void Hide(bool instant = false)
        {
            RemoveHandlers();
            view.Hide(instant);
        }

        #endregion IController Implementation

        public void UpdateNotifications()
        {
            view.UpdateNotifications();
        }

        public void UpdateRank()
        {
            view.SetRank(_playerData.rank, _playerData.GetRankIconSmall());
        }

        public void ShowRankButton(bool value)
        {
            view.rankContainer.SetActive(value);
        }

        public void ShowCommonResources(bool value)
        {
            foreach (var currency in view.currencies)
            {
                if (currency.currencyName != CurrencyNameEnum.Hks)
                {
                    currency.gameObject.SetActive(value);
                }
                else
                {
                    currency.gameObject.SetActive(!value);
                }
            }

            view.dividerImage.enabled = value;
        }

        #region Private Methods

        private void AddHandlers()
        {
            view.EventShowRankView += ShowRankViewHandler;
        }

        private void RemoveHandlers()
        {
            view.EventShowRankView -= ShowRankViewHandler;
        }

        private void UpdateView() { }

        #endregion Private Methods

        #region Event Handlers

        private void ShowRankViewHandler()
        {
            Menu.Get<NavigationController>().SwitchTab(0);
        }

        #endregion Event Handlers
    }
}