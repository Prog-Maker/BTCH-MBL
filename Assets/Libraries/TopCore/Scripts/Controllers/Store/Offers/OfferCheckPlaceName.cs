using System;

namespace TopCore.Store
{
    [Flags]
    public enum OfferCheckPlaceName
    {
        None = 0,
        GameStart = 1 << 0,
        ReturnFromLevel = 1 << 1,
        IapPurchased = 1 << 2,
        TimerCompleted = 1 << 3,



        All = GameStart | ReturnFromLevel | IapPurchased | TimerCompleted,
    }
}