using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace StandaloneHumster
{
    [CreateAssetMenu(menuName = "Data/Game/Cards/CardLibrary")]
    public class CardLibrary : ScriptableObject
    {
        public event Action<string, int> EventCardCollected;
        public event Action<string> EventCardUpgraded;
        public CardData[] cards;


        public void CallEventCardCollected(string cardId, int count)
        {
            EventCardCollected?.Invoke(cardId, count);
        }

        public void CallEventCardUpgraded(string cardId)
        {
            EventCardUpgraded?.Invoke(cardId);
        }

        public CardData[] GetCollectedCards(CardType cardType)
        {
            return cards.Where(c => c.isCollected && c.cardType == cardType).ToArray();
        }

        public int GetAllIndustryBonusI(string industryId, CardBonusType cardType)
        {
            int bonus = 0;

            var collectedCards = Settings.Get<CardLibrary>().GetCollectedCards(CardType.AllIndustry);
            foreach (var collectedCard in collectedCards)
            {
                if (collectedCard.industry.id != industryId)
                {
                    continue;
                }
                if (collectedCard.upgradeData.HasValue(cardType))
                {
                    bonus += collectedCard.upgradeData.GetValue<int>(cardType);
                }
            }

            return bonus;
        }

        public int GetResourceBonusI(CurrencyNameEnum resourceName, CardBonusType cardType)
        {
            int bonus = 0;

            var collectedCards = Settings.Get<CardLibrary>().GetCollectedCards(CardType.Resource);
            foreach (var collectedCard in collectedCards)
            {
                if (collectedCard.resource != resourceName)
                {
                    continue;
                }
                if (collectedCard.upgradeData.HasValue(cardType))
                {
                    bonus += collectedCard.upgradeData.GetValue<int>(cardType);
                }
            }

            return bonus;
        }

        public float GetAllIndustryBonusF(string industryId, CardBonusType cardType)
        {
            float bonus = 0;

            var collectedCards = Settings.Get<CardLibrary>().GetCollectedCards(CardType.AllIndustry);
            foreach (var collectedCard in collectedCards)
            {
                if (collectedCard.industry.id != industryId)
                {
                    continue;
                }
                if (collectedCard.upgradeData.HasValue(cardType))
                {
                    bonus += collectedCard.upgradeData.GetValue<float>(cardType);
                }
            }

            return bonus;
        }


        public float GetChestBonus(CardBonusType cardType, ChestType chestType)
        {
            float bonus = 0;

            var collectedCards = Settings.Get<CardLibrary>().GetCollectedCards(CardType.Chest);
            foreach (var collectedCard in collectedCards)
            {
                if (collectedCard.chestType != chestType)
                {
                    continue;
                }
                if (collectedCard.upgradeData.HasValue(cardType))
                {
                    bonus += collectedCard.upgradeData.GetValue<float>(cardType);
                }
            }

            return bonus;
        }

        public CardData GetRandomCard(CardRarity cardRarity, int rank)
        {
            var cardsByRank = cards.Where(c => c.rankToUnlock <= rank && c.cardRarity == cardRarity && !c.isMaxLevel).ToArray();
            return cardsByRank.GetRandom();
        }

        public bool HasCardsToUpgrade()
        {
            return cards.Any(c => c.isCollected && c.CanUpgradeAndHasCurerncy());
        }

        public CardData GetCard(string cardId)
        {
            var cardData = cards.FirstOrDefault(c => c.id == cardId);
            if (!cardData)
            {
                throw new NullReferenceException($"Cards with id {cardId} not found in CardLibrary");
            }
            return cardData;
        }


        public CardData[] GetAllIndustryCards(string industryId)
        {
            var allCards = cards.Where(c => c.industry && c.industry.id == industryId).ToArray();
            return allCards;
        }
    }
}
