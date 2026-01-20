using Anthill.Inject;
using TopCore;
using UnityEngine;


    public class UpdatePool : MonoBehaviour
    {
        public string poolGroupName = "ScenePool";
        public PoolData[] poolData;
        [Inject] protected AsyncPooler _asyncPooler;

        private void Awake()
        {
            AntInject.Inject(this);
            if (_asyncPooler == null)
            {
                return;
            }

            //Debug.Log($"UpdatePool: Awake");
            foreach (var data in poolData)
            {
                _asyncPooler.AddToPool(poolGroupName, data.spawnedObjects);
            }
        }

        private void OnDestroy()
        {
            _asyncPooler.RemoveFromPool(poolGroupName);
        }
    }
