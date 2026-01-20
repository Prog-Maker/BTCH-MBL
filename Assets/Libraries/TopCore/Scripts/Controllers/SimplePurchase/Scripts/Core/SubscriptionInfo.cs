using System;

namespace TopCore.IAP
{
	/// <summary>
	/// Store Subscription information
	/// </summary>
	public class SubscriptionInfo
    {
        public bool isActive;
        public bool isCancelled;
        public DateTime expireDate;
        public DateTime cancelDate;
    }
}