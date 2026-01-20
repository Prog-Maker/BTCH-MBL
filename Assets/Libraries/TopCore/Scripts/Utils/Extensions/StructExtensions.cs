/// <summary>
///     StructExtensions v.1.0.0 | 01.01.2022
/// </summary>

public static class StructExtensions
{
    public static bool IsNull<T>(this T source) where T : struct
    {
        return source.Equals(default(T));
    }
}