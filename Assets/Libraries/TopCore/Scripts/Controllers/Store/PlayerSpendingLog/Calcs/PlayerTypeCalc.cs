using System.Collections.Generic;
using UnityEngine;

public abstract class PlayerTypeCalc : ScriptableObject
{
    public abstract PlayerSpendingTypeEnum Calculate(List<PlayerSpendingLogger.SpendingLogItem> spendingLog);
}