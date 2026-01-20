using System;
using UnityEngine;

namespace StandaloneHumster
{
    public class ProgressionMaster : MonoBehaviour
    {
        #region Events

        public event Action EventResetProgression;

        #endregion Events

        #region Call Events

        public void CallEventResetProgression()
        {
            EventResetProgression?.Invoke();
        }

        #endregion Call Events
    }
}