// ReSharper disable UnusedMember.Global
using System;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

/// <summary>
/// AddressableExtensions v.1.0.0 | 01.01.2022
/// </summary>
public static class AddressableExtensions
{
    public static AsyncOperationHandle<TObject> LoadAssetAsyncIfValid<TObject>(this AssetReference assetReference)
    {
        var op = assetReference.OperationHandle;
        AsyncOperationHandle<TObject> handle;

        if (assetReference.IsValid() && op.IsValid())
        {
            // Increase the usage counter & Convert.
            Addressables.ResourceManager.Acquire(op);
            handle = op.Convert<TObject>();
        }
        else
        {
            handle = assetReference.LoadAssetAsync<TObject>();
        }

        return handle;
    }

    public static AsyncOperationHandle<TObject> LoadAssetAsyncIfValid<TObject>(this AssetReference assetReference, Action<AsyncOperationHandle<TObject>> onLoaded)
    {
        var op = assetReference.OperationHandle;
        AsyncOperationHandle<TObject> handle;

        if (assetReference.IsValid() && op.IsValid())
        {
            // Increase the usage counter & Convert.
            Addressables.ResourceManager.Acquire(op);
            handle = op.Convert<TObject>();

            if (handle.IsDone)
            {
                onLoaded?.Invoke(handle);
            }
            else
            {
                // Removed OnLoaded in-case it's already been added.
                handle.Completed -= onLoaded;
                handle.Completed += onLoaded;
            }
        }
        else
        {
            handle = assetReference.LoadAssetAsync<TObject>();

            // Removed OnLoaded in-case it's already been added.
            handle.Completed -= onLoaded;
            handle.Completed += onLoaded;
        }

        return handle;
    }
}