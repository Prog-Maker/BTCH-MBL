using UnityEngine;

public static class RendererExtensions
{
    private static readonly int COLOR = Shader.PropertyToID("_BaseColor");

    public static void ChangeColor(this Renderer renderer, Color color)
    {
        var propBlock = new MaterialPropertyBlock();
        renderer.GetPropertyBlock(propBlock);
        propBlock.SetColor(COLOR, color);
        renderer.SetPropertyBlock(propBlock);
    }

    public static void ChangeColor(this Renderer renderer, int materialIndex,  Color color, int colorPropertyId = -1)
    {
        colorPropertyId = colorPropertyId >= 0 ? colorPropertyId : COLOR;
        var propBlock = new MaterialPropertyBlock();
        renderer.GetPropertyBlock(propBlock, materialIndex);
        propBlock.SetColor(colorPropertyId, color);
        renderer.SetPropertyBlock(propBlock, materialIndex);
    }

    public static void ChangeBool(this Renderer renderer, int materialIndex,  bool value, int colorPropertyId = -1)
    {
        colorPropertyId = colorPropertyId >= 0 ? colorPropertyId : COLOR;
        var propBlock = new MaterialPropertyBlock();
        renderer.GetPropertyBlock(propBlock, materialIndex);
        propBlock.SetInt(colorPropertyId, value ? 1 : 0);
        renderer.SetPropertyBlock(propBlock, materialIndex);
    }

    public static void ChangeFloat(this Renderer renderer, int materialIndex,  float value, int colorPropertyId = -1)
    {
        colorPropertyId = colorPropertyId >= 0 ? colorPropertyId : COLOR;
        var propBlock = new MaterialPropertyBlock();
        renderer.GetPropertyBlock(propBlock, materialIndex);
        propBlock.SetFloat(colorPropertyId, value);
        renderer.SetPropertyBlock(propBlock, materialIndex);
    }

    public static Color GetColor(this Renderer renderer, int materialIndex,  int colorPropertyId = -1)
    {
        colorPropertyId = colorPropertyId >= 0 ? colorPropertyId : COLOR;
        var propBlock = new MaterialPropertyBlock();
        renderer.GetPropertyBlock(propBlock, materialIndex);
        return propBlock.GetColor(colorPropertyId);
    }
}