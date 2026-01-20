// ReSharper disable UnusedMember.Global

using System;

/// <summary>
///     EnumExtensions v.1.0.0 | 01.01.2022
/// </summary>
public static class EnumExtensions
{
    public static T Next<T>(this T src) where T : struct
    {
        if (!typeof(T).IsEnum)
        {
            throw new ArgumentException($"Argument {typeof(T).FullName} is not an Enum");
        }

        var arr = (T[]) Enum.GetValues(src.GetType());
        int j = Array.IndexOf(arr, src) + 1;
        return arr.Length == j ? arr[0] : arr[j];
    }
}