// ReSharper disable UnusedMember.Global

using System;
using System.Globalization;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;

/// <summary>
///     StringExtensions v.1.0.0 | 01.01.2022
/// </summary>
public static class StringExtensions
{
    private static readonly StringBuilder _stringBuilder = new();

    #region Public Methods

    /// <summary>
    ///     Return currency symbol from string
    /// </summary>
    /// <param name="text"></param>
    /// <returns></returns>
    public static string GetCurrencySymbol(this string text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return string.Empty;
        }

        string output = Regex.Replace(text, @"[\d-]", string.Empty);
        output = output.Replace(",", string.Empty);
        output = output.Replace(".", string.Empty);
        return output;
    }

    /// <summary>
    ///     Returns TRUE if the string is null or empty.
    /// </summary>
    /// <param name="trimSpaces">If TRUE (default) and the string contains only spaces, considers it empty</param>
    public static bool IsNullOrEmpty(this string aStr, bool aTrimSpaces = true)
    {
        if (aStr == null)
        {
            return true;
        }

        return aTrimSpaces
                   ? aStr.Trim().Length == 0
                   : aStr.Length == 0;
    }

    /// <summary>
    ///     Converts a HEX color to a Unity Color and returns it.
    /// </summary>
    /// <param name="hex">
    ///     The HEX color, either with or without the initial #
    ///     (accepts both regular and short format).
    /// </param>
    public static Color HexToColor(this string aHex)
    {
        if (aHex[0] == '#')
        {
            aHex = aHex[1..];
        }

        int len = aHex.Length;
        bool isShortFormat = len < 6;
        if (isShortFormat)
        {
            float r = (HexToInt(aHex[0]) + HexToInt(aHex[0]) * 16f) / 255f;
            float g = (HexToInt(aHex[1]) + HexToInt(aHex[1]) * 16f) / 255f;
            float b = (HexToInt(aHex[2]) + HexToInt(aHex[2]) * 16f) / 255f;
            float a = len == 4 ? (HexToInt(aHex[3]) + HexToInt(aHex[3]) * 16f) / 255f : 1;
            return new Color(r, g, b, a);
        }
        else
        {
            float r = (HexToInt(aHex[1]) + HexToInt(aHex[0]) * 16f) / 255f;
            float g = (HexToInt(aHex[3]) + HexToInt(aHex[2]) * 16f) / 255f;
            float b = (HexToInt(aHex[5]) + HexToInt(aHex[4]) * 16f) / 255f;
            float a = len == 8 ? (HexToInt(aHex[7]) + HexToInt(aHex[6]) * 16f) / 255f : 1;
            return new Color(r, g, b, a);
        }
    }

    /// <summary>
    ///     Nicifies a string, replacing underscores with spaces, and adding a space before Uppercase letters
    ///     (except the first character).
    /// </summary>
    public static string Nicify(this string aStr)
    {
        if (string.IsNullOrEmpty(aStr))
        {
            return "";
        }

        _stringBuilder.Length = 0;
        _stringBuilder.Append(aStr[0].ToString().ToUpper());
        for (int i = 1, n = aStr.Length; i < n; i++)
        {
            char curr = aStr[i];
            char prev = aStr[i - 1];
            if (curr == '_')
            {
                // Replace underscores with spaces
                _stringBuilder.Append(' ');
            }
            else
            {
                // Add spaces before numbers and uppercase letters.
                if (curr != ' ' &&
                    ((char.IsUpper(curr) && prev != ' ' && prev != '_') ||
                     (char.IsNumber(curr) && prev != ' ' && prev != '_' &&
                      !char.IsNumber(prev))))
                {
                    _stringBuilder.Append(' ');
                }

                _stringBuilder.Append(curr);
            }
        }

        return _stringBuilder.ToString();
    }

    /// <summary>
    ///     Converts the string to the given enum value.
    ///     Throws an exception if the string can't be converted.
    ///     If the enum value can't be found, returns the 0 indexed value.
    ///     NOTE: doesn't use try/catch (TryParse) since on some platforms that won't work.
    /// </summary>
    public static T ToEnum<T>(this string aStr, T? aDefaultValue = null) where T : struct, IConvertible
    {
        Type tType = typeof(T);
        if (!tType.IsEnum)
        {
            throw new ArgumentException("T must be of type Enum.");
        }

        if (Enum.IsDefined(tType, aStr))
        {
            return (T)Enum.Parse(tType, aStr);
        }

        if (aDefaultValue == null)
        {
            throw new ArgumentException("Value not found and defaultValue not set.");
        }

        return (T)aDefaultValue;
    }

    /// <summary>
    ///     Converts the given string to a float and returns it.
    ///     Returns <code>defaultValue</code> if the conversion fails or the string is empty.
    /// </summary>
    /// <param name="defaultValue">Default value to return if conversion fails.</param>
    public static float ToFloat(this string aStr, float aDefaultValue = 0)
    {
        if (string.IsNullOrEmpty(aStr))
        {
            return aDefaultValue;
        }

        float.TryParse(aStr, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture.NumberFormat, out float result);
        return result;
    }

    /// <summary>
    ///     If the given string is a directory path, returns its parent
    ///     with or without final slash depending on the original directory format.
    /// </summary>
    public static string Parent(this string aDir)
    {
        if (aDir.Length <= 1)
        {
            return aDir;
        }

        string slashType = aDir.IndexOf("/", StringComparison.Ordinal) == -1 ? "\\" : "/";
        int index = aDir.LastIndexOf(slashType, StringComparison.Ordinal);
        if (index == -1)
        {
            // Not a directory path.
            return aDir;
        }

        if (index != aDir.Length - 1)
        {
            return aDir[..index];
        }

        // Had final slash
        index = aDir.LastIndexOf(slashType, index - 1, StringComparison.Ordinal);
        if (index + 1 >= 0 && index + 1 <= aDir.Length)
        {
            return index == -1 ? aDir : aDir[..(index + 1)];
        }

        // No final slash
        return aDir[..index];
    }

    /// <summary>
    ///     If the string is a directory, returns the directory name,
    ///     if instead it's a file returns its name without extension.
    /// </summary>
    public static string FileOrDirectoryName(this string aPath)
    {
        if (aPath.Length <= 1)
        {
            return aPath;
        }

        int slashIndex = aPath.LastIndexOfAnySlash();
        int dotIndex = aPath.LastIndexOf('.');
        if (dotIndex != -1 && dotIndex > slashIndex)
        {
            // Remove extension if present.
            aPath = aPath.Substring(0, dotIndex);
        }

        if (slashIndex == -1)
        {
            return aPath;
        }

        if (slashIndex == aPath.Length - 1)
        {
            // Remove final slash.
            aPath = aPath.Substring(0, slashIndex);
            slashIndex = aPath.LastIndexOfAnySlash();
            if (slashIndex == -1)
            {
                return aPath;
            }
        }

        return aPath.Substring(slashIndex + 1);
    }

    /// <summary>
    ///     Evaluates the string as a property or field and returns its value.
    /// </summary>
    /// <param name="aObj">
    ///     If NULL considers the string as a static property,
    ///     otherwise uses obj as the starting instance.
    /// </param>
    public static T EvalAsProperty<T>(this string aStr, object aObj = null, bool aLogErrors = false)
    {
        try
        {
            Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
            string[] split = aStr.Split('.');
            if (aObj == null)
            {
                // Static.
                string typeS = split[0];
                for (int i = 1, n = split.Length - 1; i < n; ++i)
                {
                    typeS += '.' + split[i];
                }

                Type t = null;
                for (int i = 0, n = assemblies.Length; i < n; ++i)
                {
                    t = assemblies[i].GetType(typeS);
                    if (t != null)
                    {
                        break;
                    }
                }

                if (t == null)
                {
                    throw new NullReferenceException($"Type {typeS} could not be found in any of the domain assemblies");
                }

                var pInfo = t.GetProperty(split[^1]);
                if (pInfo != null)
                {
                    return (T)pInfo.GetValue(
                        null, BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic,
                        null, null, CultureInfo.InvariantCulture
                    );
                }

                return (T)t.GetField(split[^1]).GetValue(null);
            }

            foreach (string part in split)
            {
                var t = aObj.GetType();
                var pInfo = t.GetProperty(part);
                aObj = pInfo != null ? pInfo.GetValue(aObj, null) : t.GetField(part).GetValue(aObj);
            }

            return (T)aObj;
        }
        catch (Exception aException)
        {
            if (aLogErrors)
            {
                Debug.LogErrorFormat($"EvalAsProperty error ({aException.Message})\n{aException.StackTrace}", "StringExtension");
            }

            return default;
        }
    }

    #endregion Public Methods

    #region Private Methods

    private static int HexToInt(char aHexValue)
    {
        return int.Parse(aHexValue.ToString(), NumberStyles.HexNumber);
    }

    /// <summary>
    ///     Returns the last index of any slash occurrence, either \ or /.
    /// </summary>
    private static int LastIndexOfAnySlash(this string aStr)
    {
        int index = aStr.LastIndexOf('/');
        return index == -1
                   ? aStr.LastIndexOf('\\')
                   : index;
    }

    #endregion Private Methods
}