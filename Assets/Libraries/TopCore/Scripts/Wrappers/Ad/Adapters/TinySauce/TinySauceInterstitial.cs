#define TINY_SAUCE_AD_
#if TINY_SAUCE_AD
using Voodoo.Tiny.Sauce.Internal.Ads;
#endif
using static TopCore.AdInterstitial;

namespace TopCore.Adapters
{
    public sealed class TinySauceInterstitial : AdInterstitialAdapter
    {
        public override event InterstitialDelegate EventReady;
        public override event InterstitialDelegate EventOpened;
        public override event InterstitialDelegate EventClosed;
#if TINY_SAUCE_AD        
        public override bool IsReady => TSAdsManager.AreAdsEnabled;
#else
        public override bool IsReady => false;
        #endif
        public override void Initialize(AdWrapper aWrapper)
        {
            wrapper = aWrapper;
            
            //TODO: подписка на ивенты SDK
        }
        
        public override void LoadAd()
        {
#if AD_WRAPPER
            //TODO: загрузка рекламы
#endif
        }
        
        public override void Show(string aPlaceName)
        {
            if (IsReady)
            {
#if AD_WRAPPER && TINY_SAUCE_AD
               TSAdsManager.ShowInterstitial(() =>
               {
                   _onClosed?.Invoke();
                   EventClosed?.Invoke();
               }, placeName);
#endif
                placeName = aPlaceName;
            }
        }
    }
}