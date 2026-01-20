using System;
using System.Linq;
using Cysharp.Threading.Tasks;
using NaughtyAttributes;
using StandaloneHumster;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace TopCore
{
    /// <summary>
    ///     Sprite Library v.1.0.0 | 23.01.2024
    ///     Библиотека спрайтов на аддресейблах и на простых ссылках
    /// </summary>
    [CreateAssetMenu(menuName = "Data/TopCore/SpriteLibrary", fileName = "SpriteLibrary")]
    public class SpriteLibrary : ScriptableObject
    {
        public SpriteLibraryItem[] items;

        public CardBgSpriteData[] cards;

        public ChestSpriteData[] chests;

        public ResourceSpriteData[] resources;

        public BonusSpriteData[] bonuses;

        public async UniTask<Sprite> GetSpriteAsync(string spriteName)
        {
            var item = GetItem(spriteName);
            switch (item.referenceType)
            {
                case SpriteLibraryItem.ReferenceType.Reference:
                    var sprite = await item.spriteReference.LoadAssetAsyncIfValid<Sprite>();
                    return sprite;

                case SpriteLibraryItem.ReferenceType.Sprite:
                    return item.sprite;

                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        public Sprite GetSprite(string spriteName)
        {
            var item = GetItem(spriteName);
            if (item.referenceType != SpriteLibraryItem.ReferenceType.Sprite || item.sprite == null)
            {
                throw new NullReferenceException($"Sprite with name {spriteName} not contains linked Sprite.");
            }

            return item.sprite;
        }

        public CardBgSpriteData GetCardSpriteBgData(CardRarity cardRarity)
        {
            var cardBgSpriteData = cards.FirstOrDefault(c => c.Rarity == cardRarity);

            if (cardBgSpriteData == null)
            {
                throw new NullReferenceException($"CardBgSpriteData for rarity {cardRarity} not found in Sprite Library");
            }

            return cardBgSpriteData;
        }

        public ChestSpriteData GetChestSpriteData(ChestType chestType)
        {
            var chestSpriteData  = chests.FirstOrDefault(c => c.chestType == chestType);

            if (chestSpriteData == null)
            {
                throw new NullReferenceException($"ChestSpriteData for chest {chestType} not found in Sprite Library");
            }

            return chestSpriteData;
        }

        public ResourceSpriteData GetResourceSpriteData(CurrencyNameEnum resourceType)
        {
            var resourceSpriteData  = resources.FirstOrDefault(c => c.resorce == resourceType);

            if (resourceSpriteData == null)
            {
                throw new NullReferenceException($"ResourceSpriteData for type {resourceType} not found in Sprite Library");
            }

            return resourceSpriteData;
        }

        public BonusSpriteData GetBonusSpriteData(CardBonusType bonusType)
        {
            var bonusSpriteData  = bonuses.FirstOrDefault(c => c.bonusType == bonusType);

            if (bonusSpriteData == null)
            {
                throw new NullReferenceException($"BonusSpriteData for type {bonusType} not found in Sprite Library");
            }

            return bonusSpriteData;
        }

        private SpriteLibraryItem GetItem(string spriteName)
        {
            var item = items.FirstOrDefault(s => s.name == spriteName);
            if (item == null)
            {
                throw new NullReferenceException($"Sprite with name {spriteName} not found in library.");
            }

            return item;
        }
    }

    [Serializable]
    public class CardBgSpriteData
    {
        public CardRarity Rarity;
        public Sprite bg;
        public Sprite bgDecor;
        public Sprite glow;
        public Color color;
    }

    [Serializable]
    public class ChestSpriteData
    {
        public ChestType chestType;
        public Sprite sprite;
    }

    [Serializable]
    public class ResourceSpriteData
    {
        public CurrencyNameEnum resorce;
        public Sprite sprite;
    }

    [Serializable]
    public class BonusSpriteData
    {
        public CardBonusType bonusType;
        public Sprite sprite;
    }



    [Serializable]
    public class SpriteLibraryItem
    {
        #region Inner Class

        public enum ReferenceType
        {
            Reference,
            Sprite,
        }

        #endregion Inner Class

        public string name;
        [Tooltip("Use Addressables Reference")] public ReferenceType referenceType;
        public AssetReferenceT<Sprite> spriteReference;
        [AllowNesting] [ShowIf("referenceType", ReferenceType.Sprite)] public Sprite sprite;
    }
}