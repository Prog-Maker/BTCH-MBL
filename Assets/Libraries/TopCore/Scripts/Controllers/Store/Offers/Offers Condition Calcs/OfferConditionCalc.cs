#if !UNITY_EDITOR
using Cysharp.Threading.Tasks;
#endif

using UnityEngine;

namespace TopCore.Store
{
    public class OfferConditionCalc : ScriptableObject
    {
        public OfferCheckPlaceName checkPlaces;
        public PlayerSpendingTypeEnum checkPlayerSpendingType;
        private bool _handlersConnected;

#if !UNITY_EDITOR
        protected async void Awake()
        {
            await UniTask.WaitForEndOfFrame();
            AddListeners();
        }
#endif

        private void OnDestroy()
        {
            RemoveListeners();
        }

        public virtual bool IsActive(OfferCheckPlaceName offerCheckPlace, StoreProductData storeProductData)
        {
            return false;
        }

        protected virtual void AddListeners()
        {
            if (_handlersConnected)
            {
                return;
            }

            _handlersConnected = true;
        }

        protected virtual void RemoveListeners()
        {
            if (!_handlersConnected)
            {
                return;
            }

            _handlersConnected = false;
        }

        protected bool IsNeedCheckInPlace(OfferCheckPlaceName offerCheckPlace)
        {
            return checkPlaces.HasFlag(offerCheckPlace);
        }

        protected bool CheckPlayerSpendingType()
        {
            if (checkPlayerSpendingType == PlayerSpendingTypeEnum.None)
            {
                return true;
            }

            return PlayerSpendingLogger.playerType == checkPlayerSpendingType;
        }
    }
}