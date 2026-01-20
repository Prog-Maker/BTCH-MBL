using NaughtyAttributes;
using System.Linq;
using UnityEngine;

namespace StandaloneHumster
{
    [CreateAssetMenu(fileName = "BonusProgression", menuName = "Data/Game/Cards/BonusProgression")]
    public class BonusProgressionData : ScriptableObject
    {
        public int defaultBonus = 2;
        public CardBonusType bonusType;
        public BonusModifierType modifierType;
        [ShowIf(nameof(modifierType), BonusModifierType.Multiplication)] public MultiplicationData[] multiplicationProgressions;
        [ShowIf(nameof(modifierType), BonusModifierType.Percent)]public PercentsData[] percentsProgressions;

        public int GetMultiplicationValueForLevel(int level)
        {
            int lastLevel = multiplicationProgressions.Last().Level;

            if (level > lastLevel)
            {
                level = lastLevel;
            }

            var multiplicationData = multiplicationProgressions.FirstOrDefault(b => b.Level == level);

            return multiplicationData != null ? multiplicationData.Value : 0;
        }

        public float GetPercenValueForLevel(int level)
        {
            int lastLevel = percentsProgressions.Last().Level;

            if (level > lastLevel)
            {
                level = lastLevel;
            }

            var percenData = percentsProgressions.FirstOrDefault(b => b.Level == level);

            return percenData != null ? percenData.Value : 0f;
        }

        private void OnValidate()
        {
            for (int i = 0; i < multiplicationProgressions.Length; i++)
            {
                multiplicationProgressions[i].Level = i + 1;
            }

            for (int i = 0; i < percentsProgressions.Length; i++)
            {
                percentsProgressions[i].Level = i + 1;
            }
        }
    }

    [System.Serializable]
    public class MultiplicationData
    {
        [ReadOnly]
        [AllowNesting]
        public int Level;
        public int Value;
    }

    [System.Serializable]
    public class PercentsData
    {
        [ReadOnly]
        [AllowNesting]
        public int Level;
        public float Value;
    }
}
