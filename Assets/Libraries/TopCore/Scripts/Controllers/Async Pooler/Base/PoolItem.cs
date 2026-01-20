using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace TopCore
{
    [Serializable]
    public class PoolItem
    {
        public string name;
        public AssetReference assetReference;
        public Queue<GameObject> objectsQueue;
        public int initSize;
        public bool canBeGot => objectsQueue != null && objectsQueue.Count > 0;

        public bool canBeAdded => objectsQueue != null;
    }
}