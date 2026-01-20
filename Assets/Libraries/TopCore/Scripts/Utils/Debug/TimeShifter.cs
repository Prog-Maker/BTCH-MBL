using StandaloneHumster;
using UnityEngine;

namespace TopCore
{
    public class TimeShifter : MonoBehaviour
    {
        public float debugTimeScale = 3f;
        public float debugTimeScaleAlt = 0.33f;
        public float[] debugTimeScaleF = { 1f, 3f, 5f };

        private void Awake()
        {
#if !UNITY_EDITOR
            Destroy(this);
#endif
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.LeftShift))
            {
                TimeScaleWrapper.SetTimeScale(debugTimeScale);
            }

            if (Input.GetKeyUp(KeyCode.LeftShift))
            {
                TimeScaleWrapper.ResumeTime();
            }

            //if (Input.GetKeyDown(KeyCode.LeftAlt))
            //{
            //    TimeScaleWrapper.SetTimeScale(debugTimeScaleAlt);
            //}

            //if (Input.GetKeyUp(KeyCode.LeftAlt))
            //{
            //    TimeScaleWrapper.ResumeTime();
            //}

            if (Input.GetKeyUp(KeyCode.F1))
            {
                TimeScaleWrapper.SetTimeScale(debugTimeScaleF[0]);
            }

            if (Input.GetKeyUp(KeyCode.F2))
            {
                TimeScaleWrapper.SetTimeScale(debugTimeScaleF[1]);
            }

            if (Input.GetKeyUp(KeyCode.F3))
            {
                TimeScaleWrapper.SetTimeScale(debugTimeScaleF[2]);
            }
        }
    }
}