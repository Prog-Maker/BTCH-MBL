using System;
using System.Linq;
using UnityEngine;
using UnityEngine.Serialization;

namespace StandaloneHumster
{
    [CreateAssetMenu(fileName = "ChestProgressionData", menuName = "Data/Game/Calculations/ChestProgressionData")]
    public class ChestProgressionData : ScriptableObject
    {
        #region Inner Classes

        [Serializable]
        public class ChestBaseValues
        {
            public ChestType chestType;
            public float cardsCount;
            public Vector2Int nodesCountRange;
            public ChestCardDropChance[] cardsDropChances;
        }

        [Serializable]
        public class ChestCardDropChance
        {
            public CardRarity cardRarity;
            public float chance;
        }

        [Serializable]
        public class ChestContent
        {
            public int rank;
            public float nodesNormalMod;
            public float nodesPremMod;
            public float cardsNormalMod;
            public float cardsPremMod;
        }

        [Serializable]
        public class ChestProgression
        {
            public ChestContent[] chestsContent;

            public ChestContent GetContent(int rank)
            {
                var chestContent = chestsContent.FirstOrDefault(c => c.rank == rank);
                if (chestContent == null)
                {
                    throw new NullReferenceException($"Chest content for rank {rank} not found in ChestProgressionData.");
                }
                return chestContent;
            }
        }

        
        [Serializable]
        public class ChestCopyCount
        {
            public CardRarity rarity;
            [FormerlySerializedAs("count")] public int cardsCount;
            public int maxCopies;
        }

                
        [Serializable]
        public class ChestCopyCounts
        {
            public ChestCopyCount[] chestCopyCounts;

            public int GetCopiesCount(CardRarity rarity, int cardsCount)
            {
                var chestCopyCount = chestCopyCounts.OrderByDescending(c => c.cardsCount).FirstOrDefault(c => c.rarity == rarity && c.cardsCount <= cardsCount);
                if (chestCopyCount == null)
                {
                    return 1;
                }

                return chestCopyCount.maxCopies;
            }
        }

        #endregion Inner Classes
        public ChestBaseValues[] chestBaseValues;
        public ChestProgression chestProgression;
        public ChestCopyCounts chestCopyCounts;
    }
}