using UnityEngine;

namespace StandaloneHumster
{
    public abstract class StoreProductAmountCalc : ScriptableObject
    {
        public abstract EBigInteger GetCount();
    }
}