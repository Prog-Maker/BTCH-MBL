using System.Linq;
using UnityEngine;

namespace TopCore.UI
{
    public class GameNotificationUi : MonoBehaviour
    {
        #region Public Variables

        public GameObject notificator;
        public NotificationCondition[] activateConditions;
        public bool isActive { get; private set; } = true;
        #endregion Public Variables

        #region Unity Calls

        private void Awake()
        {
            PrepareNotifications();
        }

        #endregion Unity Calls

        #region Public Methods

        public void SetActive(bool value)
        {
            isActive = value;
        }

        public void PrepareNotifications(object param)
        {
            foreach (var activateCondition in activateConditions)
            {
                activateCondition.Prepare(param);
            }
        }

        public void UpdateState()
        {
            if (!isActive)
            {
                return;
            }
            notificator.SetActive(AnyConditionActive());
        }

        public void Hide()
        {
            notificator.SetActive(false);
        }

        #endregion Public Methods

        #region Private Methods

        private bool AnyConditionActive()
        {
            return activateConditions.Any(activateCondition => activateCondition.IsActive());
        }

        private void PrepareNotifications()
        {
            foreach (var activateCondition in activateConditions)
            {
                activateCondition.Prepare();
            }
        }

        #endregion Private Methods
    }
}