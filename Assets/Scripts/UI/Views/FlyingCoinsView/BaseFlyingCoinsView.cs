using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace TopCore.UI
{
    public class BaseFlyingCoinsView<T> : MonoBehaviour
    {
        #region Inner Classes

        [Serializable]
        public struct CoinItem
        {
            public T coinName;
            public FlyingCoin prefab;
            public int quantity;
        }

        #endregion Inner Classes

        public event Action<T, bool> EventCoinMoveCompleted;

        public CoinItem[] coins = Array.Empty<CoinItem>();
        public Transform coinsContainer;

        private Dictionary<T, List<FlyingCoin>> _coinsPool;
        private int _spawnCount;

        #region Unity Calls

        private void Awake()
        {
            InitializePools();
        }

        private void OnDestroy()
        {
            foreach (var coinsPool in _coinsPool)
            {
                foreach (var coin in coinsPool.Value)
                {
                    Destroy(coin.gameObject);
                }
            }

            _coinsPool.Clear();
        }

        #endregion Unity Calls

        #region Public Methods

        public void SpawnCoins(int aAmount, Vector2 spawnPos, Vector2 targetPos, T coinName = default)
        {
            //Debug.Log($"SpawnCoins: aAmount = {aAmount}");
            var spawnCount = aAmount;
            for (int i = 0; i < aAmount; i++)
            {
                var coin = GetCoin(coinName);
                coin.Spawn(spawnPos, targetPos, CoinMoveCompleteHandler);
            }

            return;

            void CoinMoveCompleteHandler()
            {
                spawnCount--;
                bool isLast = spawnCount == 0;
                //if (isLast)
                //{
                //    Debug.Log($"SpawnCoins: CoinMoveCompleteHandler spawnPos = {spawnPos} targetPos = {targetPos} coinName = {coinName} _spawnCount = {spawnCount}");
                //}

                EventCoinMoveCompleted?.Invoke(coinName, isLast);
            }
        }

        #endregion Public Methods

        #region Private Methods

        private void InitializePools()
        {
            _coinsPool = new Dictionary<T, List<FlyingCoin>>();
            for (int i = 0, n = coins.Length; i < n; i++)
            {
                _coinsPool.Add(coins[i].coinName, new List<FlyingCoin>());
                for (int j = 0, nj = coins[i].quantity; j < nj; j++)
                {
                    var flyingCoin = Instantiate(coins[i].prefab, coinsContainer.transform, false);
                    flyingCoin.gameObject.SetActive(false);
                    _coinsPool[coins[i].coinName].Add(flyingCoin);
                }
            }
        }

        private FlyingCoin GetCoin(T coinName)
        {
            for (int i = 0, n = _coinsPool[coinName].Count; i < n; i++)
            {
                if (_coinsPool[coinName][i].isFree)
                {
                    return _coinsPool[coinName][i];
                }
            }

            var flyingCoin = Instantiate(coins.FirstOrDefault(c => c.coinName.ToString() == coinName.ToString()).prefab, coinsContainer.transform, false);
            flyingCoin.gameObject.SetActive(false);
            _coinsPool[coinName].Add(flyingCoin);
            return flyingCoin;
        }

        #endregion Private Methods

        #region Event Handlers

        //private void CoinMoveCompleteHandler()
        //{
        //    _spawnCount--;
        //    bool isLast = _spawnCount == 0;
        //    EventCoinMoveCompleted?.Invoke(isLast);
        //}

        #endregion Event Handlers
    }
}