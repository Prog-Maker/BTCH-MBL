using StandaloneHumster;
using TopCore.UI;
using UnityEngine;

namespace TopCore
{
    [CreateAssetMenu(fileName = "NotificationConditionCards", 
                     menuName = "Data/GameNotifications/NotificationConditionCards")]
    public class NotificationConditionCards : NotificationCondition
    {
        private CardLibrary _cardLibrary;

        public override void Prepare(object param = null)
        {
        }

        public override bool IsActive()
        {
            if (!_cardLibrary)
            {
                _cardLibrary = Settings.Get<CardLibrary>();
            }
            return _cardLibrary.HasCardsToUpgrade();
        }
    }
}