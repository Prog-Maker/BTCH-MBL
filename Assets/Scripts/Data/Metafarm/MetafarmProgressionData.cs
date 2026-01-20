using System;
using System.Linq;
using UnityEngine;

namespace StandaloneHumster
{
    [CreateAssetMenu(fileName = "MetafarmProgression", menuName = "Data/Game/Metafarm/MetafarmProgression")]
    public class MetafarmProgressionData : ScriptableObject
    {
        #region Inner Classes

        [Serializable]
        public class MiningRankData
        {
            public int rank;
            public int hksCoinsCount;
            public ChestPrice[] chestPrices;
        }

        [Serializable]
        public class ChestPrice
        {
            public ChestType chestType;
            public EBigInteger price;
        }

        #endregion Inner Classes

        public MiningRankData[] miningRanks;

        public int GetCoinsCount()
        {
            var progression = miningRanks.FirstOrDefault(m => m.rank == Settings.Get<PlayerData>().rank);

            return progression?.hksCoinsCount ?? 1;
        }

        public EBigInteger GetChestPrice(ChestType chestType)
        {
            int rank = Settings.Get<PlayerData>().rank;
            var progression = miningRanks.FirstOrDefault(m => m.rank == rank);
            if (progression == null)
            {
                throw new NullReferenceException($"Progression for rank {rank} not found in MetafarmProgressionData");
            }
            var chestPrice = progression.chestPrices.FirstOrDefault(c => c.chestType == chestType);
            if (chestPrice == null)
            {
                throw new NullReferenceException($"ChestPrice for chestType {chestType} not found in MetafarmProgressionData in rank {rank}");
            }

            return chestPrice.price;
        }
    }
}