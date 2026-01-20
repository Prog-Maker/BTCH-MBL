using System;
using UnityEngine;

namespace TopCore.TweenAnimator
{
    public abstract class TweenAnimationJobData : ScriptableObject 
    {
        public virtual string hintText => "Hint text";

        public virtual T GetJob<T>(RectTransform aRectTransform, int executionOrder = 0) 
        {
            return (T)Activator.CreateInstance(typeof(T), executionOrder);
        }
    }
}