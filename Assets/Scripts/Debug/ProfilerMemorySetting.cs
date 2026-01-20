using UnityEngine;
#if UNITY_EDITOR
using UnityEngine.Profiling;

#endif

namespace StandaloneHumster
{
    public class ProfilerMemorySetting : MonoBehaviour
    {
#if UNITY_EDITOR

        private void Start()
        {
            // Устанавливаем максимальное количество памяти для профайлера (например, 1 ГБ)
            Profiler.maxUsedMemory = 1024 * 1024 * 1024;
        }

#endif
    }
}