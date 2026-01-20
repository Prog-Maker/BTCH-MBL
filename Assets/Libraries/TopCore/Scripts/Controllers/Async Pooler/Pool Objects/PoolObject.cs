using Anthill.Inject;
using System.Collections;
using TopCore;
using UnityEngine;

public class PoolObject : BasePoolObject
{
    public float lifeTime;

    [Inject]
    protected AsyncPooler _asyncPooler;

    private void Awake()
    {
        AntInject.Inject(this);
    }

    private void OnEnable()
    {
        if (lifeTime > 0)
        {
            StartCoroutine(ResetAfterDelay());
        }
    }

    private void OnDisable()
    {
        StopCoroutine(ResetAfterDelay());
    }

    //private void OnDestroy()
    //{
    //    Debug.Log($"PoolObject: OnDestroy name = {gameObject.name}");
    //}

    public override void ReturnToPool()
    {
        //Debug.Log($"ReturnToPool: OnDestroy name = {gameObject.name}");
        StopCoroutine(ResetAfterDelay());
        base.ReturnToPool();
        _asyncPooler.ReturnToThePool(this);
    }

    private IEnumerator ResetAfterDelay()
    {
        yield return new WaitForSeconds(lifeTime);
        ReturnToPool();
    }
}