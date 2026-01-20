using System;
using UnityEngine.AddressableAssets;

namespace TopCore
{
    [Serializable]
    public struct PoolWeightSettings
    {
        public string name;
        public AssetReference poolObjectRef;
        public int initialSize;
    }
}