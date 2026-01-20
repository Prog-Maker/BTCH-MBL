using System;
using System.Collections.Generic;
using NaughtyAttributes;
using UnityEngine;

// ReSharper disable HeuristicUnreachableCode

namespace TopCore
{
    /// <summary>
    ///     ScriptableStateMachine v.1.0.0 | 01.01.2024
    ///     Стейт машина для AI или просто стейтов персонажа
    /// </summary>
    public abstract class ScriptableStateMachine<T> : MonoBehaviour where T : MonoBehaviour, IStateMachite
    {
#if UNITY_EDITOR
        public const bool LOG_ENABLED = false;
        [ShowNativeProperty] public string currentState => _currentState != null ? _currentState.GetType().Name : "None";
#endif
        [Expandable] public List<BaseState<T>> states;

        public bool isActive { get; protected set; }

        #region Private Properties

        private readonly Dictionary<Type, BaseState<T>> _stateInstances = new();
        private BaseState<T> _currentState;
        private bool _isInTransition;

        #endregion Private Properties

        #region Unity Calls

        protected virtual void Awake()
        {
            Initialize();
        }

        private void Update()
        {
            if (!isActive || _isInTransition || _currentState == null)
            {
                return;
            }

            if (_currentState.isWaitForStateChange)
            {
                return;
            }

            _currentState.CaptureInput();
            _currentState.Update();
            _currentState.UpdateState();
        }

        private void FixedUpdate()
        {
            if (!isActive || _isInTransition || _currentState == null)
            {
                return;
            }

            _currentState.FixedUpdate();
        }

        #endregion Unity Calls

        public void SetState(Type nextStateType)
        {
            if (!isActive || _isInTransition)
            {
                return;
            }
            _isInTransition = true;
            if (_currentState != null)
            {
                _currentState.ExitState();
            }

            if (nextStateType == null)
            {
                return;
            }

            _currentState = _stateInstances[nextStateType];
            _currentState.ResetState();
#if UNITY_EDITOR
            if (LOG_ENABLED)
#pragma warning disable CS0162
            {
                Debug.Log($"SetState: name = {gameObject.name} _currentState = {_currentState.GetType()}");
            }
#pragma warning restore CS0162
#endif
            _currentState.EnterState();
            _isInTransition = false;
        }

        #region Private Methods

        private void Initialize()
        {
            if (states.Count == 0)
            {
                enabled = false;
                return;
            }

            var runner = gameObject.GetComponent<T>();
            states.ForEach(s =>
            {
                var stateInstance = Instantiate(s);
                stateInstance.Initialize(runner);
                _stateInstances.Add(stateInstance.GetType(), stateInstance);
            });
            isActive = true;
        }

        #endregion Private Methods
    }
}