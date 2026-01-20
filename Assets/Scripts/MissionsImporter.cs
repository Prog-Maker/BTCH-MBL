#if UNITY_EDITOR
using NaughtyAttributes;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.IO;
using System.Numerics;
using UnityEditor;
using UnityEngine;
using static StandaloneHumster.MissionData;

namespace StandaloneHumster
{
    public class MissionsImporter : MonoBehaviour
    {
        #region Constants
        private const string JSONFILE = "missions_new";
        private const string Folder =  "Assets/Internal Assets/Data/Missions/MissionsTestImport3/";

        private const string Collect = "Collect";
        private const string Unlock = "Unlock";
        private const string Own = "Own";
        private const string Upgrade = "Upgrade";
        private const string Cards = "Cards";
        private const string ResearchPoints = "Research points";
        private const string IndustryUnlock = "Industry unlock";
        private const string Trade = "Trade";
        private const string Trades = "Trades";
        private const string Spend = "Spend";

        private const string Iron = "Iron Chest";
        private const string Bronze = "Bronze Chest";

        private const string Bitcoins = "Bitcoins";
        private const string Bitcoin = "Bitcoin";
        private const string Litecoin = "Litecoin ";
        private const string Dogecoin = "Dogecoin";
        private const string CPU = "CPU";
        private const string ASICMiner = "ASIC Miner";
        private const string MiningRig = "Mining Rig";
        private const string MiningFarm = "Mining Farm";
        private const string CloudMining = "Cloud mining";
        private const string MiningPool = "Mining Pool";
        private const string FuturesContracts = "Futures Contracts";
        private const string TradingStrategies = "Trading Strategies";
        private const string TradingBots = "Trading Bots";
        private const string CryptoExchange = "Crypto Exchange";
#endregion

        public IndustryData[] Industries;

        public string TestValue;

        private Mission[] _missions;

        [SerializeField]
        private List<ScriptableObject> _objects = new List<ScriptableObject>();

        [Button]
        public void ImportMissions()
        {
            ReadJson();

            int rank = 0;

            for (int i = 0; i < _missions.Length; i++)
            {
                var mission = _missions[i];
                if (mission.rank != "")
                {
                    rank = int.Parse(mission.rank);
                }
                else
                {
                    mission.rank = rank.ToString();
                }
            }

            for (int i = 0; i < _missions.Length; i++)
            {
                var mission = _missions[i];
                CreateMission(mission);
            }

            //CreateMission(_missions[0]);
        }

        [Button]
        private void DeleteAllCreated()
        {
            for (int i = 0; i < _objects.Count; i++)
            {
                DeleteAsset(_objects[i]);
            }

            _objects.Clear();
        }

        [Button]
        private void TestBigIntegerValue()
        {
            var big = ParseBigInteger(TestValue);
            Debug.Log(big);
        }

        private void CreateMission(Mission mission)
        {
            CreateAsset(mission);
        }

        private void CreateAsset(Mission mission)
        {
            var missionData = ScriptableObject.CreateInstance<MissionData>();
            var missionType = GetMissionType(mission);
            string name = $"imp_{mission.rank}_{mission.mission}_{GetName(mission, missionType)}.asset";
            string path = GetPath(mission);
            string fullPath = path + name;

            missionData.missionType = missionType;
            missionData.reward = new MissionData.MissionReward();
            missionData.reward.chestType = GetChestType(mission.chestType);
            missionData.id = $"{mission.rank}_{mission.mission}_{missionType.ToString()}";
            missionData.industryCurrency = GetIndustry(mission);

            AddValue(missionData, mission);

            AssetDatabase.CreateAsset(missionData, fullPath);
            AssetDatabase.SaveAssets();

            _objects.Add(missionData);
        }

        private void AddValue(MissionData missionData, Mission mission)
        {
            var missionType = GetMissionType(mission);

            switch (missionType)
            {
                case MissionType.Industry:
                    missionData.industry = new IndustryMission();
                    missionData.industry.industry = GetIndustryData(mission);
                    break;
                case MissionType.Trade:
                    missionData.trade = new TradeMission();
                    missionData.trade.dealCounts = int.Parse(mission.upd);
                    break;
                case MissionType.CollectResource:
                    missionData.collectResource = new ResourceMissionItem();
                    missionData.collectResource.resource = GetCurrencyNameEnum(mission);
                    missionData.collectResource.amount = ConvertToBigInteger(mission.upd);
                    break;
                case MissionType.Card:
                    missionData.card = new CardMission();
                    missionData.card.count = int.Parse(mission.upd);
                    break;
                case MissionType.CollectNodes:
                    missionData.collectResearchPoints = new CollectResearchPointsMission();
                    missionData.collectResearchPoints.amount = ConvertToBigInteger(mission.upd);
                    break;
                case MissionType.SpendNodes:
                    missionData.spendResearchPoints = new SpendResearchPointsMission();
                    missionData.spendResearchPoints.amount = ConvertToBigInteger(mission.upd);
                    break;
                case MissionType.CardUpgrade:
                    missionData.cardUpgrade = new CardUpgradeMission();
                    missionData.cardUpgrade.count = int.Parse(mission.upd);
                    break;
                case MissionType.OwnResource:
                    missionData.ownResource = new ResourceMissionItem();
                    missionData.ownResource.resource = GetCurrencyNameEnum(mission);
                    missionData.ownResource.amount = ConvertToBigInteger(mission.upd);
                    break;
            }
        }

        private IndustryData GetIndustryData(Mission mission)
        {
            switch (mission.industry)
            {
                case Bitcoin:
                    return Industries[0];
                case Litecoin:
                    return Industries[1];
                case Dogecoin:
                    return Industries[2];
            }

            return null;
        }

        private string GetName(Mission mission, MissionData.MissionType missionType)
        {
            string missionData = "MissionData";

            switch (missionType)
            {
                case MissionType.Industry:
                    return $"{mission.industry}Industry{Unlock}{missionData}";
                case MissionType.Trade:
                    return $"{Trade}{mission.industry}{missionData}";
                case MissionType.CollectResource:
                    return $"Collect{mission.industry}{missionData}";
                case MissionType.Card:
                    return $"CollectCard{missionData}";
                case MissionType.CollectNodes:
                    return $"CollectResearchPoints{missionData}";
                case MissionType.SpendNodes:
                    return $"{Spend}ResearchPoints{missionData}";
                case MissionType.CardUpgrade:
                    return $"CardUpgrade{missionData}";
                case MissionType.OwnResource:
                    return $"{Own}{mission.industry}{mission.resource.Replace(" ", "")}{missionData}";
            }

            return missionData;
        }

        private string GetPath(Mission mission)
        {
            string subfolder = "";

            switch (GetMissionType(mission))
            {
                case MissionType.None:
                    break;
                case MissionType.Industry:
                    subfolder = "Industry Unlock";
                    break;
                case MissionType.Trade:
                    subfolder = $"{Trade}/";
                    subfolder += $"{mission.industry.Replace(" ", "")}";
                    break;
                case MissionType.CollectResource:
                    subfolder = "Collect Resource/";
                    subfolder += $"{mission.industry.Replace(" ", "")}";
                    break;
                case MissionType.Card:
                    subfolder = "CollectCard";
                    break;
                case MissionType.CollectNodes:
                    subfolder = "CollectResearchPoints";
                    break;
                case MissionType.SpendNodes:
                    subfolder = "SpendResearchPoints";
                    break;
                case MissionType.CardUpgrade:
                    subfolder = "CardUpgrade";
                    break;
                case MissionType.OwnResource:
                    subfolder = "Own Resource/";
                    subfolder += $"{mission.industry.Replace(" ", "")} Industry";
                    break;
            }

            string path = Folder + subfolder;

            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }

            return path + "/";
        }

        private void DeleteAsset(ScriptableObject obj)
        {
            string assetPath = AssetDatabase.GetAssetPath(obj);
            bool success = AssetDatabase.DeleteAsset(assetPath);
            AssetDatabase.Refresh();
        }

        private void ReadJson()
        {
            var textAsset = Resources.Load<TextAsset>(JSONFILE);

            if (textAsset != null)
            {
                _missions = JsonConvert.DeserializeObject<Mission[]>(textAsset.text);
            }
        }

        private EBigInteger ConvertToBigInteger(string scientificNotation)
        {
            try
            {
                //scientificNotation = scientificNotation.ToLower();
                //scientificNotation = scientificNotation.Replace(",", ".");
                //double doubleValue = double.Parse(scientificNotation, NumberStyles.Float, CultureInfo.InvariantCulture);
                var big = new EBigInteger(ParseBigInteger(scientificNotation));

                return big;
            }
            catch
            {
                Debug.Log("ERROR VALUE: " + scientificNotation);
                return null;
            }
        }

        private BigInteger ParseBigInteger(string value)
        {
            int decimalPlaces = CountDecimalPlaces(value);
            value = value.Replace(",", "");
            value = value.Replace(".", "");

            if (!value.Contains("e") && !value.Contains("E"))
            {
                return BigInteger.Parse(value);
            }

            string[] parts = value.Split('e', 'E');
            if (parts.Length != 2 || parts[1] == string.Empty)
            {
                return BigInteger.Parse(parts[0]);
            }

            var significand = BigInteger.Parse(parts[0]);
            int exponent = int.Parse(parts[1]);

            return significand * BigInteger.Pow(10, (exponent - decimalPlaces));
        }

        private int CountDecimalPlaces(string number)
        {
            int eIndex = number.IndexOf('E');
            int dotIndex = number.IndexOf('.');
            int commaIndex = number.IndexOf(',');

            // Находим ближайший разделитель (точку или запятую) перед 'E'
            int separatorIndex = -1;
            if (dotIndex != -1 && (dotIndex < eIndex || eIndex == -1))
            {
                separatorIndex = dotIndex;
            }
            if (commaIndex != -1 && (commaIndex < eIndex || eIndex == -1) && (separatorIndex == -1 || commaIndex < separatorIndex))
            {
                separatorIndex = commaIndex;
            }

            if (separatorIndex == -1 || eIndex == -1 || separatorIndex > eIndex)
            {
                return 0; // Нет десятичных знаков
            }

            return eIndex - separatorIndex - 1;
        }

#region Conversions To Enum
        private MissionType GetMissionType(Mission mission)
        {
            switch (mission.missionType)
            {
                case Own:
                    return MissionType.OwnResource;
                case Trade:
                    return MissionType.Trade;
                case Upgrade:
                    return MissionType.CardUpgrade;
                case Collect:
                    if (mission.resource == ResearchPoints)
                    {
                        return MissionType.CollectNodes;
                    }
                    else if (mission.resource == Cards)
                    {
                        return MissionType.Card;
                    }
                    else
                    {
                        return MissionType.CollectResource;
                    }
                case Unlock:
                    return MissionType.Industry;
                case Spend:
                    return MissionType.SpendNodes;

            }

            return MissionType.None;
        }

        private ChestType GetChestType(string chestType)
        {
            switch (chestType)
            {
                case Iron:
                    return ChestType.Iron;
                case Bronze:
                    return ChestType.Bronze;
            }

            return ChestType.None;
        }

        private CurrencyNameEnum GetIndustry(Mission mission)
        {
            string industry = mission.industry;
            
            if(industry == Trade || industry == Trades)
            {
                industry = mission.resource;
            }
         
            switch (industry)
            {
                case Bitcoins:
                    return CurrencyNameEnum.Btc;
                case Bitcoin:
                    return CurrencyNameEnum.Btc;
                case Litecoin:
                    return CurrencyNameEnum.Ltc;
                case Dogecoin:
                    return CurrencyNameEnum.Doge;
            }

            return CurrencyNameEnum.None;
        }

        private CurrencyNameEnum GetCurrencyNameEnum(Mission mission)
        {
            switch (mission.resource)
            {
                case Bitcoins:
                    return CurrencyNameEnum.Btc;
                case Litecoin:
                    return CurrencyNameEnum.Ltc;
                case Dogecoin:
                    return CurrencyNameEnum.Doge;
                case CPU:
                    return GetCPUIndustry(mission.industry);
                case ASICMiner:
                    return GetAsicMinerIndustry(mission.industry);
                case MiningRig:
                    return GetMiningRigIndustry(mission.industry);
                case MiningFarm:
                    return GetMiningFarmIndustry(mission.industry);
                case CloudMining:
                    return GetCloudMiningIndustry(mission.industry);
                case MiningPool:
                    return GetMiningPoolIndustry(mission.industry);
                case FuturesContracts:
                    return GetFuturesContractIndustry(mission.industry);
                case TradingStrategies:
                    return GetTraidingStrategiesIndustry(mission.industry);
                case TradingBots:
                    return GetTradingBotsIndustry(mission.industry);
                case CryptoExchange:
                    return GetCryptoExchangeIndustry(mission.industry);
            }

            return CurrencyNameEnum.None;
        }

        private CurrencyNameEnum GetCPUIndustry(string industry)
        {
            switch (industry)
            {
                case Bitcoin:
                    return CurrencyNameEnum.BtcCpu;
                case Litecoin:
                    return CurrencyNameEnum.LtcCpu;
                case Dogecoin:
                    return CurrencyNameEnum.DogeCpu;
            }

            return CurrencyNameEnum.None;
        }

        private CurrencyNameEnum GetAsicMinerIndustry(string industry)
        {
            switch (industry)
            {
                case Bitcoin:
                    return CurrencyNameEnum.BtcAsicMiner;
                case Litecoin:
                    return CurrencyNameEnum.LtcAsicMiner;
                case Dogecoin:
                    return CurrencyNameEnum.DogeAsicMiner;
            }

            Debug.LogError("Industry " + industry);

            return CurrencyNameEnum.None;
        }

        private CurrencyNameEnum GetMiningRigIndustry(string industry)
        {
            switch (industry)
            {
                case Bitcoin:
                    return CurrencyNameEnum.BtcMiningRig;
                case Litecoin:
                    return CurrencyNameEnum.LtcMiningRig;
                case Dogecoin:
                    return CurrencyNameEnum.DogeMiningRig;
            }

            return CurrencyNameEnum.None;
        }

        private CurrencyNameEnum GetMiningFarmIndustry(string industry)
        {
            switch (industry)
            {
                case Bitcoin:
                    return CurrencyNameEnum.BtcMiningFarm;
                case Litecoin:
                    return CurrencyNameEnum.LtcMiningFarm;
                case Dogecoin:
                    return CurrencyNameEnum.DogeMiningFarm;
            }

            return CurrencyNameEnum.None;
        }

        private CurrencyNameEnum GetCloudMiningIndustry(string industry)
        {
            switch (industry)
            {
                case Bitcoin:
                    return CurrencyNameEnum.BtcCloudMining;
                case Litecoin:
                    return CurrencyNameEnum.LtcCloudMining;
                case Dogecoin:
                    return CurrencyNameEnum.DogeCloudMining;
            }

            return CurrencyNameEnum.None;
        }

        private CurrencyNameEnum GetMiningPoolIndustry(string industry)
        {
            switch (industry)
            {
                case Bitcoin:
                    return CurrencyNameEnum.BtcMiningPool;
                case Litecoin:
                    return CurrencyNameEnum.LtcMiningPool;
                case Dogecoin:
                    return CurrencyNameEnum.DogeMiningPool;
            }

            return CurrencyNameEnum.None;
        }

        private CurrencyNameEnum GetFuturesContractIndustry(string industry)
        {
            switch (industry)
            {
                case Bitcoin:
                    return CurrencyNameEnum.BtcFuturesContracts;
                case Litecoin:
                    return CurrencyNameEnum.LtcFuturesContracts;
                case Dogecoin:
                    return CurrencyNameEnum.DogeFuturesContracts;
            }

            return CurrencyNameEnum.None;
        }

        private CurrencyNameEnum GetTraidingStrategiesIndustry(string industry)
        {
            switch (industry)
            {
                case Bitcoin:
                    return CurrencyNameEnum.BtcTradingStrategies;
                case Litecoin:
                    return CurrencyNameEnum.LtcTradingStrategies;
                case Dogecoin:
                    return CurrencyNameEnum.DogeTradingStrategies;
            }

            return CurrencyNameEnum.None;
        }

        private CurrencyNameEnum GetTradingBotsIndustry(string industry)
        {
            switch (industry)
            {
                case Bitcoin:
                    return CurrencyNameEnum.BtcTradingBots;
                case Litecoin:
                    return CurrencyNameEnum.LtcTradingBots;
                case Dogecoin:
                    return CurrencyNameEnum.DogeTradingBots;
            }

            return CurrencyNameEnum.None;
        }

        private CurrencyNameEnum GetCryptoExchangeIndustry(string industry)
        {
            switch (industry)
            {
                case Bitcoin:
                    return CurrencyNameEnum.BtcCryptoExchange;
                case Litecoin:
                    return CurrencyNameEnum.LtcCryptoExchange;
                case Dogecoin:
                    return CurrencyNameEnum.DogeCryptoExchange;
            }

            return CurrencyNameEnum.None;
        }
#endregion
    }

    public class Mission
    {
        public string rank;
        public int mission;
        public string missionType;
        public string requirement;
        public string upd;
        public string resource;
        public string industry;
        public int rewardUPD;
        public string chestType;
    }
}
#endif
