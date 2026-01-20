using UnityEngine;

namespace TopCore
{
    [CreateAssetMenu(fileName = "NotificationConditionShop", menuName = "Data/GameNotifications/NotificationConditionShop")]
    public class NotificationConditionShop : NotificationCondition
    {
        public override void Prepare(object param = null) { }

        public override bool IsActive()
        {
            return false;
        }
    }
}