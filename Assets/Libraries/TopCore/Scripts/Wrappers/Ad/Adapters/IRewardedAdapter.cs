using static TopCore.AdRewarded;

namespace TopCore.Adapters
{
    public interface IRewardedAdapter
    {
        public event RewardedDelegate EventReady;
        public event RewardedDelegate EventOpened;
        public event RewardedDelegate EventClosed;
        public event RewardedDelegate EventSuccess;
        public event RewardedDelegate EventFailure;
        public event RewardedDelegate EventClicked;

        public void OnReady(RewardedDelegate callback);
        public void OnOpen(RewardedDelegate callback);
        public void OnClosed(RewardedDelegate callback);
        public void OnSucces(RewardedDelegate callback);
        public void OnClick(RewardedDelegate callback);
        public void OnFailure(RewardedDelegate callback);
    }
}