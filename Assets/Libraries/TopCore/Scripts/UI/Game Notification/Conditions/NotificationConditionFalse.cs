using UnityEngine;

namespace TopCore
{
    [CreateAssetMenu(fileName = "NotificationConditionFalse", menuName = "Data/GameNotifications/NotificationConditionFalse")]
    public class NotificationConditionFalse : NotificationCondition
    {
        public override void Prepare(object param = null) { }

        public override bool IsActive()
        {
            return false;
        }
    }
}