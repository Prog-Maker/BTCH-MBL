using System;
using System.Collections;
using System.Linq;
using Anthill.Inject;
using TopCore;
using UnityEngine;

public class EffectPoolObject : BasePoolObject
{
    public ParticleSystem[] particles { get; private set; }

    [Inject] protected AsyncPooler _asyncPooler;

    private float _duration;
    private bool _autoDestroy;

    #region Unity Calls

    private void Awake()
    {
        AntInject.Inject(this);
        particles = GetComponentsInChildren<ParticleSystem>();
        _duration = particles.Max(p => p.main.duration);
        _autoDestroy = !particles[0].main.loop;
    }

    private void OnEnable()
    {
        if (_autoDestroy)
        {
            StartCoroutine(DestroyAfterDelay());
        }
    }

    #endregion Unity Calls

    public override void Initialize(string aElementID, Action<GameObject> actionAfterInit = null)
    {
        ClearParticles();
        base.Initialize(aElementID, actionAfterInit);
    }

    public override void ReturnToPool()
    {
        base.ReturnToPool();
        _asyncPooler.ReturnToThePool(this);
    }

    #region Private Members

    private IEnumerator DestroyAfterDelay()
    {
        yield return new WaitForSeconds(_duration);
        ReturnToPool();
    }


    private void ClearParticles()
    {
        foreach (var particle in particles)
        {
            if (particle != null)
            {
                particle.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            }
        }
    }
    #endregion Private Members
}