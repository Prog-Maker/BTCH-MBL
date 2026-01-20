using System;
using System.Globalization;
using System.IO;
using System.Numerics;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

[Serializable]
public class EBigInteger : IComparable<EBigInteger>
{
    private const string KEY_STRING = "my_secret_key";
    private const string IV_STRING = "my_secret_iv";

    public BigInteger value { get => Decrypt(); set => SetValue(value); }

    [SerializeField]
    private byte[] _value; //Encrypted Value
    public static readonly byte[] Key = ConvertToKey(KEY_STRING);
    public static readonly byte[] Iv = ConvertToKey(IV_STRING);

    static EBigInteger() { }

    public EBigInteger(BigInteger value)
    {
        SetValue(value);
    }

    public EBigInteger(string value)
    {
        string[] parts = value.Split('e');
        if (parts.Length != 2)
        {
            SetValue(BigInteger.Parse(value));
        }
        else
        {
            ParseScientificNotation(value);
        }
    }

    public EBigInteger(byte[] value)
    {
        SetValue(new BigInteger(value));
    }

    #region Private Methods

    private void SetValue(BigInteger aValue)
    {
        _value = Encrypt(aValue);
    }

    private BigInteger Decrypt()
    {
        if (_value == null)
        {
            _value = Array.Empty<byte>();
        }

        if (_value.Length == 0)
        {
            return BigInteger.Zero;
        }

        using var aes = Aes.Create();
        aes.Key = Key;
        aes.IV = Iv;

        using var memoryStream = new MemoryStream(_value);
        using var cryptoStream = new CryptoStream(memoryStream, aes.CreateDecryptor(), CryptoStreamMode.Read);
        byte[] data = new byte[_value.Length];
        int bytesRead = cryptoStream.Read(data, 0, data.Length);
        Array.Resize(ref data, bytesRead);
        return new BigInteger(data);
    }

    private byte[] Encrypt(BigInteger aValue)
    {
        using var aes = Aes.Create();
        aes.Key = Key;
        aes.IV = Iv;

        using var memoryStream = new MemoryStream();
        using (var cryptoStream = new CryptoStream(memoryStream, aes.CreateEncryptor(), CryptoStreamMode.Write))
        {
            byte[] data = aValue.ToByteArray();
            cryptoStream.Write(data, 0, data.Length);
        }

        return memoryStream.ToArray();
    }

    private static byte[] ConvertToKey(string value)
    {
        byte[] myKey = Encoding.UTF8.GetBytes(value);
        if (myKey.Length != 16)
        {
            Array.Resize(ref myKey, 16);
        }

        return myKey;
    }

    public static EBigInteger ParseScientificNotation(string input)
    {
        // Разделяем строку на две части: мантиссу и экспоненту
        string[] parts = input.Split('e');
        if (parts.Length != 2)
        {
            throw new FormatException("Invalid scientific notation format.");
        }

        // Парсим мантиссу
        EBigInteger mantissa = BigInteger.Parse(parts[0]);

        // Парсим экспоненту
        int exponent = int.Parse(parts[1]);

        // Возводим 10 в степень экспоненты
        EBigInteger multiplier = BigInteger.Pow(10, Math.Abs(exponent));

        // Если экспонента отрицательная, нужно разделить мантиссу на 10^|exponent|
        if (exponent < 0)
        {
            return mantissa / multiplier;
        }

        // В случае положительной экспоненты просто умножаем
        return mantissa * multiplier;
    }

    #endregion Private Methods

    #region BigInteger Overload Operatoras

    public static EBigInteger operator +(EBigInteger a, EBigInteger b)
    {
        return new EBigInteger(a.value + b.value);
    }

    public static EBigInteger operator -(EBigInteger a, EBigInteger b)
    {
        return new EBigInteger(a.value - b.value);
    }

    public static EBigInteger operator -(EBigInteger a)
    {
        return new EBigInteger(-a.value);
    }

    public static EBigInteger operator *(EBigInteger a, EBigInteger b)
    {
        return new EBigInteger(a.value * b.value);
    }

    public static EBigInteger operator *(EBigInteger a, int b)
    {
        return new EBigInteger(a.value * b);
    }

    public static EBigInteger operator *(EBigInteger a, float b)
    {
        // Преобразование float в строку
        string multiplierStr = b.ToString(CultureInfo.InvariantCulture);

        // Разделение на целую и дробную часть
        string[] parts = multiplierStr.Split('.');

        // Учитываем количество знаков после запятой
        int decimalPlaces = parts.Length > 1 ? parts[1].Length : 0;

        // Преобразование строки в BigInteger
        BigInteger multiplierBigInt;
        multiplierBigInt = decimalPlaces > 0 ? BigInteger.Parse(parts[0] + parts[1]) : BigInteger.Parse(parts[0]);

        // Умножение BigInteger на преобразованное значение
        var resultBigInt = a.value * multiplierBigInt;

        // Разделение результата на 10^decimalPlaces
        var divisor = BigInteger.Pow(10, decimalPlaces);
        var finalResult = resultBigInt / divisor;

        return finalResult;
    }

    public static EBigInteger operator /(EBigInteger a, EBigInteger b)
    {
        return new EBigInteger(a.value / b.value);
    }

    public static bool operator >(EBigInteger a, EBigInteger b)
    {
        return a.value > b.value;
    }

    public static bool operator <(EBigInteger a, EBigInteger b)
    {
        return a.value < b.value;
    }

    public static bool operator >=(EBigInteger a, EBigInteger b)
    {
        return a.value >= b.value;
    }

    public static bool operator <=(EBigInteger a, EBigInteger b)
    {
        return a.value <= b.value;
    }

    public static implicit operator EBigInteger(BigInteger value)
    {
        return new EBigInteger(value);
    }

    public static implicit operator BigInteger(EBigInteger eBigInteger)
    {
        return eBigInteger.value;
    }

    public static implicit operator EBigInteger(int value)
    {
        return new EBigInteger(value);
    }

    public static implicit operator EBigInteger(long value)
    {
        return new EBigInteger(value);
    }

    public static implicit operator EBigInteger(string value)
    {
        return new EBigInteger(value);
    }

    public static implicit operator EBigInteger(byte[] value)
    {
        return new EBigInteger(value);
    }

    public override string ToString()
    {
        return value.ToString();
    }

    public float DivideAndToFloat(EBigInteger other)
    {
        if (other == BigInteger.Zero)
        {
            throw new DivideByZeroException("Cannot divide by zero.");
        }

        // Выполняем деление BigInteger и получаем double
        var numerator = BigInteger.Multiply(value, new BigInteger(Math.Pow(2, 24)));
        var denominator = other;

        var divisionResult = BigInteger.Divide(numerator, denominator);

        // Конвертируем результат в float, уменьшая его на масштаб
        float result = (float)(double)divisionResult / (float)Math.Pow(2, 24);

        return result;
    }

    public string ToRoundedString()
    {
        string[] suffixes =
        {
            "", "K", "M", "B", "T", "AA", "BB", "CC", "DD", "EE", "FF", "GG", "HH", "II", "JJ", "KK", "LL", "MM", "NN", "OO", "PP", "QQ", "RR", "SS", "TT",
            "UU", "VV", "WW", "XX", "YY", "ZZ", "AAA", "BBB", "CCC", "DDD", "EEE", "FFF", "GGG", "HHH", "III", "JJJ", "KKK", "LLL", "MMM", "NNN", "OOO",
            "PPP", "QQQ", "RRR", "SSS", "TTT", "UUU", "VVV", "WWW", "XXX", "YYY", "ZZZ", "AAAA", "BBBB", "CCCC", "DDDD", "EEEE", "FFFF", "GGGG", "HHHH",
            "IIII", "JJJJ", "KKKK", "LLLL", "MMMM", "NNNN", "OOOO", "PPPP", "QQQQ", "RRRR", "SSSS", "TTTT"
        };

        var realValue = value;
        if (realValue == 0)
        {
            return "0";
        }

        int magnitude = 0;
        var adjustedValue = realValue;

        while (adjustedValue >= 1000 && magnitude < suffixes.Length - 1)
        {
            adjustedValue /= 1000;
            magnitude++;
        }

        string suffix = suffixes[magnitude].ToUpper();

        var divisor = BigInteger.Pow(1000, magnitude);
        var mainPart = realValue / divisor;
        var remainder = realValue % divisor;

        // Вычисляем дробную часть с точностью до 3 знаков, чтобы затем можно было округлить до 2
        var fractionalPart = (remainder * 1000 / divisor).ToString("D3");

        // Округляем до 2 знаков после запятой
        string roundedFraction = (int.Parse(fractionalPart) / 10.0).ToString("00");

        string roundedValue = value < 1000 ? $"{mainPart}" : $"{mainPart}.{roundedFraction}";
        return string.IsNullOrEmpty(suffix) ? roundedValue : $"{roundedValue} {suffix}";
    }

    public int CompareTo(EBigInteger other)
    {
        return other == null ? 1 : value.CompareTo(other.value);
    }

    #endregion BigInteger Overload Operatoras
}