using Anthill.Inject;
using TopCore;
using UnityEngine;

[DefaultExecutionOrder(-100000)]
public class SceneInjector : MonoBehaviour
{
    public MonoBehaviour[] objectsToInject;

    [Inject] private Game _game;

    private void Awake()
    {
        this.InjectMono();
        foreach (var obj in objectsToInject)
        {
            _game.injectContainer.RegisterSingleton(obj, obj.GetType());
        }
    }

    private void OnDestroy()
    {
        foreach (var obj in objectsToInject)
        {
            _game.injectContainer.UnRegister(obj.GetType());
        }
    }
}