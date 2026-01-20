using System.Collections.Generic;
using NaughtyAttributes;
using UnityEngine;

namespace TopCore
{
    public class BrainPack<T> : ScriptableObject where T : MonoBehaviour, IStateMachite
    {
        [Expandable] public List<BaseState<T>> states;
    }
}