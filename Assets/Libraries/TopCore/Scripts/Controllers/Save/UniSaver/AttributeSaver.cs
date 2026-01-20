#define USE_CUSTOM_PLAYER_PREFS

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace TopCore
{
    /// <summary>
    ///     AttributeSaver v.1.3.1
    ///     Сохраняет свойства класса с аттрибутом в PlayerPrefs
    /// </summary>
    /// History
    /// v.1.3.0 24.03.2024 -  добавлена поддержка сохранения class в json
    /// v.1.3.1 19.07.2024 -  добавлена поддержка сохранения DateTime
    public class AttributeSaver : ISaver
    {
        public void Save(object obj, string keyPrefix)
        {
            var t = obj.GetType();

            var props = t.GetProperties(BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static);
            foreach (var prop in props)
            {
                var attr = (SaveableFieldAttribute)prop.GetCustomAttributes(typeof(SaveableFieldAttribute), true).FirstOrDefault();

                if (attr == null)
                {
                    continue;
                }

                string saveName = attr.key ?? prop.Name;
                string key = $"{keyPrefix}_{saveName}";
                Save(key, prop.PropertyType, prop.GetValue(obj));
            }

            foreach (var field in t.GetFields(BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static))
            {
                var attr = (SaveableFieldAttribute)field.GetCustomAttributes(typeof(SaveableFieldAttribute), true)
                                                        .FirstOrDefault();

                if (attr == null)
                {
                    continue;
                }

                string saveName = attr.key ?? field.Name;
                string key = $"{keyPrefix}_{saveName}";
                Save(key, field.FieldType, field.GetValue(obj));
#if USE_CUSTOM_PLAYER_PREFS
                SecurePlayerPrefs.Save();
#else
                PlayerPrefs.Save();
#endif
            }
        }

        public void Load(object obj, string keyPrefix)
        {
            //Debug.Log($"AttributeSaver: Load keyPrefix = {keyPrefix}");
            var t = obj.GetType();

            var props = t.GetProperties(BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static);
            foreach (var prop in props)
            {
                var attr = (SaveableFieldAttribute)prop.GetCustomAttributes(typeof(SaveableFieldAttribute), true).FirstOrDefault();

                if (attr == null)
                {
                    continue;
                }

                string saveName = attr.key ?? prop.Name;
                string key = $"{keyPrefix}_{saveName}";
                Load(key, prop, prop.PropertyType, obj);
            }

            foreach (var field in t.GetFields(BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static))
            {
                var attr = (SaveableFieldAttribute)field.GetCustomAttributes(typeof(SaveableFieldAttribute), true)
                                                        .FirstOrDefault();

                if (attr == null)
                {
                    continue;
                }

                var f = t.GetField(field.Name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static);
                if (f == null)
                {
                    continue;
                }

                string saveName = attr.key ?? field.Name;
                string key = $"{keyPrefix}_{saveName}";

                Load(key, field, f.FieldType, obj);
            }
        }

        public bool Contains(object obj, string keyPrefix)
        {
            var t = obj.GetType();
            foreach (var field in t.GetFields(BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static))
            {
                var attr = (SaveableFieldAttribute)field.GetCustomAttributes(typeof(SaveableFieldAttribute), true)
                                                        .FirstOrDefault();

                if (attr == null)
                {
                    continue;
                }

                var f = t.GetField(field.Name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static);
                if (f == null)
                {
                    continue;
                }

                string key = $"{keyPrefix}_{attr.key}";
#if USE_CUSTOM_PLAYER_PREFS
                if (PlayerPrefsHelper.HasKey(key))
                {
                    return true;
                }
#else
                if (PlayerPrefs.HasKey(key))
                {
                    return true;
                }
#endif
            }

            return false;
        }

        #region Private Methods

        private void Save(string key, Type fieldType, object value)
        {
            // Support of class to json.
            // ---------------
            if (fieldType.IsClass &&
                fieldType != typeof(string) && // У стринг тоже IsClass = true
                fieldType != typeof(List<int>) && // У List тоже IsClass = true
                fieldType != typeof(List<string>) && // У List тоже IsClass = true
                fieldType != typeof(string[]) && // У [] тоже IsClass = true
                fieldType != typeof(float[])) // У [] тоже IsClass = true
            {
                string jsonString = JsonUtility.ToJson(value);
                //Debug.Log($"jsonString = {jsonString}");

                SetString(key, jsonString);
            }

            // Support of string.
            // ---------------
            if (fieldType == typeof(string))
            {
                SetString(key, (string)value);
            }

            // Support of int.
            // ---------------
            else if (fieldType == typeof(int))
            {
                SetInt(key, (int)value);
                //Debug.Log($"SaveableScriptable Save: key = {key} value = {value}");
            }

            // Support of long.
            // ---------------
            else if (fieldType == typeof(long))
            {
                SetString(key, value.ToString());
                //Debug.Log($"SaveableScriptable Save: key = {key} value = {value}");
            }
            // Support of float.
            // -----------------
            else if (fieldType == typeof(float))
            {
                SetFloat(key, (float)value);
            }

            // Support of bool.
            // ----------------
            else if (fieldType == typeof(bool))
            {
                SetInt(key, (bool)value ? 1 : 0);
            }

            // Support of Vector2.
            // -------------------
            else if (fieldType == typeof(Vector2))
            {
                SetString(key, SaverUtils.Vec2ToStr((Vector2)value));
            }

            // Support of Vector3.
            // -------------------
            else if (fieldType == typeof(Vector3))
            {
                SetString(key, SaverUtils.Vec3ToStr((Vector3)value));
            }

            // Support of Quaternion.
            // ----------------------
            else if (fieldType == typeof(Quaternion))
            {
                SetString(key, SaverUtils.QuaternionToStr((Quaternion)value));
            }

            // Support of Color.
            // -----------------
            else if (fieldType == typeof(Color))
            {
                SetString(key, ((Color)value).ToHex());
            }

            // Support of Enum.
            // ----------------
            else if (fieldType.BaseType == typeof(Enum))
            {
                SetString(key, ((Enum)value).ToString());
            }

            // Support of List<string>.
            // --------------------
            else if (fieldType == typeof(List<string>))
            {
                string val = string.Join("|", (List<string>)value);
                SetString(key, val);
            }

            // Support of List<int>.
            // --------------------
            else if (fieldType == typeof(List<int>))
            {
                var values = (List<int>)value;
                if (values != null)
                {
                    SetString(key, string.Join(" ", values));
                }
            }

            // Support of Dictionary<string, int>.
            // --------------------
            else if (fieldType == typeof(Dictionary<string, int>))
            {
                string val = string.Join("|", ((Dictionary<string, int>)value).Select(x => x.Key + "=" + x.Value));
                SetString(key, val);
            }

            // Support of string[].
            // --------------------
            else if (fieldType == typeof(string[]))
            {
                SetString(key, string.Join("|", (string[])value));
            }
            // Support of int[].
            // -----------------
            else if (fieldType == typeof(int[]))
            {
                int[] values = (int[])value;
                if (values != null)
                {
                    SetString(key, string.Join(" ", values));
                }
            }

            // Support of float[].
            // -------------------
            else if (fieldType == typeof(float[]))
            {
                float[] values = (float[])value;
                if (values != null)
                {
                    SetString(key, string.Join(" ", values));
                }
            }

            // Support of enum.
            // ---------------
            else if (fieldType.IsEnum)
            {
                SetInt(key, (int)value);
                //Debug.Log($"SaveableScriptable Save: key = {key} value = {value}");
            }

            // Support of DateTime.
            // ---------------
            else if (fieldType == typeof(DateTime))
            {
                SetString(key, ((DateTime)value).ToString("o"));
                //Debug.Log($"SaveableScriptable Save: key = {key} value = {value}");
            }
        }

        private void Load(string key, MemberInfo memberInfo, Type fieldType, object obj)
        {
            // Support of class to json.
            // ---------------
            if (fieldType.IsClass &&
                fieldType != typeof(string) && // У стринг тоже IsClass = true
                fieldType != typeof(List<int>) && // У List тоже IsClass = true
                fieldType != typeof(List<string>) && // У List тоже IsClass = true
                fieldType != typeof(string[]) && // У [] тоже IsClass = true
                fieldType != typeof(float[])) // У [] тоже IsClass = true
            {
                switch (memberInfo)
                {
                    case FieldInfo field:
                        string jsonStringField = GetString(key, JsonUtility.ToJson(field.GetValue(obj)));
                        object loadedClassField = JsonUtility.FromJson(jsonStringField, fieldType);
                        field.SetValue(obj, loadedClassField);
                        break;

                    case PropertyInfo prop:
                        string jsonStringProp = GetString(key, JsonUtility.ToJson(prop.GetValue(obj)));
                        object loadedClassProp = JsonUtility.FromJson(jsonStringProp, fieldType);
                        prop.SetValue(obj, loadedClassProp);
                        break;
                }
            }

            // Support of string.
            // ------------------
            if (fieldType == typeof(string))
            {
                switch (memberInfo)
                {
                    case FieldInfo field:
                        field.SetValue(obj, GetString(key, (string)field.GetValue(obj)));
                        break;

                    case PropertyInfo prop:
                        prop.SetValue(obj, GetString(key, (string)prop.GetValue(obj)));
                        break;
                }
            }

            // Support of int.
            // ---------------
            else if (fieldType == typeof(int))
            {
                switch (memberInfo)
                {
                    case FieldInfo field:
                        field.SetValue(obj, GetInt(key, (int)field.GetValue(obj)));
                        break;

                    case PropertyInfo prop:
                        prop.SetValue(obj, GetInt(key, (int)prop.GetValue(obj)));
                        break;
                }
                //Debug.Log($"SaveableScriptable Load: key = {key} value = {field.GetValue(obj)}");
            }

            // Support of long.
            // ---------------
            else if (fieldType == typeof(long))
            {
                switch (memberInfo)
                {
                    case FieldInfo field:
                        field.SetValue(obj, long.Parse(GetString(key, field.GetValue(obj).ToString())));
                        break;

                    case PropertyInfo prop:
                        prop.SetValue(obj, long.Parse(GetString(key, prop.GetValue(obj).ToString())));
                        break;
                }
                //Debug.Log($"SaveableScriptable Load: key = {key} value = {field.GetValue(obj)}");
            }

            // Support of float.
            // -----------------
            else if (fieldType == typeof(float))
            {
                switch (memberInfo)
                {
                    case FieldInfo field:
                        field.SetValue(obj, GetFloat(key, (float)field.GetValue(obj)));
                        break;

                    case PropertyInfo prop:
                        prop.SetValue(obj, GetFloat(key, (float)prop.GetValue(obj)));
                        break;
                }
            }

            // Support of bool.
            // ----------------
            else if (fieldType == typeof(bool))
            {
                switch (memberInfo)
                {
                    case FieldInfo field:
                        field.SetValue(obj, GetInt(key, (bool)field.GetValue(obj) ? 1 : 0) > 0);
                        break;

                    case PropertyInfo prop:
                        prop.SetValue(obj, GetInt(key, (bool)prop.GetValue(obj) ? 1 : 0) > 0);
                        break;
                }
            }

            // Support of Vector2.
            // -------------------
            else if (fieldType == typeof(Vector2))
            {
                switch (memberInfo)
                {
                    case FieldInfo field:
                        field.SetValue(obj, SaverUtils.StrToVec2(GetString(key, SaverUtils.Vec2ToStr((Vector2)field.GetValue(obj)))));
                        break;

                    case PropertyInfo prop:
                        prop.SetValue(obj, SaverUtils.StrToVec2(GetString(key, SaverUtils.Vec2ToStr((Vector2)prop.GetValue(obj)))));
                        break;
                }
            }

            // Support Vector3.
            // ----------------
            else if (fieldType == typeof(Vector3))
            {
                switch (memberInfo)
                {
                    case FieldInfo field:
                        field.SetValue(obj, SaverUtils.StrToVec3(GetString(key, SaverUtils.Vec3ToStr((Vector3)field.GetValue(obj)))));
                        break;

                    case PropertyInfo prop:
                        prop.SetValue(obj, SaverUtils.StrToVec3(GetString(key, SaverUtils.Vec3ToStr((Vector3)prop.GetValue(obj)))));
                        break;
                }
            }

            // Support of Quaternion.
            // ----------------------
            else if (fieldType == typeof(Quaternion))
            {
                switch (memberInfo)
                {
                    case FieldInfo field:
                        field.SetValue(obj, SaverUtils.StrToQuaternion(GetString(key, SaverUtils.QuaternionToStr((Quaternion)field.GetValue(obj)))));
                        break;

                    case PropertyInfo prop:
                        prop.SetValue(obj, SaverUtils.StrToQuaternion(GetString(key, SaverUtils.QuaternionToStr((Quaternion)prop.GetValue(obj)))));
                        break;
                }
            }

            // Support of Color.
            // -----------------
            else if (fieldType == typeof(Color))
            {
                switch (memberInfo)
                {
                    case FieldInfo field:
                        field.SetValue(obj, GetString(key, ((Color)field.GetValue(obj)).ToHex()).ToColor());
                        break;

                    case PropertyInfo prop:
                        prop.SetValue(obj, GetString(key, ((Color)prop.GetValue(obj)).ToHex()).ToColor());
                        break;
                }
            }

            // Support of enum.
            // ----------------
            else if (fieldType.BaseType == typeof(Enum))
            {
                switch (memberInfo)
                {
                    case FieldInfo field:
                        try
                        {
                            string eStr = GetString(key, ((Enum)field.GetValue(obj)).ToString());
                            field.SetValue(obj, Enum.Parse(fieldType, eStr));
                        }
                        catch (Exception)
                        {
                            // ignored
                        }

                        break;

                    case PropertyInfo prop:
                        try
                        {
                            string eStr = GetString(key, ((Enum)prop.GetValue(obj)).ToString());
                            prop.SetValue(obj, Enum.Parse(fieldType, eStr));
                        }
                        catch (Exception)
                        {
                            // ignored
                        }

                        break;
                }
            }
            // Support of List<string>.
            else if (fieldType == typeof(List<string>))
            {
                switch (memberInfo)
                {
                    case FieldInfo field:
                        var defaultValues = (List<string>)field.GetValue(obj);
                        string value = GetString(key, string.Join(" ", defaultValues));
                        field.SetValue(obj, value == string.Empty ? new List<string>() : value.Split('|').ToList());
                        break;

                    case PropertyInfo prop:
                        var defaultValues2 = (List<string>)prop.GetValue(obj);
                        string value2 = GetString(key, string.Join(" ", defaultValues2));
                        prop.SetValue(obj, value2 == string.Empty ? new List<string>() : value2.Split('|').ToList());
                        break;
                }
            }

            // Support of List<int>.
            else if (fieldType == typeof(List<int>))
            {
                switch (memberInfo)
                {
                    case FieldInfo field:
                        var defaultValues = (List<int>)field.GetValue(obj);

                        string value1 = GetString(key, defaultValues == null ? null : string.Join(" ", defaultValues));

                        switch (value1)
                        {
                            case null:
                                return;

                            case "":
                                field.SetValue(obj, new List<int>());
                                break;

                            default:
                            {
                                string[] strValues = value1.Split(' ');
                                var intValues = new List<int>();
                                for (int i = 0, n = strValues.Length; i < n; i++)
                                {
                                    intValues.Add(int.TryParse(strValues[i], out int v) ? v : 0);
                                }

                                field.SetValue(obj, intValues);
                                break;
                            }
                        }

                        break;

                    case PropertyInfo prop:
                        var defaultValues2 = (List<int>)prop.GetValue(obj);

                        string value2 = GetString(key, defaultValues2 == null ? null : string.Join(" ", defaultValues2));

                        switch (value2)
                        {
                            case null:
                                return;

                            case "":
                                prop.SetValue(obj, new List<int>());
                                break;

                            default:
                            {
                                string[] strValues = value2.Split(' ');
                                var intValues = new List<int>();
                                for (int i = 0, n = strValues.Length; i < n; i++)
                                {
                                    intValues.Add(int.TryParse(strValues[i], out int v) ? v : 0);
                                }

                                prop.SetValue(obj, intValues);
                                break;
                            }
                        }

                        break;
                }
            }

            // Support of Dictionary<string, int>.
            // --------------------
            else if (fieldType == typeof(Dictionary<string, int>))
            {
                switch (memberInfo)
                {
                    case FieldInfo field:
                        var defaultValues = (Dictionary<string, int>)field.GetValue(obj);
                        string value = GetString(key, string.Join(" ", defaultValues));
                        if (value == string.Empty)
                        {
                            field.SetValue(obj, new Dictionary<string, int>());
                        }
                        else
                        {
                            var dict = value.Split('|').ToDictionary(x => x.Split('=')[0], x => int.Parse(x.Split('=')[1]));
                            field.SetValue(obj, dict);
                        }

                        break;

                    case PropertyInfo prop:
                        var defaultValues2 = (Dictionary<string, int>)prop.GetValue(obj);
                        string value2 = GetString(key, string.Join(" ", defaultValues2));
                        if (value2 == string.Empty)
                        {
                            prop.SetValue(obj, new Dictionary<string, int>());
                        }
                        else
                        {
                            var dict = value2.Split('|').ToDictionary(x => x.Split('=')[0], x => int.Parse(x.Split('=')[1]));
                            prop.SetValue(obj, dict);
                        }

                        break;
                }
            }

            // Support of string[].
            // --------------------
            else if (fieldType == typeof(string[]))
            {
                switch (memberInfo)
                {
                    case FieldInfo field:
                        string value = GetString(key, string.Join(" ", string.Empty));
                        field.SetValue(obj, value == string.Empty ? Array.Empty<string>() : value.Split('|'));
                        break;

                    case PropertyInfo prop:
                        string value2 = GetString(key, string.Join(" ", string.Empty));
                        prop.SetValue(obj, value2 == string.Empty ? Array.Empty<string>() : value2.Split('|'));
                        break;
                }
            }

            // Support of int[].
            // -----------------
            else if (fieldType == typeof(int[])) // int[]
            {
                switch (memberInfo)
                {
                    case FieldInfo field:
                        int[] defaultValues = (int[])field.GetValue(obj);

                        string value = GetString(key, defaultValues == null ? null : string.Join(" ", defaultValues));

                        switch (value)
                        {
                            case null:
                                return;
                            // Parse read value.
                            case "":
                                field.SetValue(obj, Array.Empty<int>());
                                break;

                            default:
                            {
                                string[] strValues = value.Split(' ');
                                int[] intValues = new int[strValues.Length];
                                for (int i = 0, n = strValues.Length; i < n; i++)
                                {
                                    intValues[i] = int.TryParse(strValues[i], out int v) ? v : 0;
                                }

                                field.SetValue(obj, intValues);
                                break;
                            }
                        }

                        break;

                    case PropertyInfo prop:
                        int[] defaultValues2 = (int[])prop.GetValue(obj);

                        string value2 = GetString(key, defaultValues2 == null ? null : string.Join(" ", defaultValues2));

                        switch (value2)
                        {
                            case null:
                                return;
                            // Parse read value.
                            case "":
                                prop.SetValue(obj, Array.Empty<int>());
                                break;

                            default:
                            {
                                string[] strValues = value2.Split(' ');
                                int[] intValues = new int[strValues.Length];
                                for (int i = 0, n = strValues.Length; i < n; i++)
                                {
                                    intValues[i] = int.TryParse(strValues[i], out int v) ? v : 0;
                                }

                                prop.SetValue(obj, intValues);
                                break;
                            }
                        }

                        break;
                }
            }

            // Support of float[].
            // -------------------
            else if (fieldType == typeof(float[]))
            {
                switch (memberInfo)
                {
                    case FieldInfo field:
                        float[] defaultValues = (float[])field.GetValue(obj) ?? Array.Empty<float>();
                        string value = GetString(key, string.Join(" ", defaultValues));

                        // Parse read value.
                        string[] strValues = value.Split(' ');
                        float[] floatValues = new float[strValues.Length];
                        for (int i = 0, n = strValues.Length; i < n; i++)
                        {
                            floatValues[i] = SaverUtils.ParseFloat(strValues[i]);
                        }

                        field.SetValue(obj, floatValues);
                        break;

                    case PropertyInfo prop:
                        float[] defaultValues2 = (float[])prop.GetValue(obj);
                        string value2 = GetString(key, string.Join(" ", defaultValues2));

                        // Parse read value.
                        string[] strValues2 = value2.Split(' ');
                        float[] floatValues2 = new float[strValues2.Length];
                        for (int i = 0, n = strValues2.Length; i < n; i++)
                        {
                            floatValues2[i] = SaverUtils.ParseFloat(strValues2[i]);
                        }

                        prop.SetValue(obj, floatValues2);
                        break;
                }
            }
            else if (fieldType == typeof(DateTime))
            {
                switch (memberInfo)
                {
                    case FieldInfo field:
                        var defaultValueField = DateTime.MinValue;
                        string dateTimeStringField = GetString(key, defaultValueField.ToString("o"));
                        var savedDateTimeField = DateTime.Parse(dateTimeStringField, null, DateTimeStyles.RoundtripKind);
                        field.SetValue(obj, savedDateTimeField);
                        break;

                    case PropertyInfo prop:
                        var defaultValueProp = DateTime.MinValue;
                        string dateTimeStringProp = GetString(key, defaultValueProp.ToString("o"));
                        var savedDateTimeProp = DateTime.Parse(dateTimeStringProp, null, DateTimeStyles.RoundtripKind);
                        prop.SetValue(obj, savedDateTimeProp);
                        break;
                }
            }
        }

        private void SetString(string key, string data)
        {
#if USE_CUSTOM_PLAYER_PREFS
            SecurePlayerPrefs.SetString(key, data);
#else
            PlayerPrefs.SetString(key, data);
#endif
        }

        private void SetInt(string key, int data)
        {
#if USE_CUSTOM_PLAYER_PREFS
            SecurePlayerPrefs.SetInt(key, data);
#else
            PlayerPrefs.SetInt(key, data);
#endif
        }

        private void SetFloat(string key, float data)
        {
#if USE_CUSTOM_PLAYER_PREFS
            SecurePlayerPrefs.SetFloat(key, data);
#else
            PlayerPrefs.SetFloat(key, data);
#endif
        }

        private string GetString(string key, string defaultValue)
        {
#if USE_CUSTOM_PLAYER_PREFS
            return SecurePlayerPrefs.GetString(key, defaultValue);
#else
            return PlayerPrefs.GetString(key, defaultValue);
#endif
        }

        private int GetInt(string key, int defaultValue)
        {
#if USE_CUSTOM_PLAYER_PREFS
            return SecurePlayerPrefs.GetInt(key, defaultValue);
#else
            return PlayerPrefs.GetInt(key, defaultValue);
#endif
        }

        private float GetFloat(string key, float defaultValue)
        {
#if USE_CUSTOM_PLAYER_PREFS
            return SecurePlayerPrefs.GetFloat(key, defaultValue);
#else
            return PlayerPrefs.GetFloat(key, defaultValue);
#endif
        }

        #endregion Private Methods
    }
}