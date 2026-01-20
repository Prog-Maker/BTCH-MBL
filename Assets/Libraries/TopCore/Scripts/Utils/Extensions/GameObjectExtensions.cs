// ReSharper disable UnusedMember.Global

using UnityEngine;

/// <summary>
///     GameObjectExtensions v.1.0.0 | 01.01.2022
/// </summary>
public static class GameObjectExtensions
{
    public static bool IsInLayerMask(this GameObject obj, LayerMask layerMask)
    {
        int objLayerMask = 1 << obj.layer;
        return (layerMask.value & objLayerMask) > 0;
    }
}