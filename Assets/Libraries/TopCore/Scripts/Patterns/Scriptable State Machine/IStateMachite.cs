using System;

namespace TopCore
{
    public interface IStateMachite
    {
        void SetState(Type nextStateType);
    }
}