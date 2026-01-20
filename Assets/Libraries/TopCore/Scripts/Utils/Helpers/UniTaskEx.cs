using System;
using System.Threading;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace TopCore
{
    /// <summary>
    /// UniTaskEx v.1.0.0 | 01.01.2023
    /// Хелпер для упрощения работы с UniTask, с использованием токенов отмены
    /// </summary>
    public static class UniTaskEx
    {
        public static async UniTask Delay(float duration, CancellationToken cancellationToken = default, bool ignoreTimeScale = false)
        {
            await UniTask.Delay(TimeSpan.FromSeconds(duration), ignoreTimeScale, cancellationToken: cancellationToken);
        }

        public static async UniTask<bool> Delay(float duration, MonoBehaviour monoBehaviour, bool ignoreTimeScale = false)
        {
            return await UniTask.Delay(TimeSpan.FromSeconds(duration), ignoreTimeScale, cancellationToken: monoBehaviour.GetCancellationTokenOnDestroy()).SuppressCancellationThrow();
        }

        public static async UniTask Delay(float duration, bool ignoreTimeScale, CancellationToken cancellationToken = default)
        {
            await UniTask.Delay(TimeSpan.FromSeconds(duration), ignoreTimeScale, cancellationToken: cancellationToken);
        }

        public static async Task<bool> DelayFrame(int frameCount, MonoBehaviour monoBehaviour)
        {
            return await UniTask.DelayFrame(frameCount, cancellationToken: monoBehaviour.GetCancellationTokenOnDestroy()).SuppressCancellationThrow();
        }
    }
}