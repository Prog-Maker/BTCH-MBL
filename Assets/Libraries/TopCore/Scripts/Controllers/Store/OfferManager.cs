using System;
using Anthill.Inject;
using TopCore.UI;
using UnityEngine;

namespace TopCore.Store
{
    public class OfferManager : MonoBehaviour
    {
        public event Action EventOffersStateUpdated;

        [Tooltip("В этих местах после обновления пула будет показано окно PopUp")]
        public OfferCheckPlaceName checkPlaces;

        private StoreLibrary _storeLibrary;

        #region Unity Calls

        private void Awake()
        {
            this.InjectMono();
            _storeLibrary = Settings.Get<StoreLibrary>();
        }

        #endregion Unity Calls

        public void Init()
        {
            _storeLibrary.UpdateOffersState(OfferCheckPlaceName.GameStart);
        }

        public void UpdateOffersState(OfferCheckPlaceName offerCheckPlace)
        {
            //Debug.Log($"UpdateOffersState offerCheckPlace ={offerCheckPlace}");
            _storeLibrary.UpdateOffersState(offerCheckPlace);
            EventOffersStateUpdated?.Invoke();
            if (checkPlaces.HasFlag(offerCheckPlace))
            {
                TryShowPopUp(offerCheckPlace);
            }
        }

        #region Private Methods

        private void TryShowPopUp(OfferCheckPlaceName offerCheckPlace)
        {
            Menu.Get<OfferController>().TryShow(offerCheckPlace);
        }

        #endregion Private Methods
    }
}