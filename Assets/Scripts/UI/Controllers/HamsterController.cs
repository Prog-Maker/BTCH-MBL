using System;
using Anthill.Inject;
using StandaloneHumster;
using Object = UnityEngine.Object;

namespace TopCore.UI
{
    public class HamsterController : IController
    {
        public event Action EventRankUp;

        #region Getters / Setters

        public HamsterView view { get; private set; }

        [Inject] private Game _game;

        private PlayerData _playerData;
        private MissionLibrary _missionLibrary;
        private PromoCodesController _promoCodesController;
        private ChestController _chestController;
        private NoInternetConnectionController _noInternetConnectionController;
        private LigueName _ligue;
        public bool isVisible => view.IsShowing || view.IsVisible;

        #endregion Getters / Setters

        #region IController Implementation

        public void Create()
        {
            AntInject.Inject(this);
            view = ObjectFactory.Create<HamsterView>("UI/HamsterView/HamsterView", _game.canvas.transform);
            view.HideView(true);
        }

        public void Init()
        {
            _playerData = Settings.Get<PlayerData>();
            _missionLibrary = Settings.Get<MissionLibrary>();
            _promoCodesController = Menu.Get<PromoCodesController>();
            _chestController = Menu.Get<ChestController>();
            _noInternetConnectionController = Menu.Get<NoInternetConnectionController>();
        }

        public void Destroy()
        {
            Object.Destroy(view.gameObject);
            view = null;
        }

        public void Show(bool instant = false)
        {
            AddHandlers();
            _ligue = _playerData.GetCurrentLigue();
            UpdateView();
            view.prevLigueButton.SetInteractable(_ligue > LigueName.Bronze);
            view.nextLigueButton.SetInteractable(_ligue < LigueName.Special);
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
            view.EventTutorial += TutorialHandler;
            view.EventRankUp += RankUpHandler;
            view.EventChangeLigue += ChangeLigueHandler;
            view.EventPromo += PromoHandler;
        }

        private void RemoveHandlers()
        {
            view.EventSettings -= SettingsHandler;
            view.EventTutorial -= TutorialHandler;
            view.EventRankUp -= RankUpHandler;
            view.EventChangeLigue -= ChangeLigueHandler;
            view.EventPromo -= PromoHandler;
        }

        private void UpdateView()
        {
            bool isCurrentLigue = _ligue == _playerData.GetCurrentLigue();
            int missionsComplete = isCurrentLigue ? _missionLibrary.GetMissionsCompleteCount() : 0;
            int missionsCount = isCurrentLigue ? _missionLibrary.GetMaxMissionsInCurrentRank() : 0;
            int unclaimedMissions = isCurrentLigue ? _missionLibrary.GetUnclaimedMissionsCount() : 0;
            bool isMaxRank = _playerData.IsMaxRank();

            int liguePosition = 0;
            if (_ligue < _playerData.GetCurrentLigue())
            {
                liguePosition = -1;
            }

            if (_ligue > _playerData.GetCurrentLigue())
            {
                liguePosition = 1;
            }

            int ligueMinRank = _playerData.GetLigueMinRank(_ligue);
            string ligueTitle = _playerData.GetLigueTitle(_ligue);
            switch (liguePosition)
            {
                case 0:
                    view.UpdateView(_playerData.rank, ligueTitle, _playerData.GetRankIcon(), _playerData.GetRankGlowColor(), missionsComplete, missionsCount, unclaimedMissions, isMaxRank);
                    break;

                case -1:
                case 1:
                    view.UpdateView(ligueTitle, liguePosition, _playerData.GetLigueIcon(_ligue), _playerData.GetLigueGlowColor(_ligue), ligueMinRank);
                    break;
            }

            view.SetLeagueIndex((int)_ligue - 1);
        }

        private async void SendRegisterEvent(Action<string> callback)
        {
            await PromoCodeService.RegisterEvent();

            if (!PromoCodeService.hasCode)
            {
                return;
            }

            string code = await PromoCodeService.GetPromoCode();
            callback?.Invoke(code);
        }

        #endregion Private Methods

        #region Event Handlers

        private void SettingsHandler()
        {
            Menu.Get<SettingsController>().OnClose(UpdateView).Show();
        }

        private void TutorialHandler()
        {
            Menu.Get<TutorialController>().Show();
        }

        private void RankUpHandler()
        {
            view.EnableRankUpButton(false);
            _noInternetConnectionController.CheckConnection(isConnected =>
            {
                if (isConnected)
                {
                    var rewardChest = _missionLibrary.GetRankReward();
                    int rank = _playerData.rank + 1;
                    _chestController.SetChest(rewardChest, rank, true).ShowCloseButton(false).SetOnClaim(ClaimRewards).SetOnClose(RewardTaken).Show();
                    SendRegisterEvent(code => _chestController.SetPromoCode(code));
                    view.EnableRankUpButton(true);
                }
                else
                {
                    _noInternetConnectionController.SetOnRetry(RankUpHandler).SetOnClose(()=>  view.EnableRankUpButton(true)).Show();
                }
            });

            return;

            void ClaimRewards()
            {
                Settings.Get<PlayerData>().LevelUp();
                Menu.Get<LobbyController>().UpdateRank();
                EventRankUp?.Invoke();
            }

            void RewardTaken()
            {
                Menu.Get<NavigationController>().UpdateNotifications();
                _ligue = _playerData.GetCurrentLigue();
                UpdateView();
            }
        }

        private void ChangeLigueHandler(bool isForward)
        {
            _ligue += isForward ? 1 : -1;
            if (_ligue == LigueName.None)
            {
                _ligue = LigueName.Bronze;
            }

            view.prevLigueButton.SetInteractable(_ligue > LigueName.Bronze);
            view.nextLigueButton.SetInteractable(_ligue < LigueName.Special);
            UpdateView();
        }

        private void PromoHandler()
        {
            string code = PromoCodeService.lastCode;
            bool isHasPromoCode = !string.IsNullOrEmpty(code);
            _promoCodesController.SetOnClose(() => view.ShowPromoButton(true, false));
            if (isHasPromoCode)
            {
                _promoCodesController.SetCode(code).Show();
            }
            else
            {
                _promoCodesController.SetLocked().Show();
            }
        }

        #endregion Event Handlers
    }
}