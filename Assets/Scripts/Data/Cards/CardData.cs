using System;
using System.Linq;
using NaughtyAttributes;
using TopCore;
using UnityEngine;
using UnityEngine.Serialization;
#if UNITY_EDITOR
using UnityEditor;
using System.IO;

#endif

namespace StandaloneHumster
{
    [CreateAssetMenu(menuName = "Data/Game/Cards/CardData")]
    public class CardData : SaveableScriptable
    {
        public event Action EventCollected;
        public event Action EventUpgrade;

        public string id = "";
        public string title => LocWrapper.GetTranslation($"Cards/{id}Title");
        public string description => LocWrapper.GetTranslation($"Cards/{id}Description");
        public Sprite icon;
        [HideIf(nameof(cardType), CardType.Chest)] public IndustryData industry;
        [FormerlySerializedAs("card")] public CardType cardType = CardType.Resource;
        [ShowIf(nameof(cardType), CardType.Resource)] public CurrencyNameEnum resource;
        [FormerlySerializedAs("chest")] [ShowIf(nameof(cardType), CardType.Chest)] public ChestType chestType;

        public CardRarity cardRarity;
        public GeneratorType generator;
        [FormerlySerializedAs("rankRestriction")] public int rankToUnlock;

        [Expandable] public BonusUpgradeData upgradeData;

        public CalculationsLibrary calculationsLibrary;

        public bool isCollected => _cardCount > 0;

        public bool isMaxLevel => upgradeData.level >= GetMaxLevel();

        public int cardsCount => _cardCount;

        public EBigInteger nextCostNodes => GetCardRariryData() != null ? GetCardRariryData().costNodes : 0;

        public int cardsCopiesForNextLevel => GetCardRariryData() != null ? GetCardRariryData().copiesNeeded : 0;

        public int cardCopies => _cardCount - 1 - GetUsedCardsCount();

        public int cardLevel => upgradeData.level;

        public bool isEnoughtNodes => GameWallet.GetCurrencyBalance<EBigInteger>(CurrencyNameEnum.Node) >= nextCostNodes;

        public float copiesProgress => cardCopies / (float)cardsCopiesForNextLevel;

        public int grayScaleID => Shader.PropertyToID("_EffectAmount");

        public float greyScaleValue => isCollected ? 0f : 1f;

        [SaveableField("card_count")] [NonSerialized] private int _cardCount;
        private SpriteLibrary _spriteLibrary => Settings.Get<SpriteLibrary>();

        #region Public methods

        public void Upgrade()
        {
            upgradeData.Upgrade();
            EventUpgrade?.Invoke();
            var cardLibrary = Settings.Get<CardLibrary>();
            if (cardLibrary)
            {
                cardLibrary.CallEventCardUpgraded(id);
            }
        }

        public void UpgradeMax()
        {
            upgradeData.UpgradeMax();
        }

        public void GetCopiesByRank()
        {
            int rank = Settings.Get<PlayerData>().rank;
        }

        public void AddCard(int count)
        {
            _cardCount += count;
            EventCollected?.Invoke();
            var cardLibrary = Settings.Get<CardLibrary>();
            if (cardLibrary)
            {
                cardLibrary.CallEventCardCollected(id, count);
            }

            Save();
        }

        public bool CanUpgrade()
        {
            return cardCopies >= cardsCopiesForNextLevel;
        }

        public bool CanUpgradeAndHasCurerncy()
        {
            return cardCopies >= cardsCopiesForNextLevel && GameWallet.HasCurrency(CurrencyNameEnum.Node, nextCostNodes);
        }

        public Sprite GetIndustrySprite()
        {
            switch (cardType)
            {
                case CardType.Resource:
                    return _spriteLibrary.GetResourceSpriteData(industry.industryCurrency).sprite;

                case CardType.AllIndustry:
                    return _spriteLibrary.GetResourceSpriteData(industry.industryCurrency).sprite;

                case CardType.Chest:
                    return _spriteLibrary.GetChestSpriteData(chestType).sprite;
            }

            return _spriteLibrary.GetResourceSpriteData(resource).sprite;
        }

        public Sprite GetResourceSprite()
        {
            switch (cardType)
            {
                case CardType.Resource:
                    return GameWallet.GetCurrencyIcon(resource);

                case CardType.AllIndustry:
                    return GetIndustrySprite();

                case CardType.Chest:
                    return GetBonusSprite();
            }

            return _spriteLibrary.GetResourceSpriteData(resource).sprite;
        }

        public Sprite GetResourceTitleSprite()
        {
            switch (cardType)
            {
                case CardType.Resource:
                    return GameWallet.GetCurrencyIcon(resource);

                case CardType.AllIndustry:
                    return GetIndustrySprite();

                case CardType.Chest:
                    return _spriteLibrary.GetChestSpriteData(chestType).sprite;
            }

            return _spriteLibrary.GetResourceSpriteData(resource).sprite;
        }

        public Sprite GetGlowSprite()
        {
            return _spriteLibrary.GetCardSpriteBgData(cardRarity).glow;
        }

        public Color GetRarityColor()
        {
            return _spriteLibrary.GetCardSpriteBgData(cardRarity).color;
        }

        public Sprite GetBonusSprite()
        {
            var bonus = upgradeData.upgradeParams.FirstOrDefault(u => u.name != CardBonusType.Auto);

            return _spriteLibrary.GetBonusSpriteData(bonus.name).sprite;
        }
        public string GetIndustryText()
        {
            switch (cardType)
            {
                case CardType.Resource:
                    return  GameWallet.GetCurrencyTitle(industry.industryCurrency);

                case CardType.AllIndustry:
                    return  GameWallet.GetCurrencyTitle(industry.industryCurrency);

                case CardType.Chest:
                    return LocWrapper.GetTranslation($"Chests/{chestType}");
            }

            return string.Empty;
        }
        #endregion Public methods

        #region Editor validate methods

        [Button]
        public void LevelUp()
        {
            Upgrade();
        }

        [Button]
        public void GetStats()
        {
            Debug.Log($"Level = {upgradeData.level} cards cardCopies = {cardCopies} cardsCountForNextLevel = {cardsCopiesForNextLevel}");

            for (int i = 0; i < upgradeData.upgradeParams.Length; i++)
            {
                var upgradeParam = upgradeData.upgradeParams[i];

                switch (upgradeParam.valueType)
                {
                    case UpgradeValueType.Int:
                        Debug.Log($"{upgradeParam.name} = {upgradeData.GetValue<int>(upgradeParam.name)}");

                        break;

                    case UpgradeValueType.Float:
                        Debug.Log($"{upgradeParam.name} = {upgradeData.GetValue<float>(upgradeParam.name)}");
                        break;

                    case UpgradeValueType.Bool:
                        Debug.Log($"{upgradeParam.name} = {upgradeData.GetValue<bool>(upgradeParam.name)}");
                        break;
                }

                ;

                Debug.Log("Cost " + nextCostNodes);
            }
        }

        [Button]
        public void UpgradeAndGetStats()
        {
            LevelUp();
            GetStats();
        }

        [Button]
        public void AddCard()
        {
            AddCard(1);
        }

        // В методе, где вы создаете копию
#if UNITY_EDITOR

        [Button]
        public void CreateAsset()
        {
            string pathFull = AssetDatabase.GetAssetPath(upgradeData);
            string path = Path.GetDirectoryName(pathFull) + "/" + name + "_upgarde.asset";
            var clone = Instantiate(upgradeData);
            AssetDatabase.CreateAsset(clone, path);
            AssetDatabase.SaveAssets();
            upgradeData = clone;
        }

        [Button]
        public void RenameUpgardeDataAsset()
        {
            string pathFull = AssetDatabase.GetAssetPath(upgradeData);
            string fileName = Path.GetFileName(pathFull);
            fileName = fileName.Replace("upgarde", "upgrade");
            AssetDatabase.RenameAsset(pathFull, fileName);
            AssetDatabase.SaveAssets();
        }

#endif

        #endregion Editor validate methods

        #region Private methods

        private int GetMaxLevel()
        {
#if !UNITY_EDITOR
            calculationsLibrary = Settings.Get<CalculationsLibrary>();
#endif
            var cardLevelData = calculationsLibrary.GetCardLevelData(cardRarity);
            return cardLevelData.MaxCardLevel;
        }

        private CostRarityData GetCardRariryData()
        {
#if !UNITY_EDITOR
            calculationsLibrary = Settings.Get<CalculationsLibrary>();
#endif
            var progression = calculationsLibrary.GetCardProgression(cardRarity);

            var cardRariryData = progression.progressionData.FirstOrDefault(p => p.cardLevel == upgradeData.level);

            if(cardRariryData == null)
            {
                return null;
            }

            return cardRariryData ?? throw new NullReferenceException($"CardRarityData for card {id} whith rarity {cardRarity} not found");
        }

        private int GetUsedCardsCount()
        {
            var progression = calculationsLibrary.GetCardProgression(cardRarity);

            return progression.progressionData.Where(p => p.cardLevel < upgradeData.level).Sum(c => c.copiesNeeded);
        }

        #endregion Private methods


    }
}