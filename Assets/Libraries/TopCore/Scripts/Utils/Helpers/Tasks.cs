using Cysharp.Threading.Tasks;
using System.Threading.Tasks;
using UnityEngine;

public class Tasks : MonoBehaviour
{
    /// <summary>
    /// Выполнить с задержкой. Без линковки к объекту.
    /// </summary>
    public static async void RunWithDelay(float delayTime, System.Action action = null, PlayerLoopTiming timing = PlayerLoopTiming.Update)
    {
        float dtm = Time.time + delayTime;
        await UniTask.WaitWhile(() => dtm > Time.time, timing);

        try
        {
            action?.Invoke();
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Task Run> {e} tm: {delayTime}");
        }
    }
}