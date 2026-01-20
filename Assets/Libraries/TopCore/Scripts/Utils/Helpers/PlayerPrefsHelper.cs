// ReSharper disable UnusedMember.Global

using System;
using System.Globalization;
using UnityEngine;

namespace TopCore
{
    /// <summary>
    ///     PlayerPrefsHelper v.1.0.0 | 01.01.2022
    ///     Хелпер для упрощения работы с PlayerPrefs, с возможностью шифрования
    /// </summary>
    public static class PlayerPrefsHelper
    {
        private const string HASH_CODE = "20aRgh13vf22";

        public static void Save(string prefName, object value)
        {
            switch (value)
            {
                case int i:
                    PlayerPrefs.SetInt(prefName, i);
                    break;

                case bool b:
                    PlayerPrefs.SetInt(prefName, b ? 1 : 0);
                    break;

                case string:
                    PlayerPrefs.SetString(prefName, value.ToString());
                    break;

                case float f:
                    PlayerPrefs.SetFloat(prefName, f);
                    break;

                case DateTime t:
                    PlayerPrefs.SetString(prefName, t.ToBinary().ToString());
                    break;
            }

            string hashValue = value + HASH_CODE;
            if (value is bool b1)
            {
                int intValue = b1 ? 1 : 0;
                hashValue = intValue + HASH_CODE;
            }

            PlayerPrefs.SetString(prefName + "_hs", CryptographyHelper.ToMd5(hashValue));

            Save();
        }

        public static void Save()
        {
            PlayerPrefs.Save();
        }

        public static bool HasKey(string key)
        {
            return PlayerPrefs.HasKey(key);
        }

        public static void Set(string prefName, object value)
        {
            if (value is Enum e)
            {
                object eVal = Convert.ChangeType(e, e.GetTypeCode());
                value = (int)eVal;
            }

            switch (value)
            {
                case int i:
                    PlayerPrefs.SetInt(prefName, i);
                    break;

                case bool b:
                    PlayerPrefs.SetInt(prefName, b ? 1 : 0);
                    break;

                case string s:
                    PlayerPrefs.SetString(prefName, s);
                    break;

                case float f:
                    PlayerPrefs.SetFloat(prefName, f);
                    break;

                case DateTime t:
                    PlayerPrefs.SetString(prefName, t.ToBinary().ToString());
                    break;

                default:
                    Debug.LogError($"Unknown type of prefName {prefName}");
                    return;
            }

            string hashValue = value + HASH_CODE;
            switch (value)
            {
                case bool b1:
                {
                    int intValue = b1 ? 1 : 0;
                    hashValue = intValue + HASH_CODE;
                    break;
                }
                case DateTime t1:
                    hashValue = t1.ToString(CultureInfo.InvariantCulture) + HASH_CODE;
                    break;
            }

            PlayerPrefs.SetString(prefName + "_hs", CryptographyHelper.ToMd5(hashValue));
        }

        public static int GetInt(string prefName, int defaultValue = 0)
        {
            if (!PlayerPrefs.HasKey(prefName))
            {
                return defaultValue;
            }

            int value = PlayerPrefs.GetInt(prefName);
            return (int)CheckHash(prefName, value);
        }

        public static bool GetBool(string prefName, bool defaultValue = false)
        {
            if (!PlayerPrefs.HasKey(prefName))
            {
                return defaultValue;
            }

            int value = GetInt(prefName, defaultValue ? 1 : 0);
            return value != 0;
        }

        public static string GetString(string prefName, string defaultValue = "")
        {
            if (!PlayerPrefs.HasKey(prefName))
            {
                return defaultValue;
            }

            string value = PlayerPrefs.GetString(prefName, string.Empty);
            if (string.IsNullOrEmpty(value))
            {
                return defaultValue;
            }

            return CheckHash(prefName, value).ToString();
        }

        public static float GetFloat(string prefName, float defaultValue = 0)
        {
            if (!PlayerPrefs.HasKey(prefName))
            {
                return defaultValue;
            }

            float value = PlayerPrefs.GetFloat(prefName);
            object checkedValue = CheckHash(prefName, value);
            return checkedValue as float? ?? defaultValue;
        }

        public static DateTime GetDateTime(string prefName, DateTime defaultValue = default)
        {
            string value = PlayerPrefs.GetString(prefName);
            //string dateString = CheckHash(prefName, value).ToString();
            return string.IsNullOrEmpty(value) ? defaultValue : DateTime.FromBinary(Convert.ToInt64(value));
        }

        public static void Delete(string prefName)
        {
            if (PlayerPrefs.HasKey(prefName))
            {
                PlayerPrefs.DeleteKey(prefName);
            }
        }

        private static object CheckHash(string prefName, object value)
        {
            string hashValue = PlayerPrefs.GetString(prefName + "_hs");
            if (hashValue == CryptographyHelper.ToMd5(value + HASH_CODE))
            {
                return value;
            }

            switch (value)
            {
                case int:
                case float:
                    Save(prefName, 0);
                    return 0;

                case string:
                    Save(prefName, "");
                    return "";

                default:
                    return null;
            }
        }


    }
}