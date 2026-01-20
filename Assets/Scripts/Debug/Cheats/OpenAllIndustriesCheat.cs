using MobileConsole;
using StandaloneHumster;
using UnityEngine;

namespace TopCore
{
    [ExecutableCommand(name = "Cheats/Open All Industries")]
    public class OpenAllIndustriesCheat : Command
    {
        public bool openAllIndustries;
        public int rank = 50;
        public int maxGenerators = 5;
        public  override async void Execute()
        {
            if (openAllIndustries)
            {
                Settings.Get<PlayerData>().resetInProgress = true;
                Settings.Get<PlayerData>().SetRank(rank);
                var industyLibrary = Settings.Get<IndustryLibrary>();
                var generators = industyLibrary.GetAllGenerators();
                foreach (var generator in generators)
                {
                    //generator.u
                }

                var cardLibrary = Settings.Get<CardLibrary>();
                foreach (var card in cardLibrary.cards)
                {
                    if (card.rankToUnlock >= rank)
                    {
                        continue;
                    }
                    card.AddCard(10);
                    card.Upgrade();
                    card.Upgrade();
                    card.Upgrade();
                }

                GameWallet.ChangeBalance(CurrencyNameEnum.Btc, 1000000000);
                GameWallet.ChangeBalance(CurrencyNameEnum.Ltc, 1000000000);
                GameWallet.ChangeBalance(CurrencyNameEnum.Doge,1000000000);


                int modValue = 1;
                EBigInteger balance = 1000000000;
                //Btc
                for (int i = 4; i < 4 + maxGenerators - 1; i++)
                {
                    GameWallet.ChangeBalance((CurrencyNameEnum)i, balance / modValue);
                    //modValue += 10;
                }

                //modValue = 5;
                //Ltc
                for (int i = 104; i < 104 + maxGenerators - 1; i++)
                {
                    Debug.Log($"Change balance {(CurrencyNameEnum)i} balance = {balance}");
                    GameWallet.ChangeBalance((CurrencyNameEnum)i, balance / modValue); 
                    //modValue += 100;
                }

                //modValue = 10;
                //Doge
                for (int i = 204; i < 204 + maxGenerators - 1; i++)
                {
                    GameWallet.ChangeBalance((CurrencyNameEnum)i, balance / modValue); 
                    //modValue += 1000;
                }
            }
        }
    }
}