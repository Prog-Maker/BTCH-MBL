using System;
using Anthill.Inject;
using StandaloneHumster;
using TopCore.Store;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace TopCore.UI
{
    public class NavigationController : IController
    {
        #region Getters / Setters

        public bool isInitialized { get; protected set; }
        public NavigationView view { get; private set; }

        [Inject] private Game _game;
        [Inject] private GameManagerMaster _gameManager;

        private int _activeTabIndexIndex = -1;

        #region Controllers & Settings

        private LobbyController _lobbyController;
        private StoreController _storeController;
        private MineController _mineController;
        private MetafarmController _metafarmController;
        private CardsCollectionController _cardsCollectionController;
        private HamsterController _hamsterController;
        private StoreLibrary _storeLibrary;

        #endregion Controllers & Settings

        public event Action EventShow;

        #endregion Getters / Setters

        #region IController Implementation

        public void Create()
        {
            AntInject.Inject(this);
            view = ObjectFactory.Create<NavigationView>("UI/NavigationView/NavigationView", _game.canvas.transform);
            view.HideView(true);
        }

        public void Init()
        {
            _lobbyController = Menu.Get<LobbyController>();
            _storeController = Menu.Get<StoreController>();
            _mineController = Menu.Get<MineController>();
            _metafarmController = Menu.Get<MetafarmController>();
            _cardsCollectionController = Menu.Get<CardsCollectionController>();
            _hamsterController = Menu.Get<HamsterController>();
            _storeLibrary = Settings.Get<StoreLibrary>();

            isInitialized = true;
        }

        public void Destroy()
        {
            Object.Destroy(view.gameObject);
            view = null;
        }

        public void Show()
        {
            Show(false);
            EventShow?.Invoke();
        }

        public void Hide()
        {
            _activeTabIndexIndex = -1;
            Hide(false);
        }

        public void Show(bool instant)
        {
            if (view.IsVisible)
            {
                return;
            }

            AddHandlers();
            view.Show(instant);
            ChangeToDefaultTab();
        }

        public void Hide(bool instant)
        {
            if (!view.IsVisible)
            {
                return;
            }

            RemoveHandlers();
            view.Hide(instant);
        }

        #endregion IController Implementation

        public void SwitchTab(int index, bool isntant = false)
        {
            ChangeTab(index);
            view.ActivateTab(index, isntant);
        }

        public Button GetNavigationButton(int index)
        {
            return view.tabs[index].button;
        }

        public void UpdateNotifications()
        {
            view.UpdateNotificationsStates();
        }

        #region Private Methods

        private void AddHandlers()
        {
            view.EventTabChanged += TabChangedHandler;
        }

        private void RemoveHandlers()
        {
            view.EventTabChanged -= TabChangedHandler;
        }

        private void ChangeToDefaultTab()
        {
            UpdateLockedTabs();
            view.showBehavior.OnFinished += ActivateIndustryTab;

            return;

            void ActivateIndustryTab()
            {
                view.showBehavior.OnFinished -= ActivateIndustryTab;
                if (_activeTabIndexIndex == -1)
                {
                    SwitchTab(2, true);
                }
            }
        }

        private void UpdateLockedTabs()
        {
            //view.LockTab(3, true, $"Open on level 5");
        }

        private void ChangeTab(int tabIndex)
        {
            if (tabIndex == _activeTabIndexIndex)
            {
                return;
            }

            ExitState(_activeTabIndexIndex);
            _activeTabIndexIndex = tabIndex;
            EnterState(_activeTabIndexIndex);
        }

        private void EnterState(int stateIndex)
        {
            switch (stateIndex)
            {
                case 0:
                {
                    EnterHamsterState();
                    break;
                }
                case 1:
                {
                    EnterCardsState();
                    break;
                }
                case 2:
                {
                    EnterMineState();
                    break;
                }
                case 3:
                {
                    EnterVaultsState();
                    break;
                }
                case 4:
                {
                    EnterMetafarmState();
                    break;
                }
            }
        }

        private void ExitState(int stateIndex)
        {
            switch (stateIndex)
            {
                case 0:
                {
                    ExitHamsterState();
                    break;
                }
                case 1:
                {
                    ExitCardsState();
                    break;
                }
                case 2:
                {
                    ExitMineState();
                    break;
                }
                case 3:
                {
                    ExitVaultsState();
                    break;
                }
                case 4:
                {
                    ExitMetafarmState();
                    break;
                }
            }
        }

        #endregion Private Methods

        #region States

        private void EnterHamsterState()
        {
            if (!_hamsterController.isVisible)
            {
                _hamsterController.Show();
            }
        }

        private void ExitHamsterState()
        {
            _hamsterController.Hide();
        }

        private void ExitCardsState() 
        { 
            _cardsCollectionController.Hide();
        }

        private void EnterCardsState() 
        {
            if (!_cardsCollectionController.isVisible)
            {
                _cardsCollectionController.Show();
            }
        }

        private void EnterMineState()
        {
            if (!_mineController.isVisible)
            {
                _mineController.Show();
            }

            UpdateNotifications();
            _lobbyController.ShowRankButton(true);
        }

        private void ExitMineState()
        {
            _mineController.Hide();
            _lobbyController.ShowRankButton(false);

        }

        private void EnterVaultsState()
        {
            if (!_storeController.isVisible)
            {
                _storeController.PrepareItems(_storeLibrary.GetActiveStoreCategories()).Show();
            }
            UpdateNotifications();
            _lobbyController.ShowRankButton(true);
        }

        private void ExitVaultsState()
        {
            _storeController.Hide();
            _lobbyController.ShowRankButton(false);
        }

        private void EnterMetafarmState()
        {
            if (!_metafarmController.isVisible)
            {
                _metafarmController.Show();
            }

            UpdateNotifications();
        }

        private void ExitMetafarmState()
        {
            _metafarmController.Hide();
        }

        #endregion States

        #region Event Handlers

        private void TabChangedHandler(int tabIndex)
        {
            ChangeTab(tabIndex);
        }

        #endregion Event Handlers
    }
}