using System.Collections.Generic;
using static TopCore.AdRewarded;

namespace TopCore.Adapters
{
    public abstract class AdRewardedAdapter : AdAdapter, IRewardedAdapter
    {
        public abstract event RewardedDelegate EventReady;
        public abstract event RewardedDelegate EventOpened;
        public abstract event RewardedDelegate EventClosed;
        public abstract event RewardedDelegate EventSuccess;
        public abstract event RewardedDelegate EventFailure;
        public abstract event RewardedDelegate EventClicked;
        
        protected List<RewardedDelegate> _onReady = new List<RewardedDelegate>();
        protected RewardedDelegate _onOpened;
        protected RewardedDelegate _onClosed;
        protected RewardedDelegate _onSuccess;
        protected RewardedDelegate _onClicked;
        protected RewardedDelegate _onFailure;
        
        public abstract bool IsSuccess { get; }

        public void OnReady(RewardedDelegate callback)
        {
            _onReady.Add(callback);
        }

        public void OnOpen(RewardedDelegate callback)
        {
            _onOpened = callback;
        }

        public void OnClosed(RewardedDelegate callback)
        {
            _onClosed = callback;
        }

        public void OnSucces(RewardedDelegate callback)
        {
            _onSuccess = callback;
        }

        public void OnClick(RewardedDelegate callback)
        {
            _onClicked = callback;
        }

        public void OnFailure(RewardedDelegate callback)
        {
            _onFailure = callback;
        }

        public override void ClearCallbacks()
        {
            _onReady.Clear();
            
            _onOpened = null;
            _onClosed = null;
            _onSuccess = null;
            _onClicked = null;
            _onFailure = null;
        }
    }
}