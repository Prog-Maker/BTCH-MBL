using System;
using Anthill.Inject;
using UnityEngine;

namespace TopCore
{
    public class BaseState<T> : ScriptableObject where T : MonoBehaviour, IStateMachite
    {
        public float stateChangeDelay;
        public bool isWaitForStateChange { get; protected set; }
        //[Inject] protected BattleMaster _battleMaster;
        protected T runner;

        public virtual void Initialize(T aRunner)
        {
            AntInject.Inject(this);
            this.runner = aRunner;
        }

        public virtual void EnterState(){}

        public virtual void CaptureInput(){}

        public virtual void Update(){}

        public virtual void FixedUpdate(){}

        public virtual void UpdateState(){}

        public virtual void ExitState(){}

        public virtual void ResetState()
        {
            isWaitForStateChange = false;
        }
        protected bool HasTimeElapsed(ref float time)
        {
            time -= Time.deltaTime;
            if (time <= 0f)
            {
                time = 0f;
                return true;
            }

            return false;
        }

        protected async void SetState(Type nextStateType)
        {
            isWaitForStateChange = true;
            //Debug.Log($"SetState: delay = {stateChangeDelay} to state = {nextStateType.Name}");
            if (await UniTaskEx.Delay(stateChangeDelay, runner))
            {
                return;
            }
            //Debug.Log($"SetState: _runner.SetState to state = {nextStateType.Name}");
            runner.SetState(nextStateType);
            isWaitForStateChange = false;
        }
    }
}