// ReSharper disable UnusedMemberInSuper.Global

using System;
using UnityEngine;

namespace TopCore
{
    public interface IPoolObject
    {
        event Action EventReturnToPool;
        Transform transform { get; }
        GameObject gameObject { get; }
        Rigidbody rigidbody { get; }
        TrailRenderer trailRenderer { get; }
        string elementID { get; }

        /// <summary>
        ///     Object init after creation
        /// </summary>
        void Initialize(string aElementID, Action<GameObject> actionAfterInit = null);

        /// <summary>
        ///     Return to the pool
        /// </summary>
        void ReturnToPool();

        /// <summary>
        ///     Prewarm and return to the pool
        /// </summary>
        void PrewarmAndReset();
    }
}