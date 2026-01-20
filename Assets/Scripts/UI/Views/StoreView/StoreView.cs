using System;
using System.Collections.Generic;
using System.Linq;
using Anthill.Inject;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using NaughtyAttributes;
using StandaloneHumster;
using StoreOffer;
using TopCore.Store;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace TopCore.UI
{
    public class StoreView : UIView
    {
        #region Inner Classes

        [Serializable]
        public class StoreCategoryPrefab
        {
            public string catagoryPrefabName;
            [FormerlySerializedAs("storeCategoryUiPrefab")] public StoreCategoryElement storeCategoryElementPrefab;
            public StoreProductUi storeProductUiPrefab;
        }

        [Serializable]
        public class StoreProductPrefab
        {
            public string prefab;
            public StoreProductUi storeProductUiPrefab;
        }

        #endregion Inner Classes

        #region Public Variables

        public event Action EventClose;
        public event Action<string> EventItemClick;
        public event Action<string> EventTimerComplete;
        public event Action<string> EventClaim;
        public event Action<string> EventTabChanged;

        public CurrencyBar currencyBar;
        public Button closeButton;
        public StoreCategoryPrefab[] storeCategoryPrefabs;
        public StoreProductPrefab[] storeItemPrefabs;
        public GameObject upgradeEmptyGroupPrefab;

        public RectTransform itemsContainer;

        public ScrollRect scrollRect;
        public bool fitByHeight;
        [ShowIf("fitByHeight")] public RectTransform titleText;
        [ShowIf("fitByHeight")] public RectTransform container;

        public PreviewDialogElement previewDialog;

        [Header("Tabs")]
        public StoreTabToggle storeTabTogglePrefab;
        public ToggleGroup storeTabsContainer;
        #endregion Public Variables

        #region Private Variables

        [Inject] private Game _game;
        [Inject] private CameraController _cameraController;

        private bool _isHasHandlers;
        private readonly Dictionary<int, List<StoreProductUi>> _items = new();
        private readonly List<StoreCategoryElement> _groups = new();
        private readonly List<StoreTabToggle> _tabs = new();

        #endregion Private Variables

        #region Unity Calls

        protected override void Awake()
        {
            base.Awake();
            AntInject.Inject(this);
        }

        #endregion Unity Calls

        #region Public Methods

        public void Show(bool instant)
        {
            AddHandlers();
            ShowView(instant);
            previewDialog.Hide(true);
        }

        public void Hide(bool instant)
        {
            RemoveHandlers();
            HideView(instant);
        }

        public void HideOnClick()
        {
            CloseHandler();
        }

        public void ClearItems()
        {
            itemsContainer.DestroyChildren();
            _items.Clear();
            _groups.Clear();
        }

        public void AddCategory(string categoryId,string tabId, string title, Color color, int columnCount, string categoryPrefabName,
                                string productPrefab)
        {
            var storeGroupPrefab = storeCategoryPrefabs.FirstOrDefault(p => p.catagoryPrefabName == categoryPrefabName)?.storeCategoryElementPrefab;
            if (storeGroupPrefab == null)
            {
                throw new NullReferenceException($"Prefab for prefabType = {categoryPrefabName} not found in list");
            }

            var group = Instantiate(storeGroupPrefab, itemsContainer);
            if (group.nameText != null)
            {
                group.nameText.text = title;
                group.nameText.color = color;
            }

            group.itemsContainer.DestroyChildren();
            group.Init(categoryId, tabId);
            if (columnCount > 1)
            {
                var storeItemPrefab = GetItemPrefab(categoryPrefabName, productPrefab);
                var cellSize = ((RectTransform)storeItemPrefab.transform).sizeDelta;
                group.gridLayout.cellSize = cellSize;
                group.gridLayout.constraintCount = columnCount;
            }

            _groups.Add(group);
            _items.Add(_items.Count, new List<StoreProductUi>());
            itemsContainer.RefreshCanvas();
        }

        public void UpdateCategory(string categoryId, string title)
        {
            var group = GetGroupById(categoryId);
            if (group == null)
            {
                return;
            }

            group.nameText.text = title;
        }

        public void AddEmptyUpgradeGroup()
        {
            Instantiate(upgradeEmptyGroupPrefab, itemsContainer);
        }

        public StoreProductUi AddItem(string categoryPrefabName, string productPrefab, StoreProductData productData)
        {
            var group = _groups[^1];
            var storeItemPrefab = GetItemPrefab(categoryPrefabName, productPrefab);
            var item = Instantiate(storeItemPrefab, group.itemsContainer);
            //Debug.Log($"StoreView AddItem productData = {productData.title}");
            item.PrepareItem(productData.ToStoreProductInfo());
            _items[_groups.Count - 1].Add(item);
            item.EventClick += ItemClickHandler;
            item.EventTimerComplete += TimerCompleteHandler;
            return item;
        }

        public StoreProductUi UpdateItem(StoreProductData productData)
        {
            var item = GetItemById(productData.storeProductId);
            if (item == null)
            {
                return null;
                // throw new NullReferenceException($"Item {productData.storeProductId} not found in spawned items");
            }

            item.UpdateItem(productData.ToStoreProductInfo());
            return item;
        }

        public void RemoveItem(string itemId)
        {
            var item = GetItemById(itemId);
            if (item == null)
            {
                return;
            }

            foreach (var itemPair in _items)
            {
                itemPair.Value.Remove(item);
            }

            item.EventClick -= ItemClickHandler;
            item.EventTimerComplete -= TimerCompleteHandler;
            DestroyImmediate(item.gameObject);
            itemsContainer.RefreshCanvas();
        }

        public StoreProductUi GetItem(int groupIndex, int itemIndex)
        {
            return _items[groupIndex][itemIndex];
        }

        public async void CenterSelectedItem(int upgradeIndex, int itemIndex)
        {
            await UniTask.WaitForEndOfFrame(this);
            scrollRect.ScrollToCenter((RectTransform)_items[upgradeIndex][itemIndex].transform);
        }

        public async void CenterGroup(int groupIndex)
        {
            Canvas.ForceUpdateCanvases();
            await UniTask.WaitForEndOfFrame(this);
            scrollRect.DOScrollToCenter((RectTransform)_groups[groupIndex].transform, 10f, Ease.InQuad, RectTransform.Axis.Vertical);
        }

        public async void CenterCategoryId(string categoryId)
        {
            Canvas.ForceUpdateCanvases();
            await UniTask.WaitForEndOfFrame(this);
            var group = _groups.FirstOrDefault(g => g.categoryId == categoryId);
            if (group == null)
            {
                throw new NullReferenceException($"Category with id {categoryId} not found in store");
            }

            scrollRect.DOScrollToCenter((RectTransform)group.transform, 10f, Ease.InQuad, RectTransform.Axis.Vertical);
        }

        public void RemoveEmptyGroups()
        {
            var itemsToRemove = new List<int>();
            for (int i = 0; i < _items.Count; i++)
            {
                if (!_items.ContainsKey(i) || _items[i].Count != 0)
                {
                    continue;
                }

                Destroy(_groups[i].gameObject);
                itemsToRemove.Add(i);
            }

            foreach (int itemToRemove in itemsToRemove)
            {
                _items.Remove(itemToRemove);
            }
        }

        public async void FitContent()
        {
            if (!fitByHeight)
            {
                return;
            }

            await UniTask.DelayFrame(1);
            itemsContainer.RefreshCanvas();

            float height = titleText.sizeDelta.y + itemsContainer.sizeDelta.y;
            container.SetHeight(height);
            Debug.Log($"itemsContainer.sizeDelta.y = {itemsContainer.sizeDelta.y} container.sizeDelta.y = {container.sizeDelta.y} height = {height}");
        }


        public Vector3 GetItemPosition(string itemId, CurrencyNameEnum currencyType = CurrencyNameEnum.None)
        {
            foreach (var value in _items.SelectMany(item => item.Value.Where(value => value.itemId == itemId)))
            {
                if (value.showContent)
                {
                    var pos = value.GetContentPosition(currencyType);
                    if (pos != Vector3.zero)
                    {
                        return pos;
                    }
                }
                return value.rectTransform.position;
            }

            return Vector3.zero;
        }

        public void SpawnTabs((string, string)[] tabs, int tabIndex)
        {
            storeTabsContainer.transform.DestroyChildren();
            _tabs.Clear();
            foreach (var tab in tabs)
            {
                var storeTabToggle = Instantiate(storeTabTogglePrefab, storeTabsContainer.transform);
                storeTabToggle.Init(tab.Item1, tab.Item2);
                storeTabToggle.toggle.group = storeTabsContainer;
                storeTabToggle.SetActive(false);
                _tabs.Add(storeTabToggle);
            }

            if (tabIndex == -1)
            {
                tabIndex = 0;
            }
            _tabs[tabIndex].SetActive(true);
            ToggleTab(tabs[tabIndex].Item1);
        }
        #endregion Public Methods

        #region Private Methods

        private void AddHandlers()
        {
            if (_isHasHandlers)
            {
                return;
            }

            _isHasHandlers = true;

            closeButton.onClick.AddListener(CloseHandler);
            previewDialog.EventClaim += ClaimHandler;
            foreach (var tab in _tabs)
            {
                tab.EventClick += TabClickHandler;
            }
        }

        private void RemoveHandlers()
        {
            if (!_isHasHandlers)
            {
                return;
            }

            closeButton.onClick.RemoveListener(CloseHandler);
            previewDialog.EventClaim -= ClaimHandler;
            foreach (var item in _items.SelectMany(pare => pare.Value))
            {
                item.EventClick -= ItemClickHandler;
                item.EventTimerComplete -= TimerCompleteHandler;
            }
            foreach (var tab in _tabs)
            {
                tab.EventClick -= TabClickHandler;
            }
            _isHasHandlers = false;
        }




        private StoreProductUi GetItemPrefab(string categoryPrefabName, string productPrefab)
        {
            if (!string.IsNullOrEmpty(productPrefab))
            {
                var storeItemPrefab = storeItemPrefabs.FirstOrDefault(p => p.prefab == productPrefab)?.storeProductUiPrefab;
                return storeItemPrefab == null
                           ? throw new NullReferenceException($"Prefab for prefabType = {categoryPrefabName} not found in list")
                           : storeItemPrefab;
            }
            else
            {
                var storeItemPrefab = storeCategoryPrefabs.FirstOrDefault(p => p.catagoryPrefabName == categoryPrefabName)?.storeProductUiPrefab;
                return storeItemPrefab == null
                           ? throw new NullReferenceException($"Prefab for prefabType = {categoryPrefabName} not found in list")
                           : storeItemPrefab;
            }
        }

        private StoreProductUi GetItemById(string itemId)
        {
            var item = _items.SelectMany(group => group.Value).FirstOrDefault(i => i.itemId == itemId);
            return item;
        }

        private StoreCategoryElement GetGroupById(string categoryId)
        {
            var group = _groups.FirstOrDefault(g => g.categoryId == categoryId);

            return group;
        }

        private void ToggleTab(string tabId)
        {
            foreach (var group in _groups)
            {
                group.gameObject.SetActive(group.tabId == tabId);
            }
        }

        #endregion Private Methods

        #region Event Handlers

        private void CloseHandler()
        {
            EventClose?.Invoke();
        }

        private void ItemClickHandler(string itemId)
        {
            EventItemClick?.Invoke(itemId);
        }

        private void TimerCompleteHandler(string itemId)
        {
            EventTimerComplete?.Invoke(itemId);
        }

        private void ClaimHandler(string itemId)
        {
            EventClaim?.Invoke(itemId);
            previewDialog.Hide();
        }

        private void TabClickHandler(string tabId)
        {
            ToggleTab(tabId);
            EventTabChanged(tabId);
        }



        #endregion Event Handlers


    }
}