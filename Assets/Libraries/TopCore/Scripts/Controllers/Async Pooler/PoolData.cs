using UnityEngine;

namespace TopCore
{
    [CreateAssetMenu(menuName = "Data/TopCore/Pool Data")]
    public class PoolData : ScriptableObject
    {
        public PoolWeightSettings[] spawnedObjects;
    }
}