// ReSharper disable UnusedMember.Global

using UnityEngine;

/// <summary>
///     ArrayEx v.1.1.0 | 01.01.2023
/// </summary>
public static class ArrayEx
{
    public static void Add<T>(ref T[] aSource, T aValue)
    {
        var newArray = new T[aSource.Length + 1];
        for (int i = 0, n = aSource.Length; i < n; i++)
        {
            newArray[i] = aSource[i];
        }

        newArray[^1] = aValue;
        aSource = newArray;
    }

    public static void RemoveAt<T>(ref T[] aSource, int aDelIndex)
    {
        int curIndex = 0;
        var newArray = new T[aSource.Length - 1];
        for (int i = 0, n = aSource.Length; i < n; i++)
        {
            if (i != aDelIndex)
            {
                newArray[curIndex] = aSource[i];
                curIndex++;
            }
        }

        aSource = newArray;
    }

    public static T GetRandom<T>(ref T[] aSource)
    {
        var result = default(T);
        if (aSource.Length > 0)
        {
            result = aSource[Random.Range(0, aSource.Length - 1)];
        }

        return result;
    }

    public static T PopRandom<T>(ref T[] aSource)
    {
        var result = default(T);
        if (aSource.Length <= 0)
        {
            return result;
        }

        int i = Random.Range(0, aSource.Length - 1);
        result = aSource[i];
        RemoveAt(ref aSource, i);
        return result;
    }

    public static T First<T>(ref T[] aSource)
    {
        return aSource.Length > 0 ? aSource[0] : default;
    }

    public static T Last<T>(ref T[] aSource)
    {
        return aSource.Length > 0 ? aSource[^1] : default;
    }

    public static T PopFirst<T>(this T[] aSource)
    {
        var result = default(T);
        if (aSource.Length <= 0)
        {
            return result;
        }

        result = aSource[0];
        RemoveAt(ref aSource, 0);
        return result;
    }

    public static T PopLast<T>(ref T[] aSource)
    {
        var result = default(T);
        if (aSource.Length <= 0)
        {
            return result;
        }

        int i = aSource.Length - 1;
        result = aSource[i];
        RemoveAt(ref aSource, i);

        return result;
    }

    public static T Pop<T>(ref T[] aSource, int aIndex)
    {
        var result = default(T);
        if (aIndex < 0 || aIndex >= aSource.Length)
        {
            return result;
        }

        result = aSource[aIndex];
        RemoveAt(ref aSource, aIndex);
        return result;
    }

    public static T[] Clone<T>(ref T[] aSource)
    {
        var newArray = new T[aSource.Length];
        for (int i = 0, n = aSource.Length; i < n; i++)
        {
            newArray[i] = aSource[i];
        }

        return newArray;
    }
}