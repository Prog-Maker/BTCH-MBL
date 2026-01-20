// ReSharper disable UnusedMember.Global
using System;
using System.Diagnostics.Contracts;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;


/// <summary>
///     ArrayExtensions v.1.1.0 | 01.01.2023
/// </summary>
public static class ArrayExtensions
{
    [Pure]
    public static T[] Add<T>(this T[] array, T arrayElement)
    {
        var list = array.ToList();
        list.Add(arrayElement);
        return list.ToArray();
    }

    [Pure]
    public static T[] Insert<T>(this T[] array, int index, T arrayElement)
    {
        var list = array.ToList();
        list.Insert(index, arrayElement);
        return list.ToArray();
    }

    public static bool Contains<T>(this T[] array, T arrayElement)
    {
        if (array == null || array.Length == 0)
        {
            return false;
        }

        return array.ToList().Contains(arrayElement);
    }

    public static Tuple<float, float, float>[] ToTuple(this Vector3[] array)
    {
        return array.Select(item => new Tuple<float, float, float>(item.x, item.y, item.z)).ToArray();
    }

    public static Vector3[] ToVector3(this Tuple<float, float, float>[] tupleList)
    {
        return tupleList.Select(item => new Vector3(item.Item1, item.Item2, item.Item3)).ToArray();
    }

    public static T[] Shuffle<T>(this T[] sourceArray)
    {
        var shuffledArray = new T[sourceArray.Length];
        sourceArray.CopyTo(shuffledArray, 0);
        int count = shuffledArray.Length;
        int last = count - 1;
        for (int i = 0; i < last; ++i)
        {
            int r = Random.Range(i, count);
            (shuffledArray[i], shuffledArray[r]) = (shuffledArray[r], shuffledArray[i]);
        }

        return shuffledArray;
    }

    public static T GetRandom<T>(this T[] sourceArray)
    {
        return sourceArray.Length == 0 ? default : sourceArray[Random.Range(0, sourceArray.Length)];
    }
}