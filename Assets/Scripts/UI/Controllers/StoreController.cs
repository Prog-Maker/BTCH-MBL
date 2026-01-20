using System;
using System.Collections.Generic;
using System.Linq;
using Anthill.Inject;
using Cysharp.Threading.Tasks;
using I2.Loc;
using StandaloneHumster;
using TopCore.Store;
using UnityEngine;
using Object = UnityEngine.Object;

namespace TopCore.UI
{
    public class StoreController : IController
    {
        #region Events
        public event Action EventOnShow;
        public event Action EventOnHide; 
        #endregion

        #region Getters / Setters

        public bool isVisible => _view.Visibility == VisibilityState.Showing || _view.Visibility == VisibilityState.Visible;
        public bool isPopUpVisible => _viewPopUp.Visibility == VisibilityState.Showing || _viewPopUp.Visibility == VisibilityState.Visible;
        public bool isBuyInProcess { get; set; }
        public string lastPurchasedProductId { get; private set; }

        public bool isIapInitialized;

        public bool isInitialized { get; protected set; }

        private StoreView _view;
        private StoreView _viewPopUp;
        private StoreView _activeView;

        [Inject] private Game _game;
        [Inject] private GameManagerMaster _gameManager;
        [Inject] private OfferManager _offerManager;
        [Inject] private CameraController _cameraController;
        [Inject] private GameIapManager _gameIapManager;

        private StoreLibrary _storeLibrary;
        private OfferController _offerController;
        private LobbyController _lobbyController;

        private Action _showCompleteCallback;
        private Action<bool> _purchaseComplete;
        private StoreCategory[] _storeCategories;
        private bool _gameStarted;
        private readonly Dictionary<StoreView, bool> _itemsSpawned = new();
        private TransactionPlacementType _placementType;
        private int _tabIndex = -1;

        #endregion Getters / Setters

        #region IController Implementation

        public void Create()
        {
            AntInject.Inject(this);

            _view = ObjectFactory.Create<StoreView>("UI/StoreView/StoreView", _game.canvas.transform);
            _view.HideView(true);
            _itemsSpawned.Add(_view, false);

            _viewPopUp = ObjectFactory.Create<StoreView>("UI/StoreView/StorePopUpView", _game.canvas.transform);
            _viewPopUp.HideView(true);
            _itemsSpawned.Add(_viewPopUp, false);

            LocWrapper.EventLanguageChanged += OnLanguageChangedHandler;
        }

        public void Init()
        {
            _offerController = Menu.Get<OfferController>();
            _lobbyController = Menu.Get<LobbyController>();

            _storeLibrary = Settings.Get<StoreLibrary>();
            isInitialized = true;
        }

        public void Show()
        {
            Show(false);
            EventOnShow?.Invoke();
        }

        public void Hide()
        {
            Hide(false);
            EventOnHide?.Invoke();
        }

        public void Show(bool instant)
        {
            if (isVisible)
            {
                return;
            }

            _activeView = _view;
            lastPurchasedProductId = null;
            AddHandlers();
            _view.Show(instant);
        }

        public void Hide(bool instant)
        {
            if (!isVisible)
            {
                return;
            }

            _activeView = null;
            RemoveHandlers();
            _view.Hide(instant);
            _tabIndex = -1;
            _lobbyController.ShowCommonResources(true);
        }

        public void Destroy()
        {
            Object.Destroy(_view.gameObject);
            Object.Destroy(_viewPopUp.gameObject);
            _view = null;
            _viewPopUp = null;
            LocWrapper.EventLanguageChanged -= OnLanguageChangedHandler;
        }

        #endregion IController Implementation

        #region PopUp

        public void ShowPopUp()
        {
            Debug.Log("POP UP");
            if (isPopUpVisible)
            {
                return;
            }

            GameWallet.SetCurrencyVariables(_view.currencyBar.currencyVariables);
            _activeView = _viewPopUp;
            lastPurchasedProductId = null;

            AddHandlersPopUp();
            _viewPopUp.Show(false);
            _viewPopUp.FitContent();
        }

        public void HidePopUp()
        {
            if (!isPopUpVisible)
            {
                return;
            }

            _activeView = isVisible ? _view : null;

            RemoveHandlersPopUp();
            _viewPopUp.Hide(false);
        }

        public StoreController PrepareItemsPopUp(StoreCategory[] storeCategories, bool isRefresh = false)
        {
            PrepareItems(_viewPopUp, storeCategories, true, isRefresh);
            return this;
        }

        public void RefreshItemsPopUp(bool reSpawnItems = false)
        {
            RefreshItems(_viewPopUp, reSpawnItems);
        }

        #endregion PopUp

        #region Public Methods

        public StoreController OnShowComplete(Action callback)
        {
            _showCompleteCallback = callback;
            return this;
        }

        public async void MoveToGroup(int groupIndex)
        {
            await UniTask.WaitUntil(() => _view.Visibility == VisibilityState.Visible);
            _view.CenterGroup(groupIndex);
        }

        public async void MoveToCategoryId(string categoryId)
        {
            await UniTask.WaitUntil(() => _view.Visibility == VisibilityState.Visible);
            _view.CenterCategoryId(categoryId);
        }

        public StoreController PrepareItems(StoreCategory[] storeCategories, bool isPopUp = false, bool isRefresh = false)
        {
            PrepareItems(isPopUp ? _viewPopUp : _view, storeCategories, isPopUp, isRefresh);
            if (!isRefresh)
            {
                //SpawnTabs(storeCategories, _tabIndex);
                _lobbyController.ShowCommonResources(true);
            }

            CheckOfflineTimers(storeCategories);

            return this;
        }

        public void RefreshItems(bool reSpawnItems = false)
        {
            if (_view.IsVisible)
            {
                bool isOffer = _offerController.isVisible;
                if (isOffer)
                {
                    _offerManager.UpdateOffersState(OfferCheckPlaceName.All);
                    _storeCategories = Settings.Get<StoreLibrary>().GetActiveStoreCategories();

                    RefreshItems(_view, true);
                }
                else
                {
                    RefreshItems(_view, reSpawnItems);
                }
            }

            if (_viewPopUp.IsVisible)
            {
                RefreshItems(_viewPopUp, reSpawnItems);
            }
        }

        public void RestorePurchasesComplete()
        {
            //Menu.Get<DialogController>().Reset().ShowCloseButton(false)
            //    .SetButton1(ScriptLocalization.Buttons.Ok, null)
            //    .SetDialogText(ScriptLocalization.Labels.PurchasesRestored)
            //    .SetTitleText(ScriptLocalization.Labels.Purchases).Show();
        }

        public StoreController SetPlacementType(TransactionPlacementType placementType)
        {
            _placementType = placementType;
            return this;
        }

        public void RefreshView()
        {
            if (isVisible)
            {
                RefreshItems();
            }

            if (isPopUpVisible)
            {
                RefreshItemsPopUp();
            }
        }

        public void UpdateItem(StoreProductData storeProductData)
        {
            _view.UpdateItem(storeProductData);
        }


        public void SetTabIndex(int index)
        {
            _tabIndex = index;
        }

        #endregion Public Methods

        #region Private Methods

        private void AddHandlers()
        {
            _view.EventClose += CloseHandler;
            _view.EventItemClick += ItemClickHandler;
            _view.EventTimerComplete += TimerCompleteHandler;
            _view.EventClaim += ClaimHandler;
            _view.EventTabChanged += TabChangedHandler;
            _view.showBehavior.OnFinished += ShowCompleteHandler;
            _view.EventBack += CloseHandler;
        }

        private void RemoveHandlers()
        {
            _view.EventClose -= CloseHandler;
            _view.EventItemClick -= ItemClickHandler;
            _view.EventTimerComplete -= TimerCompleteHandler;
            _view.EventClaim -= ClaimHandler;
            _view.EventTabChanged -= TabChangedHandler;
            _view.showBehavior.OnFinished -= ShowCompleteHandler;
            _view.EventBack -= CloseHandler;
        }



        private void AddHandlersPopUp()
        {
            _viewPopUp.EventClose += CloseHandler;
            _viewPopUp.EventItemClick += ItemClickHandler;
            _viewPopUp.showBehavior.OnFinished += ShowCompleteHandler;
            _viewPopUp.EventBack += CloseHandler;
        }

        private void RemoveHandlersPopUp()
        {
            _viewPopUp.EventClose -= CloseHandler;
            _viewPopUp.EventItemClick -= ItemClickHandler;
            _viewPopUp.showBehavior.OnFinished -= ShowCompleteHandler;
            _viewPopUp.EventBack -= CloseHandler;
        }

        private void PrepareItems(StoreView view, StoreCategory[] storeCategories, bool isPopUp, bool isRefresh = false)
        {
            _storeCategories = storeCategories;

            if (!isRefresh)
            {
                view.ClearItems();
            }

            foreach (var category in storeCategories)
            {
                if (!category.isActive)
                {
                    continue;
                }

                if (!isRefresh)
                {
                    var prefabType = category.products.Length > 0 && category.products[0].overrideProductPrefab
                                         ? category.products[0].productPrefab
                                         : null;
                    view.AddCategory(category.categoryId, category.tabId, category.title, category.color, category.columnCount, category.categoryPrefabName, prefabType);
                }
                else
                {
                    view.UpdateCategory(category.categoryId, category.title);
                }

                foreach (var item in category.products)
                {
                    if (!_storeLibrary.IsAvailable(item))
                    {
                        if (isRefresh)
                        {
                            view.RemoveItem(item.storeProductId);
                        }

                        continue;
                    }

                    var itemPrefabType = item.overrideProductPrefab ? item.productPrefab : null;

                    if (isRefresh)
                    {
                        view.UpdateItem(item);
                    }
                    else
                    {
                        view.AddItem(category.categoryPrefabName, itemPrefabType, item);
                    }
                }
            }

            view.RemoveEmptyGroups();

            if (isRefresh)
            {
                return;
            }

            if (!isPopUp)
            {
                view.AddEmptyUpgradeGroup();
            }

            _itemsSpawned[view] = true;
        }

        private void SpawnTabs(StoreCategory[] storeCategories, int tabIndex)
        {
            string[] tabs = storeCategories.Select(c => c.tabId).Distinct().ToArray();
            var tabsWithTitle = from tabId in tabs let tabTitle = _storeLibrary.GetTabTitle(tabId) select (tabId, tabTitle);
            _view.SpawnTabs(tabsWithTitle.ToArray(), tabIndex);
        }

        private void RefreshItems(StoreView view, bool reSpawnItems = false)
        {
            bool isRefresh = _itemsSpawned[view] && !reSpawnItems;
            bool isPopUp = _viewPopUp.IsVisible;
            PrepareItems(_storeCategories, isPopUp, isRefresh);
        }

        private void CheckOfflineTimers(StoreCategory[] storeCategories)
        {
            foreach (var storeCategory in storeCategories)
            {
                foreach (var product in storeCategory.products)
                {
                    //int loopsCount = SaveableTimer.GetOfflineLoopsCount(product.timerName);
                    var productPropertyTimer = product.productProperties.FirstOrDefault(p => p.propertyName == StoreProductPropertyNameEnum.Timer);
                    if (productPropertyTimer == null)
                    {
                        continue;
                    }
                    //int loopsCount = SaveableTimer.GetLoopsCompletedCount(product.timerName);
                    //var productProperty = product.productProperties.FirstOrDefault(p => p.propertyName == StoreProductPropertyNameEnum.ClaimCount);
                    //if (productProperty != null && loopsCount > productProperty.claimCount)
                    //{
                    //    loopsCount = productProperty.claimCount;
                    //}
                    //SaveableTimer.ResetLoopsCompletedCount(product.timerName);
                    Debug.Log($"CheckOfflineTimers: product.storeProductId = {product.storeProductId}");// loopsCount = {loopsCount}");
                    TimerCompleteHandler(product.storeProductId);
                }
            }
        }

        private void ShowResourcesPopUp(StoreCurrencyNameEnum resource)
        {
            var storeCategories = Settings.Get<StoreLibrary>().GetResourcesCategories(resource);
            SetPlacementType(TransactionPlacementType.ResourcesShop).PrepareItemsPopUp(storeCategories).ShowPopUp();
        }

        private void ShowPreviewDialog(StoreProductData storeItem)
        {
            var chestData = storeItem.content.items.FirstOrDefault(i => i.contentType == ProductContentTypeEnum.Chest)?.chestData;
            if (chestData == null)
            {
                throw new Exception($"storeItem {storeItem.storeProductId} not contain chest data");
            }

            string title = storeItem.title;
            int epicCardsCount = chestData.GetCardsCount(CardRarity.Epic);
            int rareCardsCount = chestData.GetCardsCount(CardRarity.Rare);
            int commonCardsCount = chestData.GetCardsCount(CardRarity.Common);

            string info = ScriptLocalization.Labels.PossibleRewards;
            int cardsCount = epicCardsCount + rareCardsCount + commonCardsCount;
            var nodesCount = chestData.GetNodesRange();
            string claimText = GetClaimText();
            string cardsInfo = $"{ScriptLocalization.Labels.Total}x{cardsCount}";
            if (epicCardsCount > 0)
            {
                cardsInfo = $"{ScriptLocalization.Labels.AtLast.ToLower()}:{epicCardsCount} <color=#B71DE9>{ScriptLocalization.Cards.Epic.ToUpper()}" +
                            $"<br>{cardsInfo}";
            }

            (string, string)[] rewards =
            {
                (string.Empty, cardsInfo),
                (string.Empty, $"{nodesCount.x}-{nodesCount.y}")
            };

            if (storeItem.IsTimerActive() && storeItem.claimCountLeft == 0)
            {
                var storeProductInfo = storeItem.ToStoreProductInfo();
                //Debug.Log($"ShowPreviewDialog: ChestTimerInfo = {ScriptLocalization.Store.ChestTimerInfo} ChestTimerInfo2 = {ScriptLocalization.Store.ChestTimerInfo2}");
                int claimCount = storeItem.productProperties.FirstOrDefault(p => p.propertyName == StoreProductPropertyNameEnum.ClaimCount)?.claimCount ?? 1;
                info = $"<color=#5BD267>{string.Format(ScriptLocalization.Store.ChestTimerInfo, chestData.title)}</color><br>" +
                       $"<color=#494FFF>{string.Format(ScriptLocalization.Store.ChestTimerInfo2, claimCount)}</color><br>" +
                       info;
                _view.previewDialog.InitWithTimer(storeItem.storeProductId, title, info, rewards, claimText, storeItem.timerName, storeProductInfo).Show();
            }
            else
            {
                _view.previewDialog.Init(storeItem.storeProductId, title, info, rewards, claimText).Show();
            }

            return;

            string GetClaimText()
            {
                if (storeItem.purchaseSource == PurchaseSourceEnum.InAppStore)
                {
                    return "тут будет цена";
                }

                if (storeItem.purchaseSource == PurchaseSourceEnum.Game)
                {
                    switch (storeItem.gameProduct.priceType)
                    {
                        case StoreCurrencyNameEnum.None:
                            break;

                        case StoreCurrencyNameEnum.Currency:
                            int iconIndex = GameWallet.GetCurrencyIconIndex(storeItem.gameProduct.currency);
                            var price = storeItem.gameProduct.GetPrice();
                            return GameWallet.HasCurrency(storeItem.gameProduct.currency, price) ? 
                                       $"{ScriptLocalization.Buttons.Buy}<sprite={iconIndex}>{price.ToRoundedString()}" : 
                                       $"{ScriptLocalization.Buttons.Buy}<sprite={iconIndex}><color=red>{price.ToRoundedString()}</color>";

                        case StoreCurrencyNameEnum.Ad:
                            return $"{ScriptLocalization.Buttons.Take}<sprite=17>";

                        case StoreCurrencyNameEnum.Free:
                            return $"{ScriptLocalization.Buttons.Take}<sprite=17>";

                        default:
                            throw new ArgumentOutOfRangeException();
                    }
                }

                return string.Empty;
            }
        }

        #endregion Private Methods

        #region Event Handlers

        private void CloseHandler()
        {
            if (isPopUpVisible)
            {
                HidePopUp();
            }
            else if (isVisible)
            {
                Menu.Get<NavigationController>().SwitchTab(2);
            }
        }

        private void ShowCompleteHandler()
        {
            _showCompleteCallback?.Invoke();
            _showCompleteCallback = null;
        }

        private void ItemClickHandler(string itemId)
        {
            var storeItem = _storeLibrary.GetProductById(itemId);
            if (storeItem == null)
            {
                throw new NullReferenceException($"Item {itemId} not found in Store Library");
            }

            if (storeItem.showViewOnClick && storeItem.IsTimerActive() && storeItem.claimCountLeft == 0)
            {
                ShowPreviewDialog(storeItem);
                return;
            }

            ClaimHandler(itemId);
        }

        private void TabChangedHandler(string tabId)
        {
            _lobbyController.ShowCommonResources(tabId != "Vaults");
        }

        private void TimerCompleteHandler(string itemId)
        {
            var storeItem = _storeLibrary.GetProductById(itemId);
            if (storeItem == null)
            {
                throw new NullReferenceException($"Item {itemId} not found in Store Library");
            }
            int loopsCount = SaveableTimer.GetLoopsCompletedCount(storeItem.timerName);
            Debug.Log($"TimerCompleteHandler: itemId = {itemId} loopsCount = {loopsCount}");

            storeItem.TimerCompleted(loopsCount);
            _view.UpdateItem(storeItem);
        }

        private void ClaimHandler(string itemId)
        {
            var storeItem = _storeLibrary.GetProductById(itemId);
            if (storeItem == null)
            {
                throw new NullReferenceException($"Item {itemId} not found in Store Library");
            }

            void BuyWithoutPopup()
            {
                if (storeItem.purchaseSource == PurchaseSourceEnum.InAppStore) //IAP
                {
                    Menu.Get<LockScreenController>()
                        .SetLockImageColor(Color.black.GetChangedAlpha(0.8f))
                        .SetLockText(LocWrapper.GetTranslation("Labels/ProcessingPurchases")).Show(true);
                    isBuyInProcess = true;
#if UNITY_EDITOR
                    if (itemId == "VipSubscription")
                    {
                        _gameIapManager.SetDebugSubscribed(true);
                        OnPurchaseComplete(true);
                        return;
                    }
#endif
                    _gameIapManager.BuyProduct(storeItem.inAppProduct.productId, false, OnPurchaseComplete);
                    //VoodooSauce.Purchase(storeItem.inAppProduct.productId);
                }
                else //Game Currency
                {
                    if (_gameIapManager.BuyInIngameStore(storeItem))
                    {
                        _offerManager.UpdateOffersState(OfferCheckPlaceName.IapPurchased);
                        RefreshView();
                    }
                }
            }

            switch (storeItem.content.openType)
            {
                case ProductContentOpenTypeEnum.None:
                    BuyWithoutPopup();
                    break;

                case ProductContentOpenTypeEnum.PopUp:
                    Menu.Get<OfferController>().Prepare(storeItem.ToStoreProductInfo()).Show();
                    break;

                case ProductContentOpenTypeEnum.LootBoxView:
                    break;

                default:
                    throw new ArgumentOutOfRangeException();
            }

            void OnPurchaseComplete(bool value)
            {
                Menu.Get<LockScreenController>().Hide();
                if (value)
                {
                    //_gameManager.CallEventPurchaseSuccess();
                    _offerManager.UpdateOffersState(OfferCheckPlaceName.IapPurchased);
                }

                isBuyInProcess = false;
                RefreshView();
                Menu.Get<BoostNotificationController>().UpdateState();
            }
        }

        private void OnLanguageChangedHandler()
        {
            if (!_gameStarted)
            {
                _gameStarted = true;
                return;
            }

            if (_storeCategories == null || _storeCategories.Length == 0)
            {
                return;
            }

            RefreshItems();
        }

        #endregion Event Handlers


    }
}