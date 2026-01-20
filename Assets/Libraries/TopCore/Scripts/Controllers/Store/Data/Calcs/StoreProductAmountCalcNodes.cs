using System;
using System.Linq;
using UnityEngine;

namespace StandaloneHumster
{
    [CreateAssetMenu(fileName = "StoreProductAmountCalcNodes", menuName = "Data/Game/Store/Calcs/StoreProductAmountCalcNodes")]
    public class StoreProductAmountCalcNodes : StoreProductAmountCalc
    {
        public ChestType chestType;
        public override EBigInteger GetCount()
        {
            var chestsProgressionData = Settings.Get<CalculationsLibrary>().chestProgressionData;
            int  rank = Settings.Get<PlayerData>().rank;

            var chestContent = chestsProgressionData.chestProgression.GetContent(rank);
            if (chestContent == null)
            {
                throw new NullReferenceException($"chestProgressionData not found for chestType {chestType} and rank {rank}");
            }

            
            var chestBaseValues = chestsProgressionData.chestBaseValues.FirstOrDefault(c => c.chestType == chestType);
            if (chestBaseValues == null)
            {
                throw new NullReferenceException($"chestBaseValues not found for chestType {chestType}");
            }

            return GetNodesCount(chestContent, chestBaseValues);
        }

        private int GetNodesCount(ChestProgressionData.ChestContent chestContent, ChestProgressionData.ChestBaseValues chestBaseValues)
        {
            int count = IsNormalChest() ? Mathf.CeilToInt(chestBaseValues.nodesCountRange.y * chestContent.nodesNormalMod)
                            : Mathf.CeilToInt(chestBaseValues.nodesCountRange.y * chestContent.nodesPremMod);

            float researchBonus = Settings.Get<CardLibrary>().GetChestBonus(CardBonusType.Research, chestType);
            return count + Mathf.CeilToInt(count * researchBonus / 100f);
        }

        private bool IsNormalChest()
        {
            return chestType == ChestType.Iron || chestType == ChestType.Bronze;
        }
    }
}