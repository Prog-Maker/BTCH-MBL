using static TopCore.AdInterstitial;

namespace TopCore.Adapters
{
    public abstract class AdInterstitialAdapter : AdAdapter, IInterstitialAdapter
    {
        public abstract event InterstitialDelegate EventReady;
        public abstract event InterstitialDelegate EventOpened;
        public abstract event InterstitialDelegate EventClosed;
        
        protected InterstitialDelegate _onReady;
        protected InterstitialDelegate _onOpened;
        protected InterstitialDelegate _onClosed;
        protected InterstitialDelegate _onClicked;
        protected InterstitialDelegate _onShowFailed;

        public void OnReady(InterstitialDelegate callback)
        {
            _onReady = callback;
        }

        public void OnOpened(InterstitialDelegate callback)
        {
            _onOpened = callback;
        }

        public void OnClosed(InterstitialDelegate callback)
        {
            _onClosed = callback;
        }

        public void OnShowFailed(InterstitialDelegate callback)
        {
            _onShowFailed = callback;
        }

        public void OnClicked(InterstitialDelegate callback)
        {
            _onClicked = callback;
        }

        public override void ClearCallbacks()
        {
            _onReady = null;
            _onOpened = null;
            _onClosed = null;
            _onShowFailed = null;
            _onClicked = null;
        }
    }
}