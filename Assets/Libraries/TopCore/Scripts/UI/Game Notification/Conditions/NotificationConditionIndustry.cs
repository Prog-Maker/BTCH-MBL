using System.Numerics;
using StandaloneHumster;
using UnityEngine;

namespace TopCore
{
    [CreateAssetMenu(fileName = "NotificationConditionIndustry",
                     menuName = "Data/GameNotifications/NotificationConditionIndustry")]
    public class NotificationConditionIndustry : NotificationCondition
    {
        public GeneratorData generatorData;


        public override void Prepare(object param = null) { }

        public override bool IsActive()
        {
            bool isActive = !generatorData.IsLocked() && GameWallet.GetCurrencyBalance<EBigInteger>(generatorData.generateResourceName) == BigInteger.Zero;
            return isActive;
        }
    }
}