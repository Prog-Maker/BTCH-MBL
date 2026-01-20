using static TopCore.AdInterstitial;

namespace TopCore.Adapters
{
    public interface IInterstitialAdapter
    {
        public event InterstitialDelegate EventReady;
        public event InterstitialDelegate EventOpened;
        public event InterstitialDelegate EventClosed;

        public void OnReady(InterstitialDelegate callback);
        public void OnOpened(InterstitialDelegate callback);
        public void OnClosed(InterstitialDelegate callback);
        public void OnShowFailed(InterstitialDelegate callback);
        public void OnClicked(InterstitialDelegate callback);
    }
}