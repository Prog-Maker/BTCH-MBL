using System;
using System.Linq;
using TopCore;
using UnityEngine;
using UnityEngine.Serialization;

namespace StandaloneHumster
{
    [CreateAssetMenu(fileName = "PlayerData", menuName = "Data/Game/PlayerData")]
    public class PlayerData : SaveableScriptable
    {
        public event Action<CurrencyNameEnum, int> EventTradeComplete;
        #region Inner Classes



        [Serializable]
        public class Ligue
        {
            public LigueName ligueName;
            public Vector2Int rankRange;
            public Sprite icon;
            public Sprite iconSmall;
            public Color glowColor;
        }


        [Serializable]
        public class TradeIndex
        {
            public CurrencyNameEnum currency;
            public int index;

            public TradeIndex(CurrencyNameEnum currency, int index)
            {
                this.currency = currency;
                this.index = index;
            }
        }

        [Serializable]
        public class TradeIndexes
        {
            public TradeIndex[] tradeIndexes = Array.Empty<TradeIndex>();

            public void AddTradeIndex(CurrencyNameEnum currency, int index)
            {
                tradeIndexes = tradeIndexes.Add(new TradeIndex(currency, index));
            }

            public void SetIndex(CurrencyNameEnum currency, int nextIndex)
            {
                Debug.Log($"SetIndex: currency = {currency} nextIndex = {nextIndex}");
                foreach (var tradeIndx in tradeIndexes)
                {
                    if (tradeIndx.currency == currency)
                    {
                        tradeIndx.index = nextIndex;
                    }
                }
            }

            public TradeIndex GetTradeIndex(CurrencyNameEnum currency)
            {
                return tradeIndexes.FirstOrDefault(t => t.currency == currency);
            }
        }

        #endregion Inner Classes

        public int maxRank = 10;
        [FormerlySerializedAs("rankIcons")] public Ligue[] ligues;

        public int rank => _rank;
        [SaveableField("rank")] [NonSerialized] private int _rank = 1;

        public int energyInSecondBonus
        {
            get =>  _energyInSecondBonus;
            set
            {
                _energyInSecondBonus = value;
                Save();
            }
        }
        [SaveableField("energy_in_second_bonus")] [NonSerialized] private int _energyInSecondBonus = 0;     
        
        public TradeIndexes tradeIndexes
        {
            get =>  _tradeIndexes;
            set
            {
                _tradeIndexes = value;
                 Save();
            }
        }
        [NonSerialized] public bool resetInProgress;

        [SaveableField("trade_indexes")] [NonSerialized] private TradeIndexes _tradeIndexes = new();

        public bool LevelUp()
        {
            bool isSuccess = true;
            _rank++;
            if (_rank > maxRank)
            {
                _rank = maxRank;
                isSuccess = false;
            }

            Save();
            return isSuccess;
        }

        public void SetRank(int newRank)
        {
            _rank = newRank;
            Save();
        }

        public Sprite GetRankIcon(int aRank = -1)
        {
            if (aRank == -1)
            {
                aRank = rank;
            }
            var ligue = ligues.FirstOrDefault(r => r.rankRange.x <= aRank && r.rankRange.y >= aRank);
            return ligue == null
                       ? throw new NullReferenceException($"Can't find icon for rank {aRank} in PlayerData.")
                       : ligue.icon;
        }

        public Sprite GetRankIconSmall()
        {
            var ligue = ligues.FirstOrDefault(r => r.rankRange.x <= _rank && r.rankRange.y >= _rank);
            return ligue == null
                       ? throw new NullReferenceException($"Can't find icon for rank {_rank} in PlayerData.")
                       : ligue.iconSmall;
        }

        public Color GetRankGlowColor(int aRank = -1)
        {
            if (aRank == -1)
            {
                aRank = rank;
            }
            var rankIcon = ligues.FirstOrDefault(r => r.rankRange.x <= aRank && r.rankRange.y >= aRank);
            return rankIcon?.glowColor ?? throw new NullReferenceException($"Can't find icon for rank {aRank} in PlayerData.");
        }

        public void Trade(CurrencyNameEnum currency, int nextIndex)
        {
            EventTradeComplete?.Invoke(currency, nextIndex - tradeIndexes.GetTradeIndex(currency).index);
            tradeIndexes.SetIndex(currency, nextIndex);
            Save();
        }

        public int GetTradeIndex(CurrencyNameEnum currency)
        {
            var tradeIndex = tradeIndexes.GetTradeIndex(currency);
            if (tradeIndex == null)
            {
                tradeIndexes.AddTradeIndex(currency, 1);
                return 1;
            }

            return tradeIndex.index;
        }

        public void ResetSave()
        {
            _tradeIndexes = new();
            energyInSecondBonus = 0;
            Save();
        }

        public bool IsMaxRank(int aRank = -1)
        {
            if (aRank == -1)
            {
                aRank = rank;
            }
            return aRank >= ligues.Max(r => r.rankRange.y);
        }

        public LigueName GetCurrentLigue()
        {
            var ligue = ligues.FirstOrDefault(r => r.rankRange.x <= _rank && r.rankRange.y >= _rank);
            return ligue?.ligueName ?? throw new NullReferenceException($"Can't find icon for rank {_rank} in PlayerData.");
        }

        public string GetLigueTitle(LigueName ligueName)
        {
            return LocWrapper.GetTranslation($"Ligues/{ligueName}");
        }

        public Sprite GetLigueIcon(LigueName ligueName)
        {
            var ligue = GetLigue(ligueName);
            return ligue.icon;

        }

        public Color GetLigueGlowColor(LigueName ligueName)
        {
            var ligue = GetLigue(ligueName);
            return ligue.glowColor;

        }

        private Ligue GetLigue(LigueName ligueName)
        {
            var ligue = ligues.FirstOrDefault(r => r.ligueName == ligueName);
            if (ligue == null)
            {
                throw new NullReferenceException($"Can't find ligue {ligueName} in PlayerData.");
            }

            return ligue;
        }

        public int GetLigueMinRank(LigueName ligueName)
        {
            return GetLigue(ligueName).rankRange.x;
        }
    }

    public enum LigueName
    {
        None = 0,
        Bronze = 1,
        Silver = 2,
        Gold = 3,
        Platinum = 4,
        Diamond = 5,
        Epic = 6,
        Legendary = 7,
        Master = 8,
        Grandmaster = 9,
        Lord = 10,
        Special = 11
    }
}