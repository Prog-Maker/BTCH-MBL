using System;
using System.Security.Cryptography;
using System.Text;
#if UNITY_EDITOR

#endif

public static class CryptographyHelper
{
    public static string Sha1Sum2(string str)
    {
        var encoding = new ASCIIEncoding();
        byte[] bytes = encoding.GetBytes(str);
        var sha = new SHA1CryptoServiceProvider();
        return BitConverter.ToString(sha.ComputeHash(bytes));
    }

    public static string ToSha256(string str)
    {
        var crypt = new SHA256Managed();
        var hash = new StringBuilder();
        byte[] crypto = crypt.ComputeHash(Encoding.UTF8.GetBytes(str), 0, Encoding.UTF8.GetByteCount(str));
        foreach (byte bit in crypto)
        {
            hash.Append(bit.ToString("x2"));
        }

        return hash.ToString().ToLower();
    }

    public static string ToMd5(string str)
    {
        var encoding = new ASCIIEncoding();
        byte[] bytes = encoding.GetBytes(str);
        var sha = new MD5CryptoServiceProvider();
        return BitConverter.ToString(sha.ComputeHash(bytes));
    }
}