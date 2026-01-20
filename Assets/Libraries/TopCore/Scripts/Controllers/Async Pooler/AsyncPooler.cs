// ReSharper disable UnusedMember.Global

using System;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace TopCore
{
    /// <summary>
    ///     AsyncPooler v.1.5.1 | 19.01.2024
    ///     Асинхронный пулер на addressables
    /// </summary>
    /// History
    /// 1.5.1 07.03.2024 - добавил метод
    [DefaultExecutionOrder(-100)]
    public class AsyncPooler : PoolerBase
    {
        private const bool SHOW_FULL_LOG = false;
        private const string DEFAULT_POOL_GROUP_NAME = "default";

        public event Action EventPoolInitialized;
        public bool initialized { get; private set; }

        private int _poolsCount;
        private Action _onPoolInitialized;
        private readonly List<IPoolObject> _activeObjects = new();

        private void Awake()
        {
            Init();
        }

        public override void Init()
        {
            initialized = false;
            poolContainer = new GameObject("Async Pool").transform;
        }

        public override async void AddToPool(string groupName, PoolWeightSettings[] poolData)
        {
            initialized = false;
            _poolsCount++;
            var poolDict = GetPoolDictionary(poolData);
            var tasks = new List<UniTask>();
            foreach (var data in poolDict)
            {
                for (int i = 0; i < data.Value.initSize; i++)
                {
                    tasks.Add(SpawnInitAsync(data.Value.assetReference, poolContainer));
                }
            }

            await UniTask.WhenAll(tasks);
            if (poolsDictionary.TryGetValue(groupName, out var value))
            {
                foreach (var dict in poolDict)
                {
                    value.Add(dict.Key, dict.Value);
                }
            }
            else
            {
                poolsDictionary.Add(groupName, poolDict);
            }

            _poolsCount--;
            if (_poolsCount != 0)
            {
                return;
            }

            initialized = true;
            EventPoolInitialized?.Invoke();
            _onPoolInitialized?.Invoke();
            Debug.Log("AsyncEffectsPooler: CreateInitialPool Completed!");
        }

        public void SetOnInitialized(Action callback)
        {
            _onPoolInitialized = callback;
            if (initialized)
            {
                _onPoolInitialized?.Invoke();
            }
        }

        public override void RemoveFromPool(string groupName)
        {
            if (poolContainer != null)
            {
                for (int i = 0; i < poolContainer.childCount; i++)
                {
                    var poolObject = poolContainer.GetChild(i).GetComponent<IPoolObject>();
                    if (poolObject == null)
                    {
                        Debug.Log($"Cant find IPoolObject on {poolContainer.GetChild(i).name}");
                        continue;
                    }

                    poolObject.ReturnToPool();
                }
            }

            foreach (var d in poolsDictionary.Where(p => p.Key == groupName || p.Key == null).SelectMany(data => data.Value))
            {
                while (d.Value.objectsQueue.Count > 0)
                {
                    var obj = d.Value.objectsQueue.Dequeue();
                    if (obj != null)
                    {
                        Addressables.ReleaseInstance(obj);
                    }
                }
            }

            poolsDictionary.Remove(groupName);
        }

        public async UniTask<IPoolObject[]> SpawnAsyncAll(AssetReference objectReference, Vector3 position, int count)
        {
            var tasks = new List<UniTask<IPoolObject>>();
            for (int i = 0; i < count; i++)
            {
                tasks.Add(SpawnAsync(objectReference, position, Vector3.zero));
            }

            var pooledObjects = await UniTask.WhenAll(tasks);
            return pooledObjects;
        }

        public void Spawn(string referenceName, Vector3 position)
        {
            var objectReference = GetReference(referenceName);
            Spawn(objectReference, position, Vector3.zero);
        }

        public void Spawn(string referenceName, Transform target, Vector3 offset = default)
        {
            var objectReference = GetReference(referenceName);
            Spawn(objectReference, target, offset);
        }

        public void Spawn(AssetReference objectReference, Transform target, Vector3 offset = default)
        {
            SpawnAsync(objectReference, target, offset == default ? Vector3.zero : offset).Forget();
        }

        public void Spawn(AssetReference objectReference, Vector3 position)
        {
            Spawn(objectReference, position, Vector3.zero);
        }

        public void Spawn(AssetReference objectReference, Vector3 position, Vector3 direction)
        {
            SpawnAsync(objectReference, position, direction).Forget();
        }

        public async UniTask<IPoolObject> SpawnAsync(string referenceName, Vector3 position)
        {
            var objectReference = GetReference(referenceName);
            return await SpawnAsync(objectReference, position, Vector3.zero);
        }

        public async UniTask<IPoolObject> SpawnAsync(string referenceName, Transform target, Vector3 offset = default)
        {
            var objectReference = GetReference(referenceName);
            return await SpawnAsync(objectReference, target, offset);
        }

        public async UniTask<IPoolObject> SpawnAsync(AssetReference objectReference, Vector3 position)
        {
            return await SpawnAsync(objectReference, position, Vector3.zero);
        }

        public async UniTask<IPoolObject> SpawnAsync(AssetReference objectReference, Transform target)
        {
            return await SpawnAsync(objectReference, target, Vector3.zero);
        }

        public async UniTask<IPoolObject> SpawnAsync(AssetReference objectReference, Vector3 position, Quaternion rotation)
        {
            return await SpawnAsync(objectReference, position, rotation.eulerAngles);
        }

        public async UniTask<IPoolObject> SpawnAsync(AssetReference objectReference, Vector3 position, Vector3 rotation)
        {
            if (objectReference == null || string.IsNullOrEmpty(objectReference.AssetGUID))
            {
                return null;
            }

            var pool = GetPoolByGuid(objectReference.AssetGUID);
            if (pool == null)
            {
#if UNITY_EDITOR
                Debug.LogWarning($"Can't find objectReference {objectReference.editorAsset.name} in pool.");
#endif
                var poolGroup = poolsDictionary.FirstOrDefault(p => p.Key == DEFAULT_POOL_GROUP_NAME);
                if (poolGroup.Value == null)
                {
                    poolsDictionary.Add(DEFAULT_POOL_GROUP_NAME, new Dictionary<string, PoolItem>());
                    poolGroup = poolsDictionary.FirstOrDefault(p => p.Key == DEFAULT_POOL_GROUP_NAME);
                }

                poolGroup.Value.Add(objectReference.AssetGUID, new PoolItem
                {
                    assetReference = objectReference,
                    objectsQueue = new Queue<GameObject>()
                });
            }
#if UNITY_EDITOR
            //Debug.Log($"SpawnAsync {objectReference.editorAsset.name}.");
#endif
            var pooledObj = await SpawnAsync(objectReference.AssetGUID, poolContainer, position, rotation);
            _activeObjects.Add(pooledObj);
            return pooledObj;
        }

        public async UniTask<IPoolObject> SpawnAsync(AssetReference objectReference, Transform target, Vector3 offset)
        {
            if (objectReference == null || string.IsNullOrEmpty(objectReference.AssetGUID))
            {
                return null;
            }

            var pool = GetPoolByGuid(objectReference.AssetGUID);
            if (pool == null)
            {
#if UNITY_EDITOR
                Debug.LogWarning($"Can't find objectReference {objectReference.editorAsset.name} in pool.");
#endif
                var poolGroup = poolsDictionary.FirstOrDefault(p => p.Key == DEFAULT_POOL_GROUP_NAME);
                if (poolGroup.Value == null)
                {
                    poolsDictionary.Add(DEFAULT_POOL_GROUP_NAME, new Dictionary<string, PoolItem>());
                    poolGroup = poolsDictionary.FirstOrDefault(p => p.Key == DEFAULT_POOL_GROUP_NAME);
                }

                poolGroup.Value.Add(objectReference.AssetGUID, new PoolItem
                {
                    assetReference = objectReference,
                    objectsQueue = new Queue<GameObject>()
                });
            }
#if UNITY_EDITOR
            //Debug.Log($"SpawnAsync {objectReference.editorAsset.name}.");
#endif
            var pooledObj = await SpawnAsync(objectReference.AssetGUID, poolContainer, target, offset);
            _activeObjects.Add(pooledObj);
            return pooledObj;
        }

        public void ReturnToThePool(IPoolObject poolObject)
        {
            if (poolObject.elementID == null)
            {
                return;
            }

            if (_activeObjects.Contains(poolObject))
            {
                _activeObjects.Remove(poolObject);
            }
            //else
            //{
            //    Debug.LogWarning($"Pool Object ={poolObject.gameObject.name} not found in _activeObjects List.");
            //}

            var pool = GetPoolByGuid(poolObject.elementID);
            if (pool != null && !pool.objectsQueue.Contains(poolObject.gameObject))
            {
                if (pool.canBeAdded)
                {
#if UNITY_EDITOR
                    LogData(pool);
#endif
                    pool.objectsQueue.Enqueue(poolObject.gameObject);
                    poolObject.gameObject.transform.SetParent(poolContainer);
                    return;
                }
            }

            if (pool == null)
            {
                Addressables.ReleaseInstance(poolObject.gameObject);
            }
        }

        public void CallEventPoolInitialized()
        {
            EventPoolInitialized?.Invoke();
        }

        public void ReturnAllToPool()
        {
            var activeObjects = _activeObjects.ToArray(); // в момент удаления список может изменится
            foreach (var activeObject in activeObjects)
            {
                activeObject.ReturnToPool();
                activeObject.transform.SetParent(poolContainer);
            }

            _activeObjects.Clear();
        }

        #region Private Methods

        private AssetReference GetReference(string referenceName)
        {
            var pool = GetPoolByName(referenceName);
            if (pool == null)
            {
#if UNITY_EDITOR
                Debug.LogError($"Reference {referenceName} not found in pool");
#endif
                return null;
            }

            return pool.assetReference;
        }

        private async UniTask<IPoolObject> SpawnAsync(string objectGuid, Transform parent, Vector3 position, Vector3 rotation)
        {
            IPoolObject poolObject;
            var pool = GetPoolByGuid(objectGuid);
            if (pool.objectsQueue.Any(o => o == null))
            {
                pool.objectsQueue = new Queue<GameObject>(pool.objectsQueue.Where(o => o != null));
            }

            if (pool.canBeGot)
            {
#pragma warning disable 162
                if (SHOW_FULL_LOG)
                    // ReSharper disable HeuristicUnreachableCode
                {
                    Debug.Log($"AsyncPooler SpawnAsync: Get Object From Pool objectGuid = {objectGuid}");
                }
                // ReSharper restore HeuristicUnreachableCode
#pragma warning restore 162

                var go = pool.objectsQueue.Dequeue();
                if (go == null)
                {
                    Debug.LogWarning($"Object from pull is null objectGuid = {objectGuid} count = {pool.objectsQueue.Count}");
                    return null;
                }

                poolObject = go.GetComponent<IPoolObject>();

                if (poolObject == null)
                {
                    Debug.LogWarning($"Can't find IPoolObject on spawned object {go.name}");
                    return null;
                }

                poolObject.gameObject.transform.SetParent(parent);
                poolObject.gameObject.transform.position = position;
                if (rotation != Vector3.zero)
                {
                    go.transform.rotation = Quaternion.Euler(rotation);
                }
            }
            else
            {
                poolObject = await CreateNewInstance<IPoolObject>(pool.assetReference, parent);
            }

            if (poolObject == null)
            {
                Debug.LogWarning("Can't find IPoolObject on spawned object");
                return null;
            }

            poolObject.Initialize(objectGuid, go =>
            {
                // ReSharper disable once ConditionIsAlwaysTrueOrFalse
                if (SHOW_FULL_LOG)
#pragma warning disable 162
                {
                    Debug.Log($"AsyncPooler SpawnAsync: ObjectSpawned objectGuid = {objectGuid}");
                }
#pragma warning restore 162

                go.transform.position = position;
                if (rotation != Vector3.zero)
                {
                    go.transform.rotation = Quaternion.Euler(rotation);
                }

                if (go.activeSelf)
                {
                    go.SetActive(false);
                }

                go.SetActive(true);
            });

            return poolObject;
        }

        private async UniTask<IPoolObject> SpawnAsync(string objectGuid, Transform parent, Transform target, Vector3 offset)
        {
            IPoolObject poolObject;
            var pool = GetPoolByGuid(objectGuid);

            if (pool.canBeGot)
            {
                var go = pool.objectsQueue.Dequeue();
                if (go == null)
                {
                    Debug.LogWarning($"Object from pull is null objectGuid = {objectGuid}");
                    return null;
                }

                poolObject = go.GetComponent<IPoolObject>();
            }
            else
            {
                poolObject = await CreateNewInstance<IPoolObject>(pool.assetReference, parent);
            }

            poolObject.Initialize(objectGuid, go =>
            {
                go.transform.SetParent(target);
                go.transform.localPosition = offset;
                go.transform.localRotation = Quaternion.identity;
                if (go.activeSelf)
                {
                    go.SetActive(false);
                }

                go.SetActive(true);
            });

            return poolObject;
        }

        #endregion Private Methods
    }
}