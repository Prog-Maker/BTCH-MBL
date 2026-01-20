using UnityEngine;

namespace TopCore
{
    public abstract class NotificationCondition : ScriptableObject
    {
        public abstract void Prepare(object param = null);
        public abstract bool IsActive();
    }
}