using System;

namespace TopCore
{
    [Flags]
    public enum FeedbackTypes
    {
        None = 0,
        Particle = 1,
        Sound = 2,
        Haptic = 4,
        Shake = 8,

        All = Particle | Sound | Haptic | Shake,
        AllWithoutParticle = Sound | Haptic | Shake,
        AllWithoutSound = Particle | Haptic | Shake,
    }
}