// ReSharper disable UnusedMember.Global

using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
///     ColorExtensions v.1.0.0 | 01.01.2022
/// </summary>
public static class ColorExtensions
{
    public static void SetAlpha(this SpriteRenderer self, float alpha)
    {
        var newColor = self.color;
        newColor.a = alpha;
        self.color = newColor;
    }

    public static void SetAlpha(this Image self, float alpha)
    {
        var newColor = self.color;
        newColor.a = alpha;
        self.color = newColor;
    }

    public static void SetAlpha(this TextMeshProUGUI self, float alpha)
    {
        var newColor = self.color;
        newColor.a = alpha;
        self.color = newColor;
    }

    public static Color GetChangedAlpha(this Color color, float alpha)
    {
        var newColor = color;
        newColor.a = alpha;
        return newColor;
    }

    /// <summary>
    ///     Returns a HEX version of the given Unity Color, without the initial #.
    /// </summary>
    /// <param name="aColor">Value of the color.</param>
    /// <returns>Returns Hex of the color as String.</returns>
    public static string ToHex(this Color32 aColor, bool aIncludeAlpha = false)
    {
        string result = $"{aColor.r:X2}{aColor.g:X2}{aColor.b:X2}";
        if (aIncludeAlpha)
        {
            result = string.Concat(result, aColor.a.ToString("X2"));
        }

        return result;
    }

    /// <summary>
    ///     Returns a HEX version of the given Unity Color, without the initial #.
    /// </summary>
    /// <param name="aIncludeAlpha">
    ///     If TRUE, also converts the alpha value and returns a hex of 8 characters,
    ///     otherwise doesn't and returns a hex of 6 characters
    /// </param>
    public static string ToHex(this Color aColor, bool aIncludeAlpha = false)
    {
        return ToHex((Color32)aColor, aIncludeAlpha);
    }

    /// <summary>
    ///     Converts value of the Hex into Color.
    /// </summary>
    /// <param name="aHex">Hex code in the string.</param>
    /// <returns>Returns Color value.</returns>
    public static Color32 ToColor(this string aHex)
    {
        if (aHex.IndexOf('#') > -1)
        {
            aHex = aHex.Replace("0x", "");
            aHex = aHex.Replace("#", "");

            byte r = byte.Parse(aHex.Substring(0, 2), NumberStyles.HexNumber);
            byte g = byte.Parse(aHex.Substring(2, 2), NumberStyles.HexNumber);
            byte b = byte.Parse(aHex.Substring(4, 2), NumberStyles.HexNumber);
            byte a = 255;

            if (aHex.Length == 8)
            {
                a = byte.Parse(aHex.Substring(6, 2), NumberStyles.HexNumber);
            }

            return new Color32(r, g, b, a);
        }

        var v = new Color();
        string[] arr = aHex.Split(' ');
        if (arr.Length < 4)
        {
            return v;
        }

        v.r = float.TryParse(arr[0], out float f) ? f : 1.0f;
        v.g = float.TryParse(arr[1], out f) ? f : 1.0f;
        v.b = float.TryParse(arr[2], out f) ? f : 1.0f;
        v.a = float.TryParse(arr[3], out f) ? f : 1.0f;

        return v;
    }

    /// <summary>
    ///     Returns a new color equal to the given one with changed brightness.
    /// </summary>
    /// <param name="aColor">Original color.</param>
    /// <param name="aBrightnessFactor">Brightness factor (multiplied by current brightness).</param>
    /// <param name="aAlpha">If set applies this alpha value.</param>
    public static Color ChangeBrightness(this Color aColor, float aBrightnessFactor, float? aAlpha = null)
    {
        Color.RGBToHSV(aColor, out float h, out float s, out float v);
        v *= aBrightnessFactor;
        v = Mathf.Clamp01(v);

        var result = Color.HSVToRGB(h, s, v);
        if (aAlpha != null)
        {
            result.a = (float)aAlpha;
        }

        return result;
    }

    /// <summary>
    ///     Returns a new color equal to the given one with changed saturation.
    /// </summary>
    /// <param name="aColor">Original color.</param>
    /// <param name="aSaturationFactor">Saturation factor (multiplied by current brightness).</param>
    /// <param name="aAlpha">If set applies this alpha value.</param>
    public static Color ChangeSaturation(this Color aColor, float aSaturationFactor, float? aAlpha = null)
    {
        Color.RGBToHSV(aColor, out float h, out float s, out float v);
        s *= aSaturationFactor;
        s = Mathf.Clamp01(s);

        var result = Color.HSVToRGB(h, s, v);
        if (aAlpha != null)
        {
            result.a = (float)aAlpha;
        }

        return result;
    }

    /// <summary>
    ///     Changes the alpha of this color and returns it.
    /// </summary>
    public static Color SetAlpha(this Color aColor, float aAlpha)
    {
        aColor.a = aAlpha;
        return aColor;
    }
}