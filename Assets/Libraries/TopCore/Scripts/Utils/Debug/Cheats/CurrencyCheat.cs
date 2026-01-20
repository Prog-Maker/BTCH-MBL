using System;
using System.Numerics;
using Anthill.Inject;
using MobileConsole;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI;
using Object = UnityEngine.Object;

namespace TopCore
{
    [ExecutableCommand(name = "Cheats/Currency")]
    public class CurrencyCheat : Command
    {
        #region Inner Classes
        public enum CurrencyNameInnerEnum
        {
            None,
            Btc,
            Ltc,
            Doge,
            //Bitcoin
            BtcCpu,
            BtcAsicMiner,
            BtcMiningRig,
            BtcMiningFarm,
            BtcCloudMining,
            BtcMiningPool,
            BtcFuturesContract,
            BtcTraidingStrategies,
            BtcTradingBots,
            BtcCryptoExchange,
            //Eth
            LtcCpu,
            LtcAsicMiner,
            LtcMiningRig,
            LtcMiningFarm,
            LtcCloudMining,
            LtcMiningPool,
            LtcFuturesContract,
            LtcTraidingStrategies,
            LtcTradingBots,
            LtcCryptoExchange,
            //Ton
            DogeCpu,
            DogeAsicMiner,
            DogeMiningRig,
            DogeMiningFarm,
            DogeCloudMining,
            DogeMiningPool,
            DogeFuturesContract,
            DogeTraidingStrategies,
            DogeTradingBots,
            DogeCryptoExchange,
            //
            Energy,
            Node,

            //Metafarm
            Hks,
            //Store
            Money,
            Gems,

        }
        

        #endregion
        public CurrencyNameInnerEnum currency;
        public string amount = "";

        public override void InitDefaultVariableValue()
        {
            var go = new GameObject("[MobileConsoleKeyBoardSwitch]");
            go.AddComponent<ConsoleHelper>();
            Object.DontDestroyOnLoad(go);
        }


        public override void Execute()
        {
            AntInject.Inject(this);

            string enum1String = currency.ToString();
            var enum2Value = (CurrencyNameEnum)Enum.Parse(typeof(CurrencyNameEnum), enum1String);

            Debug.Log($"CurrencyCheat:  currency = {enum2Value.ToString()} currency = {(int)enum2Value}");
            Debug.Log($"amount = {amount} BigInteger.Parse(value) = {BigInteger.Parse(amount)}");
            GameWallet.ChangeBalance(enum2Value, new EBigInteger(amount));
        }
    }
}