using System;
using System.Linq;
using NaughtyAttributes;
using UnityEngine;

namespace StandaloneHumster
{
    [CreateAssetMenu(fileName = "CalculationsLibrary", menuName = "Data/Game/Calculations/CalculationsLibrary")]
    public class CalculationsLibrary : ScriptableObject
    {
        [Expandable][AllowNesting] public CardProgressionData[] cardProgressions;
        [Expandable][AllowNesting] public BonusProgressionData[] bonusProgressions;
        [Expandable][AllowNesting] public EnergyProgressionData energyProgressionData;
        [Expandable][AllowNesting] public ResearchPointsData researchPointsData;
        [Expandable][AllowNesting] public TradeProgressionData tradeProgressionData;
        [Expandable][AllowNesting] public ChestProgressionData chestProgressionData;
        [Expandable][AllowNesting] public MetafarmProgressionData metafarmProgressionData;

        public CardLevelData[] cardMaxLevels;

        public CardProgressionData GetCardProgression(CardRarity rarity)
        {
            var cardProgression = cardProgressions.FirstOrDefault(p => p.rarity == rarity);
            if (cardProgression == null)
            {
                throw new NullReferenceException($"Card Progression for rarity {rarity} not found in CalculationsLibrary");
            }

            return cardProgression;
        }

        public BonusProgressionData GetBonusProgressions(CardBonusType cardBonusType)
        {
            var bonusProgression = bonusProgressions.FirstOrDefault(b => b.bonusType == cardBonusType);

            if (bonusProgression == null)
            {
                throw new NullReferenceException($"Bonus Progression for type {cardBonusType} not found in CalculationsLibrary");
            }

            return bonusProgression;
        }

        public CardLevelData GetCardLevelData(CardRarity rarity)
        {
            var cardLevelData = cardMaxLevels.FirstOrDefault(c=>c.CardRarity == rarity);

            if (cardLevelData == null)
            {
                throw new NullReferenceException($"CardLevelData for rarity {rarity} not found in CalculationsLibrary");
            }

            return cardLevelData;
        }

    }
}