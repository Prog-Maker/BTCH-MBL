using System;
using System.Linq;
using UnityEngine;

namespace StandaloneHumster
{
    [CreateAssetMenu(fileName = "CardCalculationsLibrary", menuName = "Data/Game/Cards/CardCalculationsLibrary")]
    public class CardCalculationsLibrary : ScriptableObject
    {
        public CardProgressionData[] cardProgressions;

        public CardProgressionData GetCardProgression(CardRarity rarity)
        {
            var cardProgression = cardProgressions.FirstOrDefault(c=> c.rarity == rarity);

            if (cardProgression == null)
            {
                throw new NullReferenceException($"Card progression for rarity {rarity} not found in CalculationsLibrary");
            }

            return cardProgression;
        }
    }
}
