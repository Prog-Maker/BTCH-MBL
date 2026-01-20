// ReSharper disable UnusedMember.Global

using System;
using System.Collections;
using UnityEngine;

/// <summary>
///     ListExtensions v.1.0.0 | 01.01.2022
/// </summary>
public static class CoroutineExtensions
{
    public static CoroutineController StartCoroutineEx(this MonoBehaviour monoBehaviour, IEnumerator routine)
    {
        if (routine == null)
        {
            throw new ArgumentNullException(nameof(routine));
        }

        var coroutineController = new CoroutineController(routine);
        coroutineController.StartCoroutine(monoBehaviour);
        return coroutineController;
    }

    public static CoroutineController StartWaitCoroutine(this MonoBehaviour monoBehaviour, float duration, Action callback)
    {
        var coroutineController = new CoroutineController(WaitForSeconds());
        coroutineController.onFinish += OnFinish;
        coroutineController.StartCoroutine(monoBehaviour);
        return coroutineController;

        void OnFinish(CoroutineController controller)
        {
            controller.onFinish -= OnFinish;
            if (monoBehaviour.enabled)
            {
                callback?.Invoke();
            }
        }

        IEnumerator WaitForSeconds()
        {
            yield return new WaitForSeconds(duration);
        }
    }
}

public class CoroutineController
{
    public delegate void OnFinish(CoroutineController coroutineController);

    public event OnFinish onFinish;

    private readonly IEnumerator _routine;
    private Coroutine _coroutine;
    private CoroutineState _state;

    public CoroutineController(IEnumerator routine)
    {
        _routine = routine;
        _state = CoroutineState.Ready;
    }

    public void StartCoroutine(MonoBehaviour monoBehaviour)
    {
        _coroutine = monoBehaviour.StartCoroutine(Start());
    }

    private IEnumerator Start()
    {
        if (_state != CoroutineState.Ready)
        {
            throw new InvalidOperationException("Unable to start coroutine in state: " + _state);
        }

        _state = CoroutineState.Running;
        while (_routine.MoveNext())
        {
            yield return _routine.Current;
            while (_state == CoroutineState.Paused)
            {
                yield return null;
            }

            if (_state == CoroutineState.Finished)
            {
                yield break;
            }
        }

        _state = CoroutineState.Finished;

        onFinish?.Invoke(this);
    }

    public void Stop()
    {
        if (_state != CoroutineState.Running && _state != CoroutineState.Paused)
        {
            throw new InvalidOperationException("Unable to stop coroutine in state: " + _state);
        }

        _state = CoroutineState.Finished;
    }

    public void Pause()
    {
        if (_state != CoroutineState.Running)
        {
            throw new InvalidOperationException("Unable to pause coroutine in state: " + _state);
        }

        _state = CoroutineState.Paused;
    }

    public void Resume()
    {
        if (_state != CoroutineState.Paused)
        {
            throw new InvalidOperationException("Unable to resume coroutine in state: " + state);
        }

        _state = CoroutineState.Running;
    }

    public CoroutineState state => _state;

    public Coroutine coroutine => _coroutine;

    public IEnumerator routine => _routine;
}

public enum CoroutineState
{
    Ready,
    Running,
    Paused,
    Finished
}