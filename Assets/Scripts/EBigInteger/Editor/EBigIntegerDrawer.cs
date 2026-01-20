using System;
using System.IO;
using System.Numerics;
using System.Security.Cryptography;
using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(EBigInteger))]
public class EBigIntegerDrawer : PropertyDrawer
{
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        EditorGUI.BeginProperty(position, label, property);

        // Устанавливаем начальное значение для showMixedValue
        EditorGUI.showMixedValue = property.hasMultipleDifferentValues;

        position = EditorGUI.PrefixLabel(position, GUIUtility.GetControlID(FocusType.Passive), label);
        var valueRect = new Rect(position.x, position.y, position.width, position.height);

        var encryptedValueProp = property.FindPropertyRelative("_value");
        byte[] encryptedValue = encryptedValueProp?.arraySize > 0 ? GetByteArrayValue(encryptedValueProp) : null;

        var decryptedValue = encryptedValue == null ? BigInteger.Zero : Decrypt(encryptedValue);

        string stringValue = decryptedValue.ToString();
        EditorGUI.BeginChangeCheck();
        stringValue = EditorGUI.TextField(valueRect, stringValue);
        try
        {
            if (EditorGUI.EndChangeCheck())
            {
                var result = ParseBigInteger(stringValue);
                byte[] newEncryptedValue = Encrypt(result);
                SetByteArrayValue(encryptedValueProp, newEncryptedValue);
            }
        }
        catch (FormatException)
        {
            Debug.LogWarning("Invalid BigInteger format");
        }

        EditorGUI.EndProperty();
    }

    private BigInteger ParseBigInteger(string value)
    {
        if (!value.Contains("e") && !value.Contains("E"))
        {
            return BigInteger.Parse(value);
        }

        string[] parts = value.Split('e', 'E');
        if (parts.Length != 2 || parts[1] == string.Empty)
        {
            return BigInteger.Parse(parts[0]);
        }

        var significand = BigInteger.Parse(parts[0]);
        int exponent = int.Parse(parts[1]);

        return significand * BigInteger.Pow(10, exponent);
    }

    private byte[] GetByteArrayValue(SerializedProperty byteArrayProp)
    {
        byte[] byteArray = new byte[byteArrayProp.arraySize];
        for (int i = 0; i < byteArray.Length; i++)
        {
            byteArray[i] = (byte)byteArrayProp.GetArrayElementAtIndex(i).intValue;
        }

        return byteArray;
    }

    private void SetByteArrayValue(SerializedProperty byteArrayProp, byte[] newValue)
    {
        byteArrayProp.arraySize = newValue.Length;
        for (int i = 0; i < newValue.Length; i++)
        {
            byteArrayProp.GetArrayElementAtIndex(i).intValue = newValue[i];
        }
    }

    private BigInteger Decrypt(byte[] encryptedValue)
    {
        using var aes = Aes.Create();
        aes.Key = EBigInteger.Key;
        aes.IV = EBigInteger.Iv;

        using var memoryStream = new MemoryStream(encryptedValue);
        using var cryptoStream = new CryptoStream(memoryStream, aes.CreateDecryptor(), CryptoStreamMode.Read);
        using var decryptedStream = new MemoryStream();

        byte[] buffer = new byte[encryptedValue.Length];

        int bytesRead;
        while ((bytesRead = cryptoStream.Read(buffer, 0, buffer.Length)) > 0)
        {
            decryptedStream.Write(buffer, 0, bytesRead);
        }

        byte[] decryptedBytes = decryptedStream.ToArray();

        return new BigInteger(decryptedBytes);
    }

    private byte[] Encrypt(BigInteger value)
    {
        using var aes = Aes.Create();
        aes.Key = EBigInteger.Key;
        aes.IV = EBigInteger.Iv;

        using var memoryStream = new MemoryStream();
        using (var cryptoStream = new CryptoStream(memoryStream, aes.CreateEncryptor(), CryptoStreamMode.Write))
        {
            byte[] data = value.ToByteArray();
            cryptoStream.Write(data, 0, data.Length);
        }

        return memoryStream.ToArray();
    }
}