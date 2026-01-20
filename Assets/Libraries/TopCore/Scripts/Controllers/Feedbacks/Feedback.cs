using NaughtyAttributes;
using UnityEngine;

namespace TopCore
{
    [System.Serializable]
    public class Feedback
    {
        public bool useParticle;
        [ShowIf("useParticle")][AllowNesting]
        public string effectName;
        [ShowIf("useParticle")][AllowNesting]
        public Vector3 offset;

        public bool useSound;
        [ShowIf("useSound")][AllowNesting]
        public string soundName;
        [ShowIf("useSound")][AllowNesting]
        public float volumeProportion = 1f;

        public bool useHaptic;
        [ShowIf("useHaptic")][AllowNesting]
        public VibrateType vibrateType = VibrateType.Light;

        public bool shakeCamera;
        [ShowIf("shakeCamera")][AllowNesting]
        public string shakePresetName = "MiddleShakePreset";


        public Feedback GetCopy()
        {
            var feedback = new Feedback
            {
                useParticle = useParticle,
                effectName = effectName,
                offset = offset,

                useSound = useSound,
                soundName = soundName,
                volumeProportion = volumeProportion,

                useHaptic = useHaptic,
                vibrateType = vibrateType,

                shakeCamera = shakeCamera,
                shakePresetName = shakePresetName

            };
            return feedback;
        }
    }
}