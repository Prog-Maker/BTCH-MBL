using TopCore;

public static class RemoteUtils
{
    public static bool Assert(AbTestId key, string value)
    {
        return RemoteConfig.GetConfig(key).Equals(value);
    }

    /// <summary>
    /// Return remote value or -1
    /// </summary>
    /// <param name="key"></param>
    /// <returns></returns>
    public static int GetInt(AbTestId key)
    {
        string remoteValue = RemoteConfig.GetConfig(key);

        bool success = int.TryParse(remoteValue, out var result);

        return success ? result : -1;
    }
}