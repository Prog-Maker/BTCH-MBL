using UnityEngine;

namespace TopCore
{
    [CreateAssetMenu(fileName = "NotificationConditionTrue", menuName = "Data/GameNotifications/NotificationConditionTrue")]
    public class NotificationConditionTrue : NotificationCondition
    {
        public override void Prepare(object param = null) { }

        public override bool IsActive()
        {
            return true;
        }
    }
}