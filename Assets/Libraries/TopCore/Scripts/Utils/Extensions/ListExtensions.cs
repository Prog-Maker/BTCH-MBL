// ReSharper disable UnusedMember.Global

using System.Collections.Generic;
using UnityEngine;

/// <summary>
///     ListExtensions v.1.0.0 | 01.01.2022
/// </summary>
public static class ListExtensions
{
    public static T GetRandom<T>(this List<T> aSource)
    {
        return aSource.Count > 0
                   ? aSource[Random.Range(0, aSource.Count)]
                   : default;
    }

    public static T PopRandom<T>(this List<T> aSource)
    {
        var result = default(T);
        if (aSource.Count <= 0)
        {
            return result;
        }

        int i = Random.Range(0, aSource.Count);
        result = aSource[i];
        aSource.RemoveAt(i);
        return result;
    }

    public static T First<T>(this List<T> aSource)
    {
        return aSource.Count > 0 ? aSource[0] : default;
    }

    public static T Last<T>(this List<T> aSource)
    {
        return aSource.Count > 0 ? aSource[^1] : default;
    }

    public static T PopFirst<T>(this List<T> aSource)
    {
        var result = default(T);
        if (aSource.Count <= 0)
        {
            return result;
        }

        result = aSource[0];
        aSource.RemoveAt(0);
        return result;
    }

    public static T PopLast<T>(this List<T> aSource)
    {
        var result = default(T);
        if (aSource.Count <= 0)
        {
            return result;
        }

        int i = aSource.Count - 1;
        result = aSource[i];
        aSource.RemoveAt(i);
        return result;
    }

    public static T Pop<T>(this IList<T> aSource, int aIndex)
    {
        T result = default(T);
        if (aIndex >= 0 && aIndex < aSource.Count)
        {
            result = aSource[aIndex];
            aSource.RemoveAt(aIndex);
        }

        return result;
    }

    public static List<T> Clone<T>(this List<T> aSource)
    {
        return new List<T>(aSource);
    }

    public static void Swap<T>(this List<T> aList, int aIndexA, int aIndexB)
    {
        if (aIndexA < 0 || aIndexB < 0 ||
            aIndexA == aIndexB ||
            aIndexA >= aList.Count || aIndexB >= aList.Count)
        {
            return;
        }

        (aList[aIndexA], aList[aIndexB]) = (aList[aIndexB], aList[aIndexA]);
    }

    /// <summary>
    ///     Shuffles the element order of the specified list.
    /// </summary>
    public static void Shuffle<T>(this IList<T> ts)
    {
        int count = ts.Count;
        int last = count - 1;
        for (int i = 0; i < last; ++i)
        {
            int r = Random.Range(i, count);
            (ts[i], ts[r]) = (ts[r], ts[i]);
        }
    }
}