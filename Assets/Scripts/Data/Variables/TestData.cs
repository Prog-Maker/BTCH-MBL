using NaughtyAttributes;
using TopCore;
using UnityEngine;

namespace StandaloneHumster
{
    [CreateAssetMenu(fileName = "TestData", menuName = "Data/Game/Settings/TestData")]
    public class TestData : ScriptableObject
    {
        public EBigInteger variable1;
        public EBigInteger variable2;
        public BigIntegerVariable btc;

        //[Button]
        //public void Test()
        //{
        //    Debug.Log($"variable1 = {variable1} variable2 = {variable2}");
        //    Debug.Log($" variable1 + variable2 = {variable1 + variable2}");
        //    Debug.Log($" variable1 * variable2 = {variable1 * variable2}");
        //    Debug.Log($" variable1 / variable2 = {variable1 / variable2}");
        //}

        [Button]
        public void Set()
        {
            btc.value = 666;
        }

        [Button]
        public void Print()
        {
            Debug.Log($"btc.value = {btc.value}");
        }

        public long initialValue = 100000000;
        public int conts = 100;
        [Button]
        public void TestRoundedPrint()
        {
            EBigInteger value = 1000;
            for (int i = 0; i < conts; i++)
            {
                Debug.Log($"Ronded value = {value.ToRoundedString()} value = {value}");
                value += value;
            }
        }
    }
}