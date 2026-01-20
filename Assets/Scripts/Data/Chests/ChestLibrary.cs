using System;
using System.Linq;
using UnityEngine;

namespace StandaloneHumster
{
    [CreateAssetMenu(fileName = "ChestLibrary", menuName = "Data/Game/Chests/ChestLibrary")]
    public class ChestLibrary : ScriptableObject
    {
        #region Inner Classes

        [Serializable]
        public class ChestSprite
        {
            public ChestType chestType;
            public Sprite chest;
            public Sprite glow;
        }

        #endregion Inner Classes

        public ChestSprite[] chestSprites;
        public ChestData[] chests;

        public Sprite GetChestSprite(ChestType chestType)
        {
            return GetChestSpriteData(chestType).chest;
        }

        public Sprite GetChestGlowSprite(ChestType chestType)
        {
            return GetChestSpriteData(chestType).glow;
        }


        public ChestData GetChest(ChestType chestType)
        {
            return chests.FirstOrDefault(c => c.chestType == chestType);
        }
        #region Inner Classes

        private ChestSprite GetChestSpriteData(ChestType chestType)
        {
            var chestSprite = chestSprites.FirstOrDefault(c => c.chestType == chestType);
            if (chestSprite == null)
            {
                throw new NullReferenceException($"Chest type {chestType} not found in chestSprites [ChestLibrary]");
            }

            return chestSprite;
        }

        #endregion Inner Classes
    }
}