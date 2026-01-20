// ReSharper disable UnusedMember.Global

using System;
using UnityEngine;

/// <summary>
///     StructExtensions v.1.1.0 | 18.01.2024
/// </summary>
public static class TextureExtensions
{
    public static Texture2D DeCompress(this Texture2D source)
    {
        var renderTex = RenderTexture.GetTemporary(
            source.width,
            source.height,
            0,
            RenderTextureFormat.Default,
            RenderTextureReadWrite.Linear);

        Graphics.Blit(source, renderTex);
        var previous = RenderTexture.active;
        RenderTexture.active = renderTex;
        var readableText = new Texture2D(source.width, source.height);
        readableText.ReadPixels(new Rect(0, 0, renderTex.width, renderTex.height), 0, 0);
        readableText.Apply();
        RenderTexture.active = previous;
        RenderTexture.ReleaseTemporary(renderTex);
        return readableText;
    }

    public static Texture2D Duplicate(this Texture2D source)
    {
        var renderTex = RenderTexture.GetTemporary(
            source.width,
            source.height,
            0,
            RenderTextureFormat.Default,
            RenderTextureReadWrite.Linear);

        Graphics.Blit(source, renderTex);
        var previous = RenderTexture.active;
        RenderTexture.active = renderTex;
        var readableText = new Texture2D(source.width, source.height);
        readableText.ReadPixels(new Rect(0, 0, renderTex.width, renderTex.height), 0, 0);
        readableText.Apply(true);
        RenderTexture.active = previous;
        RenderTexture.ReleaseTemporary(renderTex);
        return readableText;
    }

    public static Texture2D ApplyTint(this Texture2D texture2D, Color32 tintColor)
    {
        var texturaPixels = texture2D.GetPixels32();
        for (var i = 0; i < texturaPixels.Length; i++)
        {
            texturaPixels[i].r = (byte)(texturaPixels[i].r * tintColor.r / 255);
            texturaPixels[i].g = (byte)(texturaPixels[i].g * tintColor.g / 255);
            texturaPixels[i].b = (byte)(texturaPixels[i].b * tintColor.b / 255);
        }

        var newTexture = new Texture2D(texture2D.width, texture2D.height, texture2D.format, false);
        newTexture.SetPixels32(texturaPixels);
        newTexture.Apply();
        return newTexture;
    }

    public static Sprite ConvertToSprite(this Texture2D texture2D)
    {
        var rec = new Rect(0, 0, texture2D.width, texture2D.height);
        return Sprite.Create(texture2D, rec, new Vector2(0.5f, 0.5f), 100);
    }

    public static Texture2D AlphaBlend(this Texture2D aBottom, Texture2D aTop)
    {
        if (aBottom.width != aTop.width || aBottom.height != aTop.height)
        {
            throw new InvalidOperationException("AlphaBlend only works with two equal sized images");
        }

        var bData = aBottom.GetPixels();
        var tData = aTop.GetPixels();
        int count = bData.Length;
        var rData = new Color[count];
        for (int i = 0; i < count; i++)
        {
            var b = bData[i];
            var T = tData[i];
            float srcF = T.a;
            float destF = 1f - T.a;
            float alpha = srcF + destF * b.a;
            var r = (T * srcF + b * b.a * destF) / alpha;
            r.a = alpha;
            rData[i] = r;
        }

        var res = new Texture2D(aTop.width, aTop.height);
        res.SetPixels(rData);
        res.Apply();
        return res;
    }



    public static Sprite Duplicate(this Sprite sprite)
    {
        var copy = Sprite.Create(sprite.texture, sprite.rect, sprite.pivot);
        return copy;
    }

    
    public static Texture2D ConvertToTexture(this Sprite sprite)
    {
        try
        {
            if (sprite.rect.width != sprite.texture.width)
            {
                var newText = new Texture2D((int)sprite.rect.width, (int)sprite.rect.height);
                var newColors = sprite.texture.GetPixels((int)Math.Ceiling(sprite.textureRect.x),
                                                         (int)Math.Ceiling(sprite.textureRect.y),
                                                         (int)Math.Ceiling(sprite.textureRect.width),
                                                         (int)Math.Ceiling(sprite.textureRect.height));
                //Trace.Message(colors.Length + "_" + newColors.Length);
                newText.SetPixels(newColors);
                newText.Apply();
                return newText;
            }

            return sprite.texture;
        }
        catch
        {
            return sprite.texture;
        }
    }
}