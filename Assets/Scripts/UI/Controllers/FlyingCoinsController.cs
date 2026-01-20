using System;
using System.Collections.Generic;
using Anthill.Inject;
using UnityEngine;
using Object = UnityEngine.Object;

namespace TopCore.UI
{
    public class FlyingCoinsController : IController
    {
        public bool isInitialized { get; protected set; }

        private FlyingCoinsView _view;

        private Action<bool> _coinCompleteCallback;
        private readonly Dictionary<CurrencyNameEnum, Action<bool>> _coinCompleteCallbacks = new();

        [Inject] private Game _game;
        [Inject] private CameraController _cameraController;

        #region IController Implementation

        public void Create()
        {
            AntInject.Inject(this);
            _view = ObjectFactory.Create<FlyingCoinsView>("UI/FlyingCoinsView/FlyingCoinsView", _game.canvas.transform);
            isInitialized = true;
        }

        public void Init() { }

        public void Show(bool instant = false) { }

        public void Hide(bool instant = false) { }

        public void Destroy()
        {
            Object.Destroy(_view.gameObject);
            _view = null;
        }

        #endregion IController Implementation

        #region Public Methods

        /// <summary>
        ///     Создает определенное количество монет в пространстве UI и запускает их в полет из стартовой
        ///     позиции в финишную.
        /// </summary>
        /// <param name="aAmount">Количество монет для спавна.</param>
        /// <param name="aSpawnPos">Стартовая позиция в координатах SceenSpace.</param>
        /// <param name="aTargetPos">Конечная позиция в координатах SceenSpace.</param>
        public FlyingCoinsController SpawnCoins(int aAmount, RectTransform aSpawnPos, RectTransform aTargetPos, CurrencyNameEnum coinName = default)
        {
            var screenStartPos = _cameraController.uiCamera.WorldToScreenPoint(aSpawnPos.position);
            var screenTargetPos = _cameraController.uiCamera.WorldToScreenPoint(aTargetPos.position);

            var spawnPos = _game.canvas.ScreenToCanvasPosition(screenStartPos);
            var targetPos = _game.canvas.ScreenToCanvasPosition(screenTargetPos);

            AddHandlers();
            _view.SpawnCoins(aAmount, spawnPos, targetPos, coinName);
            return this;
        }

        /// <summary>
        ///     Создает определенное количество монет в пространстве UI и запускает их в полет из стартовой
        ///     позиции в финишную.
        /// </summary>
        /// <param name="aAmount">Количество монет для спавна.</param>
        /// <param name="aSpawnPos">Стартовая позиция в координатах SceenSpace.</param>
        /// <param name="aTargetPos">Конечная позиция в координатах SceenSpace.</param>
        public FlyingCoinsController SpawnCoins(int aAmount, Vector3 aSpawnPos, Vector3 aTargetPos, CurrencyNameEnum coinName = default)
        {
            var spawnPos = _game.canvas.ScreenToCanvasPosition(aSpawnPos);
            var targetPos = _game.canvas.ScreenToCanvasPosition(aTargetPos);

            AddHandlers();
            _view.SpawnCoins(aAmount, spawnPos, targetPos, coinName);
            return this;
        }

        /// <summary>
        ///     Устанавливает одноразовый вызов на событие завершения анимации полета монеты.
        /// </summary>
        /// <param name="aCallback">Ссылка на метод.</param>
        public FlyingCoinsController OnCoinComplete(Action<bool> aCallback)
        {
            _coinCompleteCallback = aCallback;
            return this;
        }

        /// <summary>
        ///     Устанавливает одноразовый вызов на событие завершения анимации полета монеты для конуретной валюты
        /// </summary>
        /// <param name="aCallback">Ссылка на метод.</param>
        public FlyingCoinsController OnCoinComplete(CurrencyNameEnum coinName, Action<bool> aCallback)
        {
            //Debug.Log($"OnCoinComplete: coinName = {coinName}");
            _coinCompleteCallbacks.Add(coinName, aCallback);
            return this;
        }

        #endregion Public Methods

        #region Private Methods

        private void AddHandlers()
        {
            _view.EventCoinMoveCompleted += CoinMoveCompletedHandler;
        }

        private void RemoveHandlers()
        {
            _view.EventCoinMoveCompleted -= CoinMoveCompletedHandler;
        }

        #endregion Private Methods

        #region Event Handlers

        private void CoinMoveCompletedHandler(CurrencyNameEnum coinName, bool isLast)
        {
            if (_coinCompleteCallbacks.TryGetValue(coinName, out var callback))
            {
                callback?.Invoke(isLast);
            }
            else
            {
                _coinCompleteCallback?.Invoke(isLast);
            }

            if (isLast)
            {
                _coinCompleteCallback = null;
                if (_coinCompleteCallbacks.ContainsKey(coinName))
                {
                    _coinCompleteCallbacks.Remove(coinName);
                }

                if (_coinCompleteCallbacks.Count == 0)
                {
                    RemoveHandlers();
                }
            }
        }

        #endregion Event Handlers
    }
}