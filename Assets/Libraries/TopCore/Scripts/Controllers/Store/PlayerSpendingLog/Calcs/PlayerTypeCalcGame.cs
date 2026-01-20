using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "PlayerTypeCalcGame", menuName = "Data/Game/PlayerSpendingLogger/PlayerTypeCalcGame")]
public class PlayerTypeCalcGame : PlayerTypeCalc
{
    public override PlayerSpendingTypeEnum Calculate(List<PlayerSpendingLogger.SpendingLogItem> spendingLog)
    {
        if (spendingLog.Count == 0)
        {
            return PlayerSpendingTypeEnum.PotentialPayer;
        }
        //Если игрок купил что-то за деньги, игрок становится плательщиком навсегда
        if (spendingLog.Any(s => s.spentName == SpentNameEnum.IapPurchase))
        {
            return PlayerSpendingTypeEnum.Payer;
        }
        //Если потенциальный плательщик закрыл поп-ап покупки ресурсов два раза и ничего не купил за реал - он становится неплательщиком
        if (spendingLog[^1].spentName == SpentNameEnum.ClosePurchaseView && spendingLog[^1].amount >= 2)
        {
            return PlayerSpendingTypeEnum.Miser;
        }

        //Если неплательщик что-то купит за золото в банке или перекует пушку, он станет потенциальным плательщиком. 
        if (spendingLog[^1].spentName == SpentNameEnum.BuyWithHardCurrency)
        {
            return PlayerSpendingTypeEnum.PotentialPayer;
        }

        return PlayerSpendingTypeEnum.PotentialPayer;
    }
}