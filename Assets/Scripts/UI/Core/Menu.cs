using System;
using System.Collections.Generic;

public class Menu
{
    private static readonly List<IController> _controllers = new();

    #region Public Methods

    public T Create<T>()
    {
        var constructor = typeof(T).GetConstructor(Type.EmptyTypes);
        if (constructor == null)
        {
            throw new NullReferenceException($"Can't create controller with type {typeof(T).Name}");
        }

        var controller = (IController)constructor.Invoke(null);
        controller.Create();
        _controllers.Add(controller);
        return (T)controller;
    }

    public static T Get<T>()
    {
        int index = _controllers.FindIndex(x => x is T);
        if (index >= 0 && index < _controllers.Count)
        {
            return (T)_controllers[index];
        }
        return default;
    }

    public static void InitializeControllers()
    {
        foreach (var controller in _controllers)
        {
            controller.Init();
        }
    }
    #endregion Public Methods
}