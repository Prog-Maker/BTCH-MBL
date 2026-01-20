// ReSharper disable UnusedMember.Global

using System.Globalization;
using UnityEngine;

/// <summary>
///     IntExtensions v.1.0.1 | 08.06.2024
/// </summary>
/// History
/// v.1.0.1 08.06.2024 - Add ToFormattedString
public static class IntExtensions
{
    public static string Round(this int aInt)
    {
        float value = aInt;
        string result;
        string[] valueNames =
        {
            "", "k", "M", "B", "T", "q", "Q", "s", "S", "ae", "af", "ag", "ah", "ai", "aj", "ak", "al", "am", "an", "ao", "ap", "aq", "ar", "as", "at",
            "au", "av", "aw", "ax", "ay", "az", "ba", "bb", "bc", "bd", "be", "bf", "bg", "bh", "bi", "bj", "bk", "bl", "bm", "bn", "bo", "bp", "bq", "br",
            "bs", "bt", "bu", "bv", "bw", "bx", "by", "bz",
        };
        int i;

        for (i = 0; i < valueNames.Length; i++)
        {
            if (value < 900)
            {
                break;
            }

            value = Mathf.Floor(value / 100f) / 10f;
        }

        if (value == Mathf.Floor(value))
        {
            result = value.ToString(CultureInfo.InvariantCulture) + valueNames[i];
        }
        else
        {
            result = value.ToString("F1") + valueNames[i];
        }

        return result;
    }

    public static string Round(this long aLong)
    {
        float value = aLong;
        string result;
        string[] valueNames =
        {
            "", "k", "M", "B", "T", "q", "Q", "s", "S", "ae", "af", "ag", "ah", "ai", "aj", "ak", "al", "am", "an", "ao", "ap", "aq", "ar", "as", "at",
            "au", "av", "aw", "ax", "ay", "az", "ba", "bb", "bc", "bd", "be", "bf", "bg", "bh", "bi", "bj", "bk", "bl", "bm", "bn", "bo", "bp", "bq", "br",
            "bs", "bt", "bu", "bv", "bw", "bx", "by", "bz",
        };
        int i;

        for (i = 0; i < valueNames.Length; i++)
        {
            if (value < 900)
            {
                break;
            }

            value = Mathf.Floor(value / 100f) / 10f;
        }

        if (value == Mathf.Floor(value))
        {
            result = value.ToString(CultureInfo.InvariantCulture) + valueNames[i];
        }
        else
        {
            result = value.ToString("F1") + valueNames[i];
        }

        return result;
    }

    public static string ToFormattedString(this int value)
    {
        return value.ToString("#,##0");
    }

    public static string ToFormattedString(this long value)
    {
        return value.ToString("#,##0");
    }
}