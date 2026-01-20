using System;
using Anthill.Inject;
using StandaloneHumster;
using ArgumentOutOfRangeException = System.ArgumentOutOfRangeException;
using Object = UnityEngine.Object;

namespace TopCore.UI
{
    public class ChestController : IController
    {
        #region Getters / Setters

        public ChestView view { get; private set; }

        [Inject] private Game _game;
        public bool isVisible => view.IsShowing || view.IsVisible;

        #endregion Getters / Setters

        private Action _onClose;
        private Action _onClaim;
        private ChestData.ChestReward[] _chestRewards;

        #region IController Implementation

        public void Create()
        {
            AntInject.Inject(this);
            view = ObjectFactory.Create<ChestView>("UI/ChestView/ChestView", _game.canvas.transform);
            view.HideView(true);
        }

        public void Init()
        {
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
        }

        public void Hide(bool instant = false)
        {
            RemoveHandlers();
            view.Hide(instant);
            Menu.Get<NavigationController>().UpdateNotifications();
        }

        #endregion IController Implementation

        public ChestController SetChest(ChestData chestData, int rank = -1, bool showRankUp = false)
        {
            _chestRewards = chestData.GetChestRewards(rank);
            int playerRank = Settings.Get<PlayerData>().rank + 1;
            bool needShowPromoCode = showRankUp && playerRank % 5 == 0;
            if (!showRankUp)
            {
                playerRank = 0;
            }
            view.UpdateView(chestData.chestType, _chestRewards, needShowPromoCode, playerRank);

            return this;
        }

        public void SetPromoCode(string code)
        {
            view.SetPromoCode(code);
        }

        public ChestController SetOnClose(Action callback)
        {
            _onClose = callback;
            return this;
        }

        public ChestController SetOnClaim(Action callback)
        {
            _onClaim = callback;
            return this;
        }

        public ChestController ShowCloseButton(bool value)
        {
            view.closeButton.gameObject.SetActive(value);
            return this;
        }
        #region Private Methods

        private void AddHandlers()
        {
            view.EventClose += CloseHandler;
            view.EventClaim += ClaimHandler;
        }

        private void RemoveHandlers()
        {
            view.EventClose -= CloseHandler;
            view.EventClaim -= ClaimHandler;
        }

        #endregion Private Methods

        #region Event Handlers

        private void CloseHandler()
        {
            Hide();
            _onClose?.Invoke();
            _onClose = null;
        }

        private void ClaimHandler()
        {
            foreach (var reward in _chestRewards)
            {
                switch (reward.contentType)
                {
                    case ChestData.ChestContentType.None:
                        break;
                    case ChestData.ChestContentType.Card:
                        reward.card.AddCard((int)reward.count.value);
                        break;
                    case ChestData.ChestContentType.Resource:
                        GameWallet.ChangeBalance(reward.currency, reward.count);
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }

            _chestRewards = null;
            _onClaim?.Invoke();
            _onClaim = null;
            //_onClose?.Invoke(true);
            //Hide();
        }
        #endregion Event Handlers


    }
}