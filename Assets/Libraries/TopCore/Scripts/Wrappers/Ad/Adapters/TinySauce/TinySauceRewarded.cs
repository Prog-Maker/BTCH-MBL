#if TINY_SAUCE_AD
using Voodoo.Tiny.Sauce.Internal.Ads;
#endif
using static TopCore.AdRewarded;

namespace TopCore.Adapters
{
    public sealed class TinySauceRewarded : AdRewardedAdapter
    {
        public override event RewardedDelegate EventReady;
        public override event RewardedDelegate EventOpened;
        public override event RewardedDelegate EventClosed;
        public override event RewardedDelegate EventSuccess;
        public override event RewardedDelegate EventFailure;
        public override event RewardedDelegate EventClicked;
#if TINY_SAUCE_AD        
        public override bool IsReady => TSAdsManager.AreAdsEnabled;
#else
        public override bool IsReady => false;
#endif
        public override bool IsSuccess => _isSuccess;
        
        private bool _isSuccess;
        
        public override void Initialize(AdWrapper aWrapper)
        {
            wrapper = aWrapper;
            
            //TODO: подписка на ивенты SDK
        }
        
        public override void Show(string aPlaceName)
        {
            placeName = aPlaceName;
            _isSuccess = false;

            if (IsReady)
            {
#if AD_WRAPPER && TINY_SAUCE_AD   
                TSAdsManager.ShowRewardedVideo(() =>
                {
                    _onSuccess?.Invoke();
                    EventSuccess?.Invoke();
                    
                    _onClosed?.Invoke();
                    EventClosed?.Invoke();

                    _isSuccess = true;
                }, placeName);
#endif
            }
        }
        public override void LoadAd()
        {
            //TODO: загрузка рекламы
        }
    }
}