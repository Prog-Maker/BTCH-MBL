using System.Collections;
using UnityEngine;

namespace TopCore.Adapters
{
    public abstract class AdAdapter
    {
        public abstract bool IsReady { get; }
        
        protected AdWrapper wrapper;
        protected bool isLoading;
        protected string placeName;
        
        private int _tryCount = 5;

        public abstract void LoadAd();
        public abstract void ClearCallbacks();
        public abstract void Show(string placeName);
        public abstract void Initialize(AdWrapper aWrapper);

        public IEnumerator WaitAndLoadAd()
        {
            isLoading = true;
            _tryCount--;
            
            yield return new WaitForSecondsRealtime(5f);

            LoadAd();
            isLoading = false;
        }
    }
}