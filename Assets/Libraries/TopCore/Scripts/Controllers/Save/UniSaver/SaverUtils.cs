using System.Globalization;
using UnityEngine;

namespace TopCore
{
    public static class SaverUtils
    {
        public static string Vec2ToStr(Vector2 aValue)
        {
            return $"{aValue.x} {aValue.y}";
        }

        public static Vector2 StrToVec2(string aValue)
        {
            var v = Vector2.zero;
            string[] arr = aValue.Split(' ');
            if (arr.Length >= 2)
            {
                v.x = ParseFloat(arr[0]);
                v.y = ParseFloat(arr[1]);
            }

            return v;
        }

        public static string Vec3ToStr(Vector3 aValue)
        {
            return $"{aValue.x} {aValue.y} {aValue.z}";
        }

        public static Vector3 StrToVec3(string aValue)
        {
            var v = Vector3.zero;
            string[] arr = aValue.Split(' ');
            if (arr.Length < 3)
            {
                return v;
            }

            v.x = ParseFloat(arr[0]);
            v.y = ParseFloat(arr[1]);
            v.z = ParseFloat(arr[2]);
            return v;
        }

        public static string QuaternionToStr(Quaternion aValue)
        {
            return $"{aValue.x} {aValue.y} {aValue.z} {aValue.w}";
        }

        public static Quaternion StrToQuaternion(string aValue)
        {
            var v = Quaternion.identity;
            string[] arr = aValue.Split(' ');
            if (arr.Length < 4)
            {
                return v;
            }

            v.x = ParseFloat(arr[0]);
            v.y = ParseFloat(arr[1]);
            v.z = ParseFloat(arr[2]);
            v.w = ParseFloat(arr[3]);
            return v;
        }

        public static float ParseFloat(string aValue)
        {
            const NumberStyles style = NumberStyles.Number | NumberStyles.AllowCurrencySymbol;
            var culture = CultureInfo.CreateSpecificCulture("en-US");
            return float.TryParse(aValue.Replace(',', '.'), style, culture, out float result) ? result : 0.0f;
        }
    }
}