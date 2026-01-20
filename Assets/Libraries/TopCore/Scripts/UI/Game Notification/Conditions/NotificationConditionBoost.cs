using StandaloneHumster;
using TopCore.UI;
using UnityEngine;

namespace TopCore
{
    [CreateAssetMenu(fileName = "NotificationConditionBoost",
                     menuName = "Data/GameNotifications/NotificationConditionBoost")]
    public class NotificationConditionBoost : NotificationCondition
    {
        public override void Prepare(object param = null) { }

        public override bool IsActive()
        {
            var mineController = Menu.Get<MineController>();
            return mineController.isVisible;
        }
    }
}