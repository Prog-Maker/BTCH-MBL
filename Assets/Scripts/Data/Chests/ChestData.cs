using System;
using System.Collections.Generic;
using System.Linq;
using TopCore;
using UnityEngine;
using static StandaloneHumster.ChestProgressionData;
using Random = UnityEngine.Random;

namespace StandaloneHumster
{
    [CreateAssetMenu(fileName = "ChestData", menuName = "Data/Game/Chests/ChestData")]
    public class ChestData : ScriptableObject
    {
        #region Inner Classes

        public enum ChestContentType
        {
            None = 0,
            Card = 1,
            Resource = 2
        }

        [Serializable]
        public class ChestReward
        {
            public ChestContentType contentType;
            public CardData card;
            public CurrencyNameEnum currency;
            public EBigInteger count;

            public ChestReward(CardData card, EBigInteger count)
            {
                contentType = ChestContentType.Card;
                this.card = card;
                this.count = count;
            }

            public ChestReward(CurrencyNameEnum currency, EBigInteger count)
            {
                contentType = ChestContentType.Resource;
                this.currency = currency;
                this.count = count;
            }
        }

        #endregion Inner Classes

        public ChestType chestType;
        public string title => LocWrapper.GetTranslation($"Chests/{chestType}");

        public int GetCardsCount(CardRarity cardRarity)
        {
            var cardLibrary = Settings.Get<CardLibrary>();
            var chestsProgressionData = Settings.Get<CalculationsLibrary>().chestProgressionData;
            int  rank = Settings.Get<PlayerData>().rank;

            var chestBaseValues = chestsProgressionData.chestBaseValues.FirstOrDefault(c => c.chestType == chestType);
            if (chestBaseValues == null)
            {
                throw new NullReferenceException($"chestBaseValues not found for chestType {chestType}");
            }

            var chestContent = chestsProgressionData.chestProgression.GetContent(rank);
            if (chestContent == null)
            {
                throw new NullReferenceException($"chestProgressionData not found for chestType {chestType} and rank {rank}");
            }

            if (cardRarity == CardRarity.Common)
            {
                return GetCardsCount(chestContent, chestBaseValues);
            }
            float chance = GetDropChance(cardRarity, chestContent, chestBaseValues);
            return Mathf.FloorToInt(chance);
        }

        public ChestReward[] GetChestRewards(int rank = -1)
        {
            var cardLibrary = Settings.Get<CardLibrary>();
            var chestsProgressionData = Settings.Get<CalculationsLibrary>().chestProgressionData;
            if (rank == -1)
            {
                rank = Settings.Get<PlayerData>().rank;
            }

            var chestBaseValues = chestsProgressionData.chestBaseValues.FirstOrDefault(c => c.chestType == chestType);
            if (chestBaseValues == null)
            {
                throw new NullReferenceException($"chestBaseValues not found for chestType {chestType}");
            }

            var chestContent = chestsProgressionData.chestProgression.GetContent(rank);
            if (chestContent == null)
            {
                throw new NullReferenceException($"chestProgressionData not found for chestType {chestType} and rank {rank}");
            }

            var rewards = new List<ChestReward>();

            int cardsLeft = GetCardsCount(chestContent, chestBaseValues);
            var cards = new Dictionary<CardData, int>();

            //Epic Cards
            float epicChance = GetDropChance(CardRarity.Epic, chestContent, chestBaseValues);
            int epicCount = Mathf.FloorToInt(epicChance);
            epicChance -= epicCount;
            epicCount += Random.Range(0, 101) < epicChance * 100  ? 1 : 0;
            int maxCopies = chestsProgressionData.chestCopyCounts.GetCopiesCount(CardRarity.Epic, epicCount);
            for (int i = 0; i < epicCount; i++)
            {
                var card = GetRandomCard(CardRarity.Epic, maxCopies);
                if (card == null)
                {
                    break;
                }

                cardsLeft--;
                if (!cards.TryAdd(card, 1))
                {
                    cards[card]++;
                }
            }

            //Rare Cards
            float rareChance = GetDropChance(CardRarity.Rare, chestContent, chestBaseValues);
            int rareCount = Mathf.FloorToInt(rareChance);
            rareChance -= rareCount;
            rareCount +=  Random.Range(0, 101) < rareChance * 100 ? 1 : 0;
            maxCopies = chestsProgressionData.chestCopyCounts.GetCopiesCount(CardRarity.Rare, rareCount);
            for (int i = 0; i < rareCount; i++)
            {
                var card = GetRandomCard(CardRarity.Rare, maxCopies);
                if (card == null)
                {
                    break;
                }

                cardsLeft--;
                if (!cards.TryAdd(card, 1))
                {
                    cards[card]++;
                }
            }

            maxCopies = chestsProgressionData.chestCopyCounts.GetCopiesCount(CardRarity.Common, cardsLeft);
            //Common
            for (int i = 0; i < cardsLeft; i++)
            {
                var card = GetRandomCard(CardRarity.Common, maxCopies);
                if (card == null)
                {
                    break;
                }

                if (!cards.TryAdd(card, 1))
                {
                    cards[card]++;
                }
            }

            rewards.AddRange(cards.Select(card => new ChestReward(card.Key, card.Value)));

            //Nodes
            rewards.Add(new ChestReward(CurrencyNameEnum.Node, GetNodesCount(chestContent, chestBaseValues)));

            return rewards.ToArray();

            CardData GetRandomCard(CardRarity cardRarity, int maxCardCopies)
            {
                if (maxCardCopies == 0)
                {
                    throw new Exception($"maxCopies is 0.");
                }
                var card = cards.Count(c => c.Key.cardRarity == cardRarity) >= maxCardCopies ? 
                           cards.Where(c => c.Key.cardRarity == cardRarity && !c.Key.isMaxLevel).Select(c => c.Key).ToArray().GetRandom() : 
                           cardLibrary.GetRandomCard(cardRarity, rank);

                return card;
            }
        }

        public Vector2Int GetNodesRange()
        {
            var chestsProgressionData = Settings.Get<CalculationsLibrary>().chestProgressionData;
            int  rank = Settings.Get<PlayerData>().rank;


            var chestBaseValues = chestsProgressionData.chestBaseValues.FirstOrDefault(c => c.chestType == chestType);
            if (chestBaseValues == null)
            {
                throw new NullReferenceException($"chestBaseValues not found for chestType {chestType}");
            }

            var chestContent = chestsProgressionData.chestProgression.GetContent(rank);
            if (chestContent == null)
            {
                throw new NullReferenceException($"chestProgressionData not found for chestType {chestType} and rank {rank}");
            }

            var baseCount = chestBaseValues.nodesCountRange;

            if (IsNormalChest())
            {
                baseCount.x = Mathf.CeilToInt(baseCount.x * chestContent.nodesNormalMod);
                baseCount.y = Mathf.CeilToInt(baseCount.y * chestContent.nodesNormalMod);
            }
            else
            {
                baseCount.x = Mathf.CeilToInt(baseCount.x * chestContent.nodesPremMod);
                baseCount.y = Mathf.CeilToInt(baseCount.y * chestContent.nodesPremMod);
            }

            float researchBonus = Settings.Get<CardLibrary>().GetChestBonus(CardBonusType.Research, chestType);
            baseCount.x += Mathf.CeilToInt(baseCount.x * researchBonus / 100f);
            baseCount.y += Mathf.CeilToInt(baseCount.y * researchBonus / 100f);
            return baseCount;
        }

        private int GetCardsCount(ChestProgressionData.ChestContent chestContent, ChestProgressionData.ChestBaseValues chestBaseValues)
        {
            int count = IsNormalChest()
                            ? Mathf.CeilToInt(chestBaseValues.cardsCount * chestContent.cardsNormalMod)
                            : Mathf.CeilToInt(chestBaseValues.cardsCount * chestContent.cardsPremMod);
          
            float cardsBonus = Settings.Get<CardLibrary>().GetChestBonus(CardBonusType.Cards, chestType);

            return count + Mathf.CeilToInt(count * cardsBonus / 100f);

            //int discount = Settings.Get<CardLibrary>().GetAllIndustryBonusI(industryId, CardBonusType.Discount);
        }

        private int GetNodesCount(ChestProgressionData.ChestContent chestContent, ChestProgressionData.ChestBaseValues chestBaseValues)
        {
            int count = IsNormalChest() ? Mathf.CeilToInt(chestBaseValues.nodesCountRange.GetRandom() * chestContent.nodesNormalMod)
                            : Mathf.CeilToInt(chestBaseValues.nodesCountRange.GetRandom() * chestContent.nodesPremMod);

            float researchBonus = Settings.Get<CardLibrary>().GetChestBonus(CardBonusType.Research, chestType);
            return count + Mathf.CeilToInt(count * researchBonus / 100f);
        }

        private float GetDropChance(CardRarity cardRarity, ChestProgressionData.ChestContent chestContent, ChestProgressionData.ChestBaseValues chestBaseValues)
        {
            var cardsDropChance = chestBaseValues.cardsDropChances.FirstOrDefault(c => c.cardRarity == cardRarity);
            if (cardsDropChance == null)
            {
                throw new NullReferenceException($"cardsDropChance for cardRarity {cardRarity} not found in ChestBaseValues");
            }

            if (IsNormalChest())
            {
                return cardsDropChance.chance * chestContent.cardsNormalMod;
            }

            return cardsDropChance.chance * chestContent.cardsPremMod;
        }

        private bool IsNormalChest()
        {
            return chestType == ChestType.Iron || chestType == ChestType.Bronze;
        }


    }
}