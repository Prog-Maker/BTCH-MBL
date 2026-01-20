using NaughtyAttributes;
using UnityEngine;
using UnityEngine.Serialization;

namespace StandaloneHumster
{
    [CreateAssetMenu(menuName = "Data/Game/Cards/CardsProgressionData")]
    public class CardProgressionData : ScriptableObject
    {
        public CardRarity rarity;
        [FormerlySerializedAs("ProgressionData")] public CostRarityData[] progressionData;

        private void OnValidate()
        {
            for (int i = 0; i < progressionData.Length; i++)
            {
                int level = i + 1;
                
                var data = progressionData[i];
                data.name = $"Level {level}";
                data.cardLevel = level;
            }
        }
    }

    [System.Serializable]
    public class CostRarityData
    {
        [HideInInspector] public string name;
        [ReadOnly] [AllowNesting] public int cardLevel;
        [FormerlySerializedAs("costRP")] public int costNodes;
        public int copiesNeeded;
    }
}
