using System;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.SceneManagement;

namespace TopCore
{
    public abstract class PoolerBase : MonoBehaviour
    {
        public const float INIT_SPAWN_DISTANCE = 100f;
        public Transform poolContainer { get; set; }
        public Dictionary<string, Dictionary<string, PoolItem>> poolsDictionary = new();
#if UNITY_EDITOR
        private readonly Dictionary<string, Tuple<int, int>> _logData = new();
#endif

        public abstract void Init();

        private void OnEnable()
        {
#if UNITY_EDITOR
            SceneManager.activeSceneChanged += WriteLogDataToConsoleOnActiveSceneChanged;
#endif
        }

        private void OnDisable()
        {
#if UNITY_EDITOR
            WriteLogDataToConsole();
            SceneManager.activeSceneChanged -= WriteLogDataToConsoleOnActiveSceneChanged;
#endif
        }

        protected async UniTask<T> CreateNewInstance<T>(AssetReference reference, Transform parent)
        {
            var go = await Addressables.InstantiateAsync(reference, parent);
            return go.GetComponent<T>();
        }

        public abstract void AddToPool(string groupName, PoolWeightSettings[] poolData);

        public abstract void RemoveFromPool(string groupName);

        protected Dictionary<string, PoolItem> GetPoolDictionary(PoolWeightSettings[] poolData)
        {
            var poolsDic = new Dictionary<string, PoolItem>();

            foreach (var spawned in poolData)
            {
                if (poolsDic.ContainsKey(spawned.poolObjectRef.AssetGUID))
                {
#if UNITY_EDITOR
                    Debug.LogError($"EffectsPoolData: GetPoolDictionary duplicate object = {spawned.poolObjectRef.editorAsset.name}");
#endif
                    continue;
                }

                //Debug.Log($"Add to pool {spawned.name}");
                poolsDic.Add(spawned.poolObjectRef.AssetGUID, new PoolItem
                {
                    name = spawned.name,
                    assetReference = spawned.poolObjectRef,
                    initSize = spawned.initialSize,
                    //maxSize = spawned.maxSize,
                    objectsQueue = new Queue<GameObject>()
                });
            }

            return poolsDic;
        }

        protected PoolItem GetPoolByGuid(string guid)
        {
            var pools = poolsDictionary.SelectMany(data => data.Value);
            var pool = pools.FirstOrDefault(p => p.Key == guid).Value;
            return pool;
        }

        protected PoolItem GetPoolByName(string itemName)
        {
            var pools = poolsDictionary.SelectMany(data => data.Value);
            var pool = pools.FirstOrDefault(p => p.Value.name == itemName).Value;
            return pool;
        }

        protected async UniTask<IPoolObject> SpawnInitAsync(AssetReference assetReference, Transform parent)
        {
            var poolObject = await CreateNewInstance<IPoolObject>(assetReference, parent);
            poolObject.Initialize(assetReference.AssetGUID, go =>
            {
                var cameraTransform = Camera.main != null ? Camera.main.transform : null;
                var spawnPosition = cameraTransform != null ? cameraTransform.position + cameraTransform.forward * INIT_SPAWN_DISTANCE : Vector3.back * INIT_SPAWN_DISTANCE;
                go.transform.position = spawnPosition;
                poolObject.PrewarmAndReset();
            });
            return poolObject;
        }

#if UNITY_EDITOR

        protected void LogData(PoolItem poolItem)
        {
            if (poolItem.objectsQueue.Count <= poolItem.initSize)
            {
                return;
            }

            string assetName = poolItem.assetReference.editorAsset.name;
            //Debug.LogWarning($"LogData: assetName ={assetName} initSize = {poolItem.initSize} poolItem.objectsQueue.Count = {poolItem.objectsQueue.Count}");
            _logData.TryAdd(assetName, null);

            if (_logData[assetName] == null || poolItem.objectsQueue.Count > _logData[assetName].Item2)
            {
                _logData[assetName] = new Tuple<int, int>(poolItem.initSize, poolItem.objectsQueue.Count);
            }

            //Debug.LogWarning($"AsyncEffectsPooler: Not enought objects in pool  = {pool.assetReference.editorAsset.name} currentSize = {pool.objectsQueue.Count}");
        }

        private void WriteLogDataToConsoleOnActiveSceneChanged(Scene arg0, Scene arg1)
        {
            WriteLogDataToConsole();
            _logData.Clear();
        }

        private void WriteLogDataToConsole()
        {
            if (_logData.Count == 0)
            {
                return;
            }

            Debug.LogWarning($"-----------------------------------!!! {gameObject.name} POOL LOG DATA START !!!---------------------------------");
            foreach (var data in _logData)
            {
                Debug.LogWarning($"AssetName = {data.Key} Init Size = {data.Value.Item1} Max Size = {data.Value.Item2}");
            }

            Debug.LogWarning($"-----------------------------------!!!! {gameObject.name}  POOL LOG DATA END !!!!----------------------------------");
        }

#endif
    }
}