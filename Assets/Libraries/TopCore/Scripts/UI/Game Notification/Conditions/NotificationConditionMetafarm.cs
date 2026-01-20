using StandaloneHumster;
using TopCore.UI;
using UnityEngine;

namespace TopCore
{
    [CreateAssetMenu(fileName = "NotificationConditionMetafarm", 
                     menuName = "Data/GameNotifications/NotificationConditionMetafarm")]
    public class NotificationConditionMetafarm : NotificationCondition
    {
        public override void Prepare(object param = null) { }

        public override bool IsActive()
        {
            var metaFarmData = Settings.Get<MetafarmData>();
            var metafarmController = Menu.Get<MetafarmController>();
            return metaFarmData.isMiningDone && !metafarmController.isVisible;
        }
    }
}