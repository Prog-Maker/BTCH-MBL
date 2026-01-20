using UnityEngine;

namespace TopCore
{
    public static class AnimationCurveHelper
    {
        public const float PRECISION = 0.001f;

        public static float GetTimeForValue(AnimationCurve curve, float value)
        {
            float startTime = curve.keys[0].time;
            float endTime = curve.keys[curve.length - 1].time;
            if (value > curve.Evaluate(endTime))
            {
                Debug.LogWarning($"GetTimeForValue: value {value} is out of curve range.");
                return endTime;
            }
            // Начнем с середины диапазона времени кривой
            float timeGuess = (startTime + endTime) / 2;

            // Итеративный поиск с помощью бинарного поиска
            while (Mathf.Abs(curve.Evaluate(timeGuess) - value) > PRECISION)
            {
                if (curve.Evaluate(timeGuess) < value)
                {
                    startTime = timeGuess;
                }
                else
                {
                    endTime = timeGuess;
                }

                timeGuess = (startTime + endTime) / 2;
            }

            return timeGuess;
        }
    }
}