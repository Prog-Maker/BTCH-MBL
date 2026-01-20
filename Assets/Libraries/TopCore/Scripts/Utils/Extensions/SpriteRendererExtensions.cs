// ReSharper disable UnusedMember.Global

using System;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.AddressableAssets;

/// <summary>
///     SpriteRendererExtensions v.1.0.0 | 01.01.2022
/// </summary>
public static class SpriteRendererExtensions
{
    public static async void SpawnSprite(this SpriteRenderer spriteRenderer, AssetReference reference, Action callback = null)
    {
        spriteRenderer.sprite = null;
        spriteRenderer.SetAlpha(0f);
        spriteRenderer.sprite = await reference.LoadAssetAsyncIfValid<Sprite>();
        spriteRenderer.SetAlpha(1f);
        callback?.Invoke();
    }

    public static async void SpawnSpriteWithFade(this SpriteRenderer spriteRenderer, AssetReference reference, Action callback = null)
    {
        spriteRenderer.sprite = null;
        spriteRenderer.SetAlpha(0f);
        spriteRenderer.sprite = await reference.LoadAssetAsyncIfValid<Sprite>();
        await spriteRenderer.DOFade(1f, 0.1f).SetEase(Ease.InSine).OnComplete(() => callback?.Invoke());
    }
}